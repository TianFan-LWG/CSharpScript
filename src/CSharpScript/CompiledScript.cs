using System.Collections.Concurrent;
using System.Reflection;
using System.Runtime.ExceptionServices;
using CSharpScript.Compilation;
using CSharpScript.Exceptions;

namespace CSharpScript;

public sealed class CompiledScript : IDisposable
{
    private readonly LoadedScriptAssembly _assembly;
    private readonly ConcurrentDictionary<string, MethodInfo> _methodCache = new(StringComparer.Ordinal);
    private bool _disposed;

    internal CompiledScript(LoadedScriptAssembly assembly)
    {
        _assembly = assembly;
    }

    public Assembly Assembly
    {
        get
        {
            ThrowIfDisposed();
            return _assembly.Assembly;
        }
    }

    /// <summary>
    /// 静态方法强类型代理缓存，键为"类型名.方法名:家族:泛型形状"，由 <see cref="ScriptFuncHelper"/> 维护。
    /// 随 Dispose 清空，避免代理把 collectible 程序集钉在内存里。
    /// </summary>
    internal ConcurrentDictionary<string, object> StaticProxies { get; } = new(StringComparer.Ordinal);

    public object? Invoke(string typeName, string methodName, params object?[]? args)
    {
        var method = FindStaticMethod(typeName, methodName, args?.Length, GetArgumentTypes(args));
        return InvokeCore(method, null, args);
    }

    public T Invoke<T>(string typeName, string methodName, params object?[]? args) =>
        ConvertResult<T>(Invoke(typeName, methodName, args));

    public Task<T> InvokeAsync<T>(string typeName, string methodName, params object?[]? args) =>
        AwaitResult<T>(Invoke(typeName, methodName, args));

    public object? Invoke(string qualifiedName, params object?[]? args)
    {
        var (typeName, methodName) = SplitQualifiedName(qualifiedName);
        return Invoke(typeName, methodName, args);
    }

    public T Invoke<T>(string qualifiedName, params object?[]? args) =>
        ConvertResult<T>(Invoke(qualifiedName, args));

    public Task<T> InvokeAsync<T>(string qualifiedName, params object?[]? args) =>
        AwaitResult<T>(Invoke(qualifiedName, args));

    public object? Invoke(object instance, string methodName, params object?[]? args)
    {
        ArgumentNullException.ThrowIfNull(instance);
        var method = FindInstanceMethod(instance, methodName, args?.Length, GetArgumentTypes(args));
        return InvokeCore(method, instance, args);
    }

    public T Invoke<T>(object instance, string methodName, params object?[]? args) =>
        ConvertResult<T>(Invoke(instance, methodName, args));

    public Task<T> InvokeAsync<T>(object instance, string methodName, params object?[]? args) =>
        AwaitResult<T>(Invoke(instance, methodName, args));

    public ScriptMethod CreateMethod(string typeName, string methodName, int? parameterCount = null)
    {
        var method = FindStaticMethod(typeName, methodName, parameterCount);
        return new ScriptMethod(this, method);
    }

    public ScriptMethod CreateMethod(string qualifiedName, int? parameterCount = null)
    {
        var (typeName, methodName) = SplitQualifiedName(qualifiedName);
        return CreateMethod(typeName, methodName, parameterCount);
    }

    public ScriptMethod CreateMethod(string typeName, string methodName, Type[] parameterTypes)
    {
        var method = FindStaticMethod(typeName, methodName, parameterTypes.Length, parameterTypes);
        return new ScriptMethod(this, method);
    }

    public ScriptMethod CreateMethod(string qualifiedName, Type[] parameterTypes)
    {
        var (typeName, methodName) = SplitQualifiedName(qualifiedName);
        return CreateMethod(typeName, methodName, parameterTypes);
    }

    public ScriptObject CreateObject(string typeName, params object?[]? args)
    {
        ThrowIfDisposed();
        var type = ResolveType(typeName);
        var instance = Activator.CreateInstance(type, args ?? [])
            ?? throw new ScriptInvocationException($"类型 {typeName} 创建失败");
        return new ScriptObject(this, instance);
    }

    public object? GetMember(object instance, string name)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(instance);
        var member = FindMember(instance.GetType(), name, writable: false);
        return member switch
        {
            FieldInfo field => field.GetValue(instance),
            PropertyInfo property => property.GetValue(instance),
            _ => null
        };
    }

    public T GetMember<T>(object instance, string name)
    {
        var value = GetMember(instance, name);
        return value is null ? default! : (T)value;
    }

    public void SetMember(object instance, string name, object? value)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(instance);
        var member = FindMember(instance.GetType(), name, writable: true);
        switch (member)
        {
            case FieldInfo field:
                field.SetValue(instance, value);
                break;
            case PropertyInfo property:
                property.SetValue(instance, value);
                break;
        }
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        StaticProxies.Clear();
        _methodCache.Clear();
        _assembly.Dispose();
    }

    internal object? InvokeCore(MethodInfo method, object? target, object?[]? args)
    {
        ThrowIfDisposed();
        try
        {
            return method.Invoke(target, args ?? []);
        }
        catch (TargetInvocationException exception) when (exception.InnerException is not null)
        {
            ExceptionDispatchInfo.Capture(exception.InnerException).Throw();
            throw;
        }
    }

    internal static T ConvertResult<T>(object? result) =>
        result is null ? default! : (T)result;

    internal static async Task<T> AwaitResult<T>(object? result)
    {
        switch (result)
        {
            case Task<T> typedTask:
                return await typedTask;
            case Task task:
                await task;
                return default!;
            case null:
                return default!;
            default:
                return (T)result;
        }
    }

    internal static (string TypeName, string MethodName) SplitQualifiedName(string qualifiedName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(qualifiedName);
        var separator = qualifiedName.LastIndexOf('.');
        if (separator <= 0 || separator == qualifiedName.Length - 1)
        {
            throw new ScriptInvocationException($"方法全名格式无效: {qualifiedName}，应为 类名.方法名");
        }

        return (qualifiedName[..separator], qualifiedName[(separator + 1)..]);
    }

    private Type ResolveType(string typeName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(typeName);
        return _assembly.Assembly.GetType(typeName)
            ?? throw new ScriptInvocationException($"脚本中未找到类型 {typeName}");
    }

    internal MethodInfo FindStaticMethod(string typeName, string methodName, int? parameterCount, Type[]? argumentTypes = null) =>
        FindMethod(ResolveType(typeName), methodName, BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy,
            parameterCount, argumentTypes, $"static:{typeName}.{methodName}");

    internal MethodInfo FindInstanceMethod(object instance, string methodName, int? parameterCount, Type[]? argumentTypes = null) =>
        FindMethod(instance.GetType(), methodName, BindingFlags.Public | BindingFlags.Instance | BindingFlags.FlattenHierarchy,
            parameterCount, argumentTypes, $"instance:{instance.GetType().FullName}.{methodName}");

    private MethodInfo FindMethod(
        Type type,
        string methodName,
        BindingFlags flags,
        int? parameterCount,
        Type[]? argumentTypes,
        string cachePrefix)
    {
        ThrowIfDisposed();
        ArgumentException.ThrowIfNullOrWhiteSpace(methodName);
        var typeKey = argumentTypes is null
            ? "*"
            : string.Join(",", argumentTypes.Select(type => type.FullName));
        var key = $"{cachePrefix}:{parameterCount?.ToString() ?? "*"}:{typeKey}";

        if (_methodCache.TryGetValue(key, out var cached))
        {
            return cached;
        }

        var matches = type.GetMethods(flags)
            .Where(method => method.Name == methodName &&
                             !method.IsGenericMethodDefinition &&
                             method.DeclaringType != typeof(object) &&
                             (parameterCount is null || method.GetParameters().Length == parameterCount))
            .ToArray();

        if (matches.Length == 0)
        {
            throw new ScriptInvocationException(
                $"类型 {type.FullName} 中未找到公开方法 {methodName}" +
                (parameterCount is null ? string.Empty : $"（{parameterCount} 个参数）"));
        }

        if (matches.Length > 1 && argumentTypes is not null)
        {
            var filtered = matches
                .Where(method => method.GetParameters()
                    .Zip(argumentTypes)
                    .All(pair => pair.First.ParameterType.IsAssignableFrom(pair.Second)))
                .ToArray();
            if (filtered.Length == 1)
            {
                matches = filtered;
            }
        }

        if (matches.Length > 1)
        {
            var signatures = string.Join(", ", matches.Select(method =>
                $"{methodName}({string.Join(", ", method.GetParameters().Select(x => x.ParameterType.Name))})"));
            throw new ScriptInvocationException($"方法 {type.FullName}.{methodName} 存在多个重载，无法区分: {signatures}");
        }

        _methodCache[key] = matches[0];
        return matches[0];
    }

    private static Type[]? GetArgumentTypes(object?[]? args) =>
        args?.Select(argument => argument?.GetType() ?? typeof(object)).ToArray();

    internal static MemberInfo FindMember(Type type, string name, bool writable)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        const BindingFlags flags = BindingFlags.Public | BindingFlags.Instance | BindingFlags.FlattenHierarchy;
        var member = type.GetMember(name, MemberTypes.Field | MemberTypes.Property, flags).FirstOrDefault()
            ?? throw new ScriptInvocationException($"类型 {type.FullName} 中未找到成员 {name}");

        if (writable && member is FieldInfo { IsInitOnly: true })
        {
            throw new ScriptInvocationException($"成员 {name} 是只读字段");
        }

        if (writable && member is PropertyInfo { CanWrite: false })
        {
            throw new ScriptInvocationException($"成员 {name} 没有 setter");
        }

        return member;
    }

    internal void ThrowIfDisposed() => ObjectDisposedException.ThrowIf(_disposed, this);
}
