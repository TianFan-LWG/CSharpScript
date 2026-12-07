using System.Collections.Concurrent;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using CSharpScript.Compilation;
using CSharpScript.Exceptions;

namespace CSharpScript;

public sealed class CompiledScript : IDisposable
{
    private readonly LoadedScriptAssembly _assembly;
    private readonly ConcurrentDictionary<string, (int OverloadCount, MethodInfo Method)> _methodCache = new(StringComparer.Ordinal);
    private readonly ConditionalWeakTable<Type, ConcurrentDictionary<string, MethodInfo>> _uniqueMethods = new();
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

    /// <summary>
    /// 静态方法代理的唯一方法名前置缓存：键为 (类型名, 方法名, 家族)，只有确认该方法名在类型中唯一时才写入。
    /// 命中路径不需要拼接含泛型形状的完整缓存键，也不触碰 <see cref="StaticProxies"/>。
    /// </summary>
    internal ConcurrentDictionary<StaticMethodKey, object> StaticUniqueProxies { get; } = new();

    /// <summary>
    /// 静态成员（公开字段/属性）强类型存取缓存，键为"类型名.成员名:方向:泛型形状"，
    /// 由 <see cref="ScriptMemberHelper"/> 维护，随 Dispose 清空，避免委托把 collectible 程序集钉在内存里。
    /// </summary>
    internal ConcurrentDictionary<string, object> StaticMembers { get; } = new(StringComparer.Ordinal);

    /// <summary>
    /// 静态成员存取的唯一名前置缓存：键为 (类型名, 成员名, 方向)。
    /// 命中路径不需要拼接含泛型形状的完整键，也不触碰 <see cref="StaticMembers"/>。
    /// </summary>
    internal ConcurrentDictionary<StaticMemberKey, object> StaticUniqueMembers { get; } = new();

    public object? Invoke(string typeName, string methodName, params object?[]? args)
    {
        var method = FindStaticMethod(typeName, methodName, args?.Length, GetArgumentTypes(args)).Method;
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
        var method = FindInstanceMethod(instance, methodName, args?.Length, GetArgumentTypes(args)).Method;
        return InvokeCore(method, instance, args);
    }

    public T Invoke<T>(object instance, string methodName, params object?[]? args) =>
        ConvertResult<T>(Invoke(instance, methodName, args));

    public Task<T> InvokeAsync<T>(object instance, string methodName, params object?[]? args) =>
        AwaitResult<T>(Invoke(instance, methodName, args));

    public ScriptMethod CreateMethod(string typeName, string methodName, int? parameterCount = null)
    {
        var method = FindStaticMethod(typeName, methodName, parameterCount).Method;
        return new ScriptMethod(this, method);
    }

    public ScriptMethod CreateMethod(string qualifiedName, int? parameterCount = null)
    {
        var (typeName, methodName) = SplitQualifiedName(qualifiedName);
        return CreateMethod(typeName, methodName, parameterCount);
    }

    public ScriptMethod CreateMethod(string typeName, string methodName, Type[] parameterTypes)
    {
        var method = FindStaticMethod(typeName, methodName, parameterTypes.Length, parameterTypes).Method;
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
        StaticUniqueProxies.Clear();
        StaticMembers.Clear();
        StaticUniqueMembers.Clear();
        _methodCache.Clear();
        _uniqueMethods.Clear();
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

    internal Type ResolveType(string typeName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(typeName);
        return _assembly.Assembly.GetType(typeName)
            ?? throw new ScriptInvocationException($"脚本中未找到类型 {typeName}");
    }

    internal (int OverloadCount, MethodInfo Method) FindStaticMethod(string typeName, string methodName, int? parameterCount, Type[]? argumentTypes = null) =>
        FindMethod(ResolveType(typeName), methodName, BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy,
            parameterCount, argumentTypes, $"static:{typeName}.{methodName}");

    internal (int OverloadCount, MethodInfo Method) FindInstanceMethod(object instance, string methodName, int? parameterCount, Type[]? argumentTypes = null) =>
        FindMethod(instance.GetType(), methodName, BindingFlags.Public | BindingFlags.Instance | BindingFlags.FlattenHierarchy,
            parameterCount, argumentTypes, $"instance:{instance.GetType().FullName}.{methodName}");

    /// <summary>
    /// 按名称、参数个数与实参类型查找方法。返回的 OverloadCount 是该类型中同名方法的数量
    /// （未按参数过滤），为 1 表示方法名本身即可唯一确定方法，调用方可据此写入唯一方法名缓存。
    /// </summary>
    private (int OverloadCount, MethodInfo Method) FindMethod(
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

        // 参数列表只取一次：后续按参数个数过滤、按实参类型匹配与重载签名报错都复用同一份
        var candidates = type.GetMethods(flags)
            .Where(method => method.Name == methodName &&
                             !method.IsGenericMethodDefinition &&
                             method.DeclaringType != typeof(object))
            .Select(method => (Method: method, Parameters: method.GetParameters()))
            .ToArray();

        if (candidates.Length == 0)
        {
            throw new ScriptInvocationException(
                $"类型 {type.FullName} 中未找到公开方法 {methodName}" +
                (parameterCount is null ? string.Empty : $"（{parameterCount} 个参数）"));
        }

        var overloadCount = candidates.Length;

        var matches = parameterCount is null
            ? candidates
            : candidates.Where(candidate => candidate.Parameters.Length == parameterCount).ToArray();

        if (matches.Length == 0)
        {
            throw new ScriptInvocationException(
                $"类型 {type.FullName} 中未找到公开方法 {methodName}（{parameterCount} 个参数）");
        }

        if (matches.Length > 1 && argumentTypes is not null)
        {
            var filtered = matches
                .Where(candidate => candidate.Parameters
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
            var signatures = string.Join(", ", matches.Select(candidate =>
                $"{methodName}({string.Join(", ", candidate.Parameters.Select(parameter => parameter.ParameterType.Name))})"));
            throw new ScriptInvocationException($"方法 {type.FullName}.{methodName} 存在多个重载，无法区分: {signatures}");
        }

        var result = (overloadCount, matches[0].Method);
        _methodCache[key] = result;
        return result;
    }

    /// <summary>
    /// 已知该方法名在该类型中唯一时返回对应的 MethodInfo，调用方可跳过 FindMethod 的反射扫描。
    /// 只记录重载数量为 1 的方法，落在 ConditionalWeakTable 中随 collectible 程序集一起回收。
    /// </summary>
    internal bool TryGetUniqueMethod(Type type, string methodName, out MethodInfo method)
    {
        if (_uniqueMethods.TryGetValue(type, out var bucket) && bucket.TryGetValue(methodName, out var found))
        {
            method = found;
            return true;
        }

        method = null!;
        return false;
    }

    internal void AddUniqueMethod(Type type, string methodName, MethodInfo method)
    {
        var bucket = _uniqueMethods.GetValue(type, static _ => new ConcurrentDictionary<string, MethodInfo>(StringComparer.Ordinal));
        bucket[methodName] = method;
    }

    private static Type[]? GetArgumentTypes(object?[]? args) =>
        args?.Select(argument => argument?.GetType() ?? typeof(object)).ToArray();

    internal static MemberInfo FindMember(Type type, string name, bool writable) =>
        FindMember(type, name, writable, BindingFlags.Public | BindingFlags.Instance | BindingFlags.FlattenHierarchy);

    /// <summary>
    /// 查找公开静态成员（字段或属性）。静态成员在类型上只有一份，不涉及实例参数，
    /// 因此由 <see cref="ScriptMemberHelper"/> 复用同一套只读/无 setter 校验。
    /// </summary>
    internal static MemberInfo FindStaticMember(Type type, string name, bool writable) =>
        FindMember(type, name, writable, BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy);

    internal static MemberInfo FindMember(Type type, string name, bool writable, BindingFlags flags)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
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
