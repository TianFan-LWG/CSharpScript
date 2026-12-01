using System.Reflection;
using System.Runtime.ExceptionServices;
using CSharpScript.Compilation;
using CSharpScript.Exceptions;

namespace CSharpScript;

public sealed class CompiledScript : IDisposable
{
    private readonly LoadedScriptAssembly _assembly;
    private readonly object _gate = new();
    private readonly Dictionary<string, MethodInfo> _methodCache = new(StringComparer.Ordinal);
    private readonly Dictionary<Type, object> _instances = new();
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

    public object? Invoke(string name, params object?[]? args)
    {
        ThrowIfDisposed();
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        var arguments = args ?? [];
        var method = FindMethod(name, arguments.Length);
        try
        {
            var target = method.IsStatic ? null : GetInstance(method.DeclaringType!);
            return method.Invoke(target, arguments);
        }
        catch (TargetInvocationException exception) when (exception.InnerException is not null)
        {
            ExceptionDispatchInfo.Capture(exception.InnerException).Throw();
            throw;
        }
    }

    public T Invoke<T>(string name, params object?[]? args)
    {
        var result = Invoke(name, args);
        return result is null ? default! : (T)result;
    }

    public async Task<T> InvokeAsync<T>(string name, params object?[]? args)
    {
        var result = Invoke(name, args);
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

    public object GetInstance(string typeName)
    {
        ThrowIfDisposed();
        var type = _assembly.Assembly.GetType(typeName)
            ?? throw new ScriptInvocationException($"脚本中未找到类型 {typeName}");
        return GetInstance(type);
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

    public Func<TResult> GetFunction<TResult>(string name) =>
        CreateDelegate<Func<TResult>>(name, [], () => () => Invoke<TResult>(name));

    public Func<T1, TResult> GetFunction<T1, TResult>(string name) =>
        CreateDelegate<Func<T1, TResult>>(name, [typeof(T1)], () => value => Invoke<TResult>(name, value));

    public Func<T1, T2, TResult> GetFunction<T1, T2, TResult>(string name) =>
        CreateDelegate<Func<T1, T2, TResult>>(name, [typeof(T1), typeof(T2)],
            () => (first, second) => Invoke<TResult>(name, first, second));

    public Func<T1, T2, T3, TResult> GetFunction<T1, T2, T3, TResult>(string name) =>
        CreateDelegate<Func<T1, T2, T3, TResult>>(name, [typeof(T1), typeof(T2), typeof(T3)],
            () => (first, second, third) => Invoke<TResult>(name, first, second, third));

    public Func<T1, T2, T3, T4, TResult> GetFunction<T1, T2, T3, T4, TResult>(string name) =>
        CreateDelegate<Func<T1, T2, T3, T4, TResult>>(name, [typeof(T1), typeof(T2), typeof(T3), typeof(T4)],
            () => (first, second, third, fourth) => Invoke<TResult>(name, first, second, third, fourth));

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        _assembly.Dispose();
    }

    private TDelegate CreateDelegate<TDelegate>(string name, Type[] parameterTypes, Func<TDelegate> fallback)
        where TDelegate : Delegate
    {
        ThrowIfDisposed();
        var method = FindMethod(name, parameterTypes.Length);
        if (method.IsStatic && method.ReturnType == typeof(TDelegate).GetMethod("Invoke")!.ReturnType)
        {
            var actual = method.GetParameters();
            if (actual.Select(x => x.ParameterType).SequenceEqual(parameterTypes))
            {
                return (TDelegate)method.CreateDelegate(typeof(TDelegate));
            }
        }

        return fallback();
    }

    private static MemberInfo FindMember(Type type, string name, bool writable)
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

    private MethodInfo FindMethod(string name, int arity)
    {
        var key = $"{name}:{arity}";
        lock (_gate)
        {
            if (_methodCache.TryGetValue(key, out var cached))
            {
                return cached;
            }

            var matches = new List<MethodInfo>();
            foreach (var type in _assembly.Assembly.GetExportedTypes())
            {
                foreach (var method in type.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.Instance | BindingFlags.DeclaredOnly))
                {
                    if (method.Name == name &&
                        method.GetParameters().Length == arity &&
                        !method.IsGenericMethodDefinition &&
                        method.DeclaringType != typeof(object))
                    {
                        matches.Add(method);
                    }
                }
            }

            var found = matches.FirstOrDefault(x => x.IsStatic) ?? matches.FirstOrDefault();
            if (found is null)
            {
                throw new ScriptInvocationException($"脚本中未找到公开方法 {name}（{arity} 个参数）");
            }

            _methodCache[key] = found;
            return found;
        }
    }

    private object GetInstance(Type type)
    {
        lock (_gate)
        {
            if (_instances.TryGetValue(type, out var instance))
            {
                return instance;
            }

            instance = Activator.CreateInstance(type)
                ?? throw new ScriptInvocationException($"类型 {type.FullName} 没有可访问的构造函数");
            _instances[type] = instance;
            return instance;
        }
    }

    private void ThrowIfDisposed() => ObjectDisposedException.ThrowIf(_disposed, this);
}
