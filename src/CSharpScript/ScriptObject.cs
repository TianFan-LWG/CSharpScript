using System.Collections.Concurrent;

namespace CSharpScript;

public sealed class ScriptObject
{
    public CompiledScript Script { get; }
    public object Instance { get; }
    public Type InstanceType { get; }
    private readonly ConcurrentDictionary<string, object> _actions = new();
    private readonly ConcurrentDictionary<string, object> _members = new();

    /// <summary>
    /// 唯一方法名前置缓存：键为 (名称, 家族)。方法是 name 在实例类型中唯一时写入，
    /// 成员是解析成功后直接写入；键上的家族位保证方法与成员、各代理家族之间不会互相覆盖。
    /// 命中时不再拼接含泛型形状的完整缓存键，是实例调用热路径的第一层。
    /// </summary>
    private readonly ConcurrentDictionary<MemberKey, object> _uniqueProxies = new();

    internal ScriptObject(CompiledScript script, object instance)
    {
        Script = script;
        Instance = instance;
        InstanceType = instance.GetType();
    }

    public object? Invoke(string methodName, params object?[]? args) =>
        Script.Invoke(Instance, methodName, args);

    public T Invoke<T>(string methodName, params object?[]? args) =>
        CompiledScript.ConvertResult<T>(Invoke(methodName, args));

    public Task<T> InvokeAsync<T>(string methodName, params object?[]? args) =>
        CompiledScript.AwaitResult<T>(Invoke(methodName, args));

    public object? Get(string memberName) => Get<object?>(memberName);

    public T Get<T>(string memberName)
    {
        var uniqueKey = new MemberKey(memberName, MethodKind.Get);
        if (_uniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is Func<object?, T> uniqueGetter)
        {
            return uniqueGetter(Instance);
        }

        var key = CacheKey(memberName, "get", typeof(T));
        if (_members.TryGetValue(key, out var cached) && cached is Func<object?, T> getter)
        {
            return getter(Instance);
        }

        getter = MemberAccessor.GetGetter<T>(InstanceType, key)
            ?? MemberAccessor.CreateGetter<T>(InstanceType, key,
                CompiledScript.FindMember(InstanceType, memberName, writable: false), Instance);
        _members[key] = getter;
        _uniqueProxies[uniqueKey] = getter;
        return getter(Instance);
    }

    public void Set(string memberName, object? value) => Set<object?>(memberName, value);

    public void Set<T>(string memberName, T value)
    {
        var uniqueKey = new MemberKey(memberName, MethodKind.Set);
        if (_uniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is Action<object?, T> uniqueSetter)
        {
            uniqueSetter(Instance, value);
            return;
        }

        var key = CacheKey(memberName, "set", typeof(T));
        if (_members.TryGetValue(key, out var cached) && cached is Action<object?, T> setter)
        {
            setter(Instance, value);
            return;
        }

        setter = MemberAccessor.GetSetter<T>(InstanceType, key)
            ?? MemberAccessor.CreateSetter<T>(InstanceType, key,
                CompiledScript.FindMember(InstanceType, memberName, writable: true), Instance);
        _members[key] = setter;
        _uniqueProxies[uniqueKey] = setter;
        setter(Instance, value);
    }

    public ScriptObjectActionMethod CreateActionMethod(string methodName)
    {
        var uniqueKey = new MemberKey(methodName, MethodKind.Action);
        if (_uniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptObjectActionMethod uniqueProxy)
        {
            return uniqueProxy;
        }

        // 类型级唯一层命中说明方法名在该类型中唯一，直接构造对象级代理，不拼接形状键。
        var open = ScriptObjectFuncHelper.GetAction(InstanceType, uniqueKey);
        if (open is not null)
        {
            var shared = new ScriptObjectActionMethod(this, open);
            _uniqueProxies[uniqueKey] = shared;
            return shared;
        }

        var key = CacheKey(methodName, "action");
        if (_actions.TryGetValue(key, out var cachedHit) && cachedHit is ScriptObjectActionMethod cachedProxy)
        {
            return cachedProxy;
        }

        open = ScriptObjectFuncHelper.GetAction(InstanceType, key);
        if (open is null)
        {
            var (overloads, method) = Script.FindInstanceMethod(Instance, methodName, 0);
            open = ScriptObjectFuncHelper.CreateAction(InstanceType, uniqueKey, key, overloads, method);
            var created = open is not null ? new ScriptObjectActionMethod(this, open) : new ScriptObjectActionMethod(this, method);
            _actions[key] = created;
            if (overloads == 1)
            {
                _uniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        var proxy = new ScriptObjectActionMethod(this, open);
        _actions[key] = proxy;
        return proxy;
    }

    public ScriptObjectActionMethod<T1> CreateActionMethod<T1>(string methodName)
    {
        var uniqueKey = new MemberKey(methodName, MethodKind.Action);
        if (_uniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptObjectActionMethod<T1> uniqueProxy)
        {
            return uniqueProxy;
        }

        // 类型级唯一层命中说明方法名在该类型中唯一，直接构造对象级代理，不拼接形状键。
        var open = ScriptObjectFuncHelper.GetAction<T1>(InstanceType, uniqueKey);
        if (open is not null)
        {
            var shared = new ScriptObjectActionMethod<T1>(this, open);
            _uniqueProxies[uniqueKey] = shared;
            return shared;
        }

        var key = CacheKey(methodName, "action", typeof(T1));
        if (_actions.TryGetValue(key, out var cachedHit) && cachedHit is ScriptObjectActionMethod<T1> cachedProxy)
        {
            return cachedProxy;
        }

        open = ScriptObjectFuncHelper.GetAction<T1>(InstanceType, key);
        if (open is null)
        {
            var (overloads, method) = Script.FindInstanceMethod(Instance, methodName, 1, [typeof(T1)]);
            open = ScriptObjectFuncHelper.CreateAction<T1>(InstanceType, uniqueKey, key, overloads, method);
            var created = open is not null ? new ScriptObjectActionMethod<T1>(this, open) : new ScriptObjectActionMethod<T1>(this, method);
            _actions[key] = created;
            if (overloads == 1)
            {
                _uniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        var proxy = new ScriptObjectActionMethod<T1>(this, open);
        _actions[key] = proxy;
        return proxy;
    }

    public ScriptObjectActionMethod<T1, T2> CreateActionMethod<T1, T2>(string methodName)
    {
        var uniqueKey = new MemberKey(methodName, MethodKind.Action);
        if (_uniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptObjectActionMethod<T1, T2> uniqueProxy)
        {
            return uniqueProxy;
        }

        // 类型级唯一层命中说明方法名在该类型中唯一，直接构造对象级代理，不拼接形状键。
        var open = ScriptObjectFuncHelper.GetAction<T1, T2>(InstanceType, uniqueKey);
        if (open is not null)
        {
            var shared = new ScriptObjectActionMethod<T1, T2>(this, open);
            _uniqueProxies[uniqueKey] = shared;
            return shared;
        }

        var key = CacheKey(methodName, "action", typeof(T1), typeof(T2));
        if (_actions.TryGetValue(key, out var cachedHit) && cachedHit is ScriptObjectActionMethod<T1, T2> cachedProxy)
        {
            return cachedProxy;
        }

        open = ScriptObjectFuncHelper.GetAction<T1, T2>(InstanceType, key);
        if (open is null)
        {
            var (overloads, method) = Script.FindInstanceMethod(Instance, methodName, 2, [typeof(T1), typeof(T2)]);
            open = ScriptObjectFuncHelper.CreateAction<T1, T2>(InstanceType, uniqueKey, key, overloads, method);
            var created = open is not null ? new ScriptObjectActionMethod<T1, T2>(this, open) : new ScriptObjectActionMethod<T1, T2>(this, method);
            _actions[key] = created;
            if (overloads == 1)
            {
                _uniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        var proxy = new ScriptObjectActionMethod<T1, T2>(this, open);
        _actions[key] = proxy;
        return proxy;
    }

    public ScriptObjectActionMethod<T1, T2, T3> CreateActionMethod<T1, T2, T3>(string methodName)
    {
        var uniqueKey = new MemberKey(methodName, MethodKind.Action);
        if (_uniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptObjectActionMethod<T1, T2, T3> uniqueProxy)
        {
            return uniqueProxy;
        }

        // 类型级唯一层命中说明方法名在该类型中唯一，直接构造对象级代理，不拼接形状键。
        var open = ScriptObjectFuncHelper.GetAction<T1, T2, T3>(InstanceType, uniqueKey);
        if (open is not null)
        {
            var shared = new ScriptObjectActionMethod<T1, T2, T3>(this, open);
            _uniqueProxies[uniqueKey] = shared;
            return shared;
        }

        var key = CacheKey(methodName, "action", typeof(T1), typeof(T2), typeof(T3));
        if (_actions.TryGetValue(key, out var cachedHit) && cachedHit is ScriptObjectActionMethod<T1, T2, T3> cachedProxy)
        {
            return cachedProxy;
        }

        open = ScriptObjectFuncHelper.GetAction<T1, T2, T3>(InstanceType, key);
        if (open is null)
        {
            var (overloads, method) = Script.FindInstanceMethod(Instance, methodName, 3, [typeof(T1), typeof(T2), typeof(T3)]);
            open = ScriptObjectFuncHelper.CreateAction<T1, T2, T3>(InstanceType, uniqueKey, key, overloads, method);
            var created = open is not null ? new ScriptObjectActionMethod<T1, T2, T3>(this, open) : new ScriptObjectActionMethod<T1, T2, T3>(this, method);
            _actions[key] = created;
            if (overloads == 1)
            {
                _uniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        var proxy = new ScriptObjectActionMethod<T1, T2, T3>(this, open);
        _actions[key] = proxy;
        return proxy;
    }

    public ScriptObjectActionMethod<T1, T2, T3, T4> CreateActionMethod<T1, T2, T3, T4>(string methodName)
    {
        var uniqueKey = new MemberKey(methodName, MethodKind.Action);
        if (_uniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptObjectActionMethod<T1, T2, T3, T4> uniqueProxy)
        {
            return uniqueProxy;
        }

        // 类型级唯一层命中说明方法名在该类型中唯一，直接构造对象级代理，不拼接形状键。
        var open = ScriptObjectFuncHelper.GetAction<T1, T2, T3, T4>(InstanceType, uniqueKey);
        if (open is not null)
        {
            var shared = new ScriptObjectActionMethod<T1, T2, T3, T4>(this, open);
            _uniqueProxies[uniqueKey] = shared;
            return shared;
        }

        var key = CacheKey(methodName, "action", typeof(T1), typeof(T2), typeof(T3), typeof(T4));
        if (_actions.TryGetValue(key, out var cachedHit) && cachedHit is ScriptObjectActionMethod<T1, T2, T3, T4> cachedProxy)
        {
            return cachedProxy;
        }

        open = ScriptObjectFuncHelper.GetAction<T1, T2, T3, T4>(InstanceType, key);
        if (open is null)
        {
            var (overloads, method) = Script.FindInstanceMethod(Instance, methodName, 4, [typeof(T1), typeof(T2), typeof(T3), typeof(T4)]);
            open = ScriptObjectFuncHelper.CreateAction<T1, T2, T3, T4>(InstanceType, uniqueKey, key, overloads, method);
            var created = open is not null ? new ScriptObjectActionMethod<T1, T2, T3, T4>(this, open) : new ScriptObjectActionMethod<T1, T2, T3, T4>(this, method);
            _actions[key] = created;
            if (overloads == 1)
            {
                _uniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        var proxy = new ScriptObjectActionMethod<T1, T2, T3, T4>(this, open);
        _actions[key] = proxy;
        return proxy;
    }

    public ScriptObjectActionMethod<T1, T2, T3, T4, T5> CreateActionMethod<T1, T2, T3, T4, T5>(string methodName)
    {
        var uniqueKey = new MemberKey(methodName, MethodKind.Action);
        if (_uniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptObjectActionMethod<T1, T2, T3, T4, T5> uniqueProxy)
        {
            return uniqueProxy;
        }

        // 类型级唯一层命中说明方法名在该类型中唯一，直接构造对象级代理，不拼接形状键。
        var open = ScriptObjectFuncHelper.GetAction<T1, T2, T3, T4, T5>(InstanceType, uniqueKey);
        if (open is not null)
        {
            var shared = new ScriptObjectActionMethod<T1, T2, T3, T4, T5>(this, open);
            _uniqueProxies[uniqueKey] = shared;
            return shared;
        }

        var key = CacheKey(methodName, "action", typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5));
        if (_actions.TryGetValue(key, out var cachedHit) && cachedHit is ScriptObjectActionMethod<T1, T2, T3, T4, T5> cachedProxy)
        {
            return cachedProxy;
        }

        open = ScriptObjectFuncHelper.GetAction<T1, T2, T3, T4, T5>(InstanceType, key);
        if (open is null)
        {
            var (overloads, method) = Script.FindInstanceMethod(Instance, methodName, 5, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5)]);
            open = ScriptObjectFuncHelper.CreateAction<T1, T2, T3, T4, T5>(InstanceType, uniqueKey, key, overloads, method);
            var created = open is not null ? new ScriptObjectActionMethod<T1, T2, T3, T4, T5>(this, open) : new ScriptObjectActionMethod<T1, T2, T3, T4, T5>(this, method);
            _actions[key] = created;
            if (overloads == 1)
            {
                _uniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        var proxy = new ScriptObjectActionMethod<T1, T2, T3, T4, T5>(this, open);
        _actions[key] = proxy;
        return proxy;
    }

    public ScriptObjectFuncMethod<TResult> CreateFuncMethod<TResult>(string methodName)
    {
        var uniqueKey = new MemberKey(methodName, MethodKind.Func);
        if (_uniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptObjectFuncMethod<TResult> uniqueProxy)
        {
            return uniqueProxy;
        }

        // 类型级唯一层命中说明方法名在该类型中唯一，直接构造对象级代理，不拼接形状键。
        var open = ScriptObjectFuncHelper.GetFunc<TResult>(InstanceType, uniqueKey);
        if (open is not null)
        {
            var shared = new ScriptObjectFuncMethod<TResult>(this, open);
            _uniqueProxies[uniqueKey] = shared;
            return shared;
        }

        var key = CacheKey(methodName, "func", typeof(TResult));
        if (_actions.TryGetValue(key, out var cachedHit) && cachedHit is ScriptObjectFuncMethod<TResult> cachedProxy)
        {
            return cachedProxy;
        }

        open = ScriptObjectFuncHelper.GetFunc<TResult>(InstanceType, key);
        if (open is null)
        {
            var (overloads, method) = Script.FindInstanceMethod(Instance, methodName, 0);
            open = ScriptObjectFuncHelper.CreateFunc<TResult>(InstanceType, uniqueKey, key, overloads, method);
            var created = open is not null ? new ScriptObjectFuncMethod<TResult>(this, open) : new ScriptObjectFuncMethod<TResult>(this, method);
            _actions[key] = created;
            if (overloads == 1)
            {
                _uniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        var proxy = new ScriptObjectFuncMethod<TResult>(this, open);
        _actions[key] = proxy;
        return proxy;
    }

    public ScriptObjectFuncMethod<T1, TResult> CreateFuncMethod<T1, TResult>(string methodName)
    {
        var uniqueKey = new MemberKey(methodName, MethodKind.Func);
        if (_uniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptObjectFuncMethod<T1, TResult> uniqueProxy)
        {
            return uniqueProxy;
        }

        // 类型级唯一层命中说明方法名在该类型中唯一，直接构造对象级代理，不拼接形状键。
        var open = ScriptObjectFuncHelper.GetFunc<T1, TResult>(InstanceType, uniqueKey);
        if (open is not null)
        {
            var shared = new ScriptObjectFuncMethod<T1, TResult>(this, open);
            _uniqueProxies[uniqueKey] = shared;
            return shared;
        }

        var key = CacheKey(methodName, "func", typeof(T1), typeof(TResult));
        if (_actions.TryGetValue(key, out var cachedHit) && cachedHit is ScriptObjectFuncMethod<T1, TResult> cachedProxy)
        {
            return cachedProxy;
        }

        open = ScriptObjectFuncHelper.GetFunc<T1, TResult>(InstanceType, key);
        if (open is null)
        {
            var (overloads, method) = Script.FindInstanceMethod(Instance, methodName, 1, [typeof(T1)]);
            open = ScriptObjectFuncHelper.CreateFunc<T1, TResult>(InstanceType, uniqueKey, key, overloads, method);
            var created = open is not null ? new ScriptObjectFuncMethod<T1, TResult>(this, open) : new ScriptObjectFuncMethod<T1, TResult>(this, method);
            _actions[key] = created;
            if (overloads == 1)
            {
                _uniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        var proxy = new ScriptObjectFuncMethod<T1, TResult>(this, open);
        _actions[key] = proxy;
        return proxy;
    }

    public ScriptObjectFuncMethod<T1, T2, TResult> CreateFuncMethod<T1, T2, TResult>(string methodName)
    {
        var uniqueKey = new MemberKey(methodName, MethodKind.Func);
        if (_uniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptObjectFuncMethod<T1, T2, TResult> uniqueProxy)
        {
            return uniqueProxy;
        }

        // 类型级唯一层命中说明方法名在该类型中唯一，直接构造对象级代理，不拼接形状键。
        var open = ScriptObjectFuncHelper.GetFunc<T1, T2, TResult>(InstanceType, uniqueKey);
        if (open is not null)
        {
            var shared = new ScriptObjectFuncMethod<T1, T2, TResult>(this, open);
            _uniqueProxies[uniqueKey] = shared;
            return shared;
        }

        var key = CacheKey(methodName, "func", typeof(T1), typeof(T2), typeof(TResult));
        if (_actions.TryGetValue(key, out var cachedHit) && cachedHit is ScriptObjectFuncMethod<T1, T2, TResult> cachedProxy)
        {
            return cachedProxy;
        }

        open = ScriptObjectFuncHelper.GetFunc<T1, T2, TResult>(InstanceType, key);
        if (open is null)
        {
            var (overloads, method) = Script.FindInstanceMethod(Instance, methodName, 2, [typeof(T1), typeof(T2)]);
            open = ScriptObjectFuncHelper.CreateFunc<T1, T2, TResult>(InstanceType, uniqueKey, key, overloads, method);
            var created = open is not null ? new ScriptObjectFuncMethod<T1, T2, TResult>(this, open) : new ScriptObjectFuncMethod<T1, T2, TResult>(this, method);
            _actions[key] = created;
            if (overloads == 1)
            {
                _uniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        var proxy = new ScriptObjectFuncMethod<T1, T2, TResult>(this, open);
        _actions[key] = proxy;
        return proxy;
    }

    public ScriptObjectFuncMethod<T1, T2, T3, TResult> CreateFuncMethod<T1, T2, T3, TResult>(string methodName)
    {
        var uniqueKey = new MemberKey(methodName, MethodKind.Func);
        if (_uniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptObjectFuncMethod<T1, T2, T3, TResult> uniqueProxy)
        {
            return uniqueProxy;
        }

        // 类型级唯一层命中说明方法名在该类型中唯一，直接构造对象级代理，不拼接形状键。
        var open = ScriptObjectFuncHelper.GetFunc<T1, T2, T3, TResult>(InstanceType, uniqueKey);
        if (open is not null)
        {
            var shared = new ScriptObjectFuncMethod<T1, T2, T3, TResult>(this, open);
            _uniqueProxies[uniqueKey] = shared;
            return shared;
        }

        var key = CacheKey(methodName, "func", typeof(T1), typeof(T2), typeof(T3), typeof(TResult));
        if (_actions.TryGetValue(key, out var cachedHit) && cachedHit is ScriptObjectFuncMethod<T1, T2, T3, TResult> cachedProxy)
        {
            return cachedProxy;
        }

        open = ScriptObjectFuncHelper.GetFunc<T1, T2, T3, TResult>(InstanceType, key);
        if (open is null)
        {
            var (overloads, method) = Script.FindInstanceMethod(Instance, methodName, 3, [typeof(T1), typeof(T2), typeof(T3)]);
            open = ScriptObjectFuncHelper.CreateFunc<T1, T2, T3, TResult>(InstanceType, uniqueKey, key, overloads, method);
            var created = open is not null ? new ScriptObjectFuncMethod<T1, T2, T3, TResult>(this, open) : new ScriptObjectFuncMethod<T1, T2, T3, TResult>(this, method);
            _actions[key] = created;
            if (overloads == 1)
            {
                _uniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        var proxy = new ScriptObjectFuncMethod<T1, T2, T3, TResult>(this, open);
        _actions[key] = proxy;
        return proxy;
    }

    public ScriptObjectFuncMethod<T1, T2, T3, T4, TResult> CreateFuncMethod<T1, T2, T3, T4, TResult>(string methodName)
    {
        var uniqueKey = new MemberKey(methodName, MethodKind.Func);
        if (_uniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptObjectFuncMethod<T1, T2, T3, T4, TResult> uniqueProxy)
        {
            return uniqueProxy;
        }

        // 类型级唯一层命中说明方法名在该类型中唯一，直接构造对象级代理，不拼接形状键。
        var open = ScriptObjectFuncHelper.GetFunc<T1, T2, T3, T4, TResult>(InstanceType, uniqueKey);
        if (open is not null)
        {
            var shared = new ScriptObjectFuncMethod<T1, T2, T3, T4, TResult>(this, open);
            _uniqueProxies[uniqueKey] = shared;
            return shared;
        }

        var key = CacheKey(methodName, "func", typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(TResult));
        if (_actions.TryGetValue(key, out var cachedHit) && cachedHit is ScriptObjectFuncMethod<T1, T2, T3, T4, TResult> cachedProxy)
        {
            return cachedProxy;
        }

        open = ScriptObjectFuncHelper.GetFunc<T1, T2, T3, T4, TResult>(InstanceType, key);
        if (open is null)
        {
            var (overloads, method) = Script.FindInstanceMethod(Instance, methodName, 4, [typeof(T1), typeof(T2), typeof(T3), typeof(T4)]);
            open = ScriptObjectFuncHelper.CreateFunc<T1, T2, T3, T4, TResult>(InstanceType, uniqueKey, key, overloads, method);
            var created = open is not null ? new ScriptObjectFuncMethod<T1, T2, T3, T4, TResult>(this, open) : new ScriptObjectFuncMethod<T1, T2, T3, T4, TResult>(this, method);
            _actions[key] = created;
            if (overloads == 1)
            {
                _uniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        var proxy = new ScriptObjectFuncMethod<T1, T2, T3, T4, TResult>(this, open);
        _actions[key] = proxy;
        return proxy;
    }

    public ScriptObjectFuncMethod<T1, T2, T3, T4, T5, TResult> CreateFuncMethod<T1, T2, T3, T4, T5, TResult>(string methodName)
    {
        var uniqueKey = new MemberKey(methodName, MethodKind.Func);
        if (_uniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptObjectFuncMethod<T1, T2, T3, T4, T5, TResult> uniqueProxy)
        {
            return uniqueProxy;
        }

        // 类型级唯一层命中说明方法名在该类型中唯一，直接构造对象级代理，不拼接形状键。
        var open = ScriptObjectFuncHelper.GetFunc<T1, T2, T3, T4, T5, TResult>(InstanceType, uniqueKey);
        if (open is not null)
        {
            var shared = new ScriptObjectFuncMethod<T1, T2, T3, T4, T5, TResult>(this, open);
            _uniqueProxies[uniqueKey] = shared;
            return shared;
        }

        var key = CacheKey(methodName, "func", typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(TResult));
        if (_actions.TryGetValue(key, out var cachedHit) && cachedHit is ScriptObjectFuncMethod<T1, T2, T3, T4, T5, TResult> cachedProxy)
        {
            return cachedProxy;
        }

        open = ScriptObjectFuncHelper.GetFunc<T1, T2, T3, T4, T5, TResult>(InstanceType, key);
        if (open is null)
        {
            var (overloads, method) = Script.FindInstanceMethod(Instance, methodName, 5, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5)]);
            open = ScriptObjectFuncHelper.CreateFunc<T1, T2, T3, T4, T5, TResult>(InstanceType, uniqueKey, key, overloads, method);
            var created = open is not null ? new ScriptObjectFuncMethod<T1, T2, T3, T4, T5, TResult>(this, open) : new ScriptObjectFuncMethod<T1, T2, T3, T4, T5, TResult>(this, method);
            _actions[key] = created;
            if (overloads == 1)
            {
                _uniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        var proxy = new ScriptObjectFuncMethod<T1, T2, T3, T4, T5, TResult>(this, open);
        _actions[key] = proxy;
        return proxy;
    }

    public ScriptObjectAsyncActionMethod CreateAsyncActionMethod(string methodName)
    {
        var uniqueKey = new MemberKey(methodName, MethodKind.AsyncAction);
        if (_uniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptObjectAsyncActionMethod uniqueProxy)
        {
            return uniqueProxy;
        }

        // 类型级唯一层命中说明方法名在该类型中唯一，直接构造对象级代理，不拼接形状键。
        var open = ScriptObjectFuncHelper.GetAsyncAction(InstanceType, uniqueKey);
        if (open is not null)
        {
            var shared = new ScriptObjectAsyncActionMethod(this, open);
            _uniqueProxies[uniqueKey] = shared;
            return shared;
        }

        var key = CacheKey(methodName, "async-action");
        if (_actions.TryGetValue(key, out var cachedHit) && cachedHit is ScriptObjectAsyncActionMethod cachedProxy)
        {
            return cachedProxy;
        }

        open = ScriptObjectFuncHelper.GetAsyncAction(InstanceType, key);
        if (open is null)
        {
            var (overloads, method) = Script.FindInstanceMethod(Instance, methodName, 0);
            open = ScriptObjectFuncHelper.CreateAsyncAction(InstanceType, uniqueKey, key, overloads, method);
            var created = open is not null ? new ScriptObjectAsyncActionMethod(this, open) : new ScriptObjectAsyncActionMethod(this, method);
            _actions[key] = created;
            if (overloads == 1)
            {
                _uniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        var proxy = new ScriptObjectAsyncActionMethod(this, open);
        _actions[key] = proxy;
        return proxy;
    }

    public ScriptObjectAsyncActionMethod<T1> CreateAsyncActionMethod<T1>(string methodName)
    {
        var uniqueKey = new MemberKey(methodName, MethodKind.AsyncAction);
        if (_uniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptObjectAsyncActionMethod<T1> uniqueProxy)
        {
            return uniqueProxy;
        }

        // 类型级唯一层命中说明方法名在该类型中唯一，直接构造对象级代理，不拼接形状键。
        var open = ScriptObjectFuncHelper.GetAsyncAction<T1>(InstanceType, uniqueKey);
        if (open is not null)
        {
            var shared = new ScriptObjectAsyncActionMethod<T1>(this, open);
            _uniqueProxies[uniqueKey] = shared;
            return shared;
        }

        var key = CacheKey(methodName, "async-action", typeof(T1));
        if (_actions.TryGetValue(key, out var cachedHit) && cachedHit is ScriptObjectAsyncActionMethod<T1> cachedProxy)
        {
            return cachedProxy;
        }

        open = ScriptObjectFuncHelper.GetAsyncAction<T1>(InstanceType, key);
        if (open is null)
        {
            var (overloads, method) = Script.FindInstanceMethod(Instance, methodName, 1, [typeof(T1)]);
            open = ScriptObjectFuncHelper.CreateAsyncAction<T1>(InstanceType, uniqueKey, key, overloads, method);
            var created = open is not null ? new ScriptObjectAsyncActionMethod<T1>(this, open) : new ScriptObjectAsyncActionMethod<T1>(this, method);
            _actions[key] = created;
            if (overloads == 1)
            {
                _uniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        var proxy = new ScriptObjectAsyncActionMethod<T1>(this, open);
        _actions[key] = proxy;
        return proxy;
    }

    public ScriptObjectAsyncActionMethod<T1, T2> CreateAsyncActionMethod<T1, T2>(string methodName)
    {
        var uniqueKey = new MemberKey(methodName, MethodKind.AsyncAction);
        if (_uniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptObjectAsyncActionMethod<T1, T2> uniqueProxy)
        {
            return uniqueProxy;
        }

        // 类型级唯一层命中说明方法名在该类型中唯一，直接构造对象级代理，不拼接形状键。
        var open = ScriptObjectFuncHelper.GetAsyncAction<T1, T2>(InstanceType, uniqueKey);
        if (open is not null)
        {
            var shared = new ScriptObjectAsyncActionMethod<T1, T2>(this, open);
            _uniqueProxies[uniqueKey] = shared;
            return shared;
        }

        var key = CacheKey(methodName, "async-action", typeof(T1), typeof(T2));
        if (_actions.TryGetValue(key, out var cachedHit) && cachedHit is ScriptObjectAsyncActionMethod<T1, T2> cachedProxy)
        {
            return cachedProxy;
        }

        open = ScriptObjectFuncHelper.GetAsyncAction<T1, T2>(InstanceType, key);
        if (open is null)
        {
            var (overloads, method) = Script.FindInstanceMethod(Instance, methodName, 2, [typeof(T1), typeof(T2)]);
            open = ScriptObjectFuncHelper.CreateAsyncAction<T1, T2>(InstanceType, uniqueKey, key, overloads, method);
            var created = open is not null ? new ScriptObjectAsyncActionMethod<T1, T2>(this, open) : new ScriptObjectAsyncActionMethod<T1, T2>(this, method);
            _actions[key] = created;
            if (overloads == 1)
            {
                _uniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        var proxy = new ScriptObjectAsyncActionMethod<T1, T2>(this, open);
        _actions[key] = proxy;
        return proxy;
    }

    public ScriptObjectAsyncActionMethod<T1, T2, T3> CreateAsyncActionMethod<T1, T2, T3>(string methodName)
    {
        var uniqueKey = new MemberKey(methodName, MethodKind.AsyncAction);
        if (_uniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptObjectAsyncActionMethod<T1, T2, T3> uniqueProxy)
        {
            return uniqueProxy;
        }

        // 类型级唯一层命中说明方法名在该类型中唯一，直接构造对象级代理，不拼接形状键。
        var open = ScriptObjectFuncHelper.GetAsyncAction<T1, T2, T3>(InstanceType, uniqueKey);
        if (open is not null)
        {
            var shared = new ScriptObjectAsyncActionMethod<T1, T2, T3>(this, open);
            _uniqueProxies[uniqueKey] = shared;
            return shared;
        }

        var key = CacheKey(methodName, "async-action", typeof(T1), typeof(T2), typeof(T3));
        if (_actions.TryGetValue(key, out var cachedHit) && cachedHit is ScriptObjectAsyncActionMethod<T1, T2, T3> cachedProxy)
        {
            return cachedProxy;
        }

        open = ScriptObjectFuncHelper.GetAsyncAction<T1, T2, T3>(InstanceType, key);
        if (open is null)
        {
            var (overloads, method) = Script.FindInstanceMethod(Instance, methodName, 3, [typeof(T1), typeof(T2), typeof(T3)]);
            open = ScriptObjectFuncHelper.CreateAsyncAction<T1, T2, T3>(InstanceType, uniqueKey, key, overloads, method);
            var created = open is not null ? new ScriptObjectAsyncActionMethod<T1, T2, T3>(this, open) : new ScriptObjectAsyncActionMethod<T1, T2, T3>(this, method);
            _actions[key] = created;
            if (overloads == 1)
            {
                _uniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        var proxy = new ScriptObjectAsyncActionMethod<T1, T2, T3>(this, open);
        _actions[key] = proxy;
        return proxy;
    }

    public ScriptObjectAsyncActionMethod<T1, T2, T3, T4> CreateAsyncActionMethod<T1, T2, T3, T4>(string methodName)
    {
        var uniqueKey = new MemberKey(methodName, MethodKind.AsyncAction);
        if (_uniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptObjectAsyncActionMethod<T1, T2, T3, T4> uniqueProxy)
        {
            return uniqueProxy;
        }

        // 类型级唯一层命中说明方法名在该类型中唯一，直接构造对象级代理，不拼接形状键。
        var open = ScriptObjectFuncHelper.GetAsyncAction<T1, T2, T3, T4>(InstanceType, uniqueKey);
        if (open is not null)
        {
            var shared = new ScriptObjectAsyncActionMethod<T1, T2, T3, T4>(this, open);
            _uniqueProxies[uniqueKey] = shared;
            return shared;
        }

        var key = CacheKey(methodName, "async-action", typeof(T1), typeof(T2), typeof(T3), typeof(T4));
        if (_actions.TryGetValue(key, out var cachedHit) && cachedHit is ScriptObjectAsyncActionMethod<T1, T2, T3, T4> cachedProxy)
        {
            return cachedProxy;
        }

        open = ScriptObjectFuncHelper.GetAsyncAction<T1, T2, T3, T4>(InstanceType, key);
        if (open is null)
        {
            var (overloads, method) = Script.FindInstanceMethod(Instance, methodName, 4, [typeof(T1), typeof(T2), typeof(T3), typeof(T4)]);
            open = ScriptObjectFuncHelper.CreateAsyncAction<T1, T2, T3, T4>(InstanceType, uniqueKey, key, overloads, method);
            var created = open is not null ? new ScriptObjectAsyncActionMethod<T1, T2, T3, T4>(this, open) : new ScriptObjectAsyncActionMethod<T1, T2, T3, T4>(this, method);
            _actions[key] = created;
            if (overloads == 1)
            {
                _uniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        var proxy = new ScriptObjectAsyncActionMethod<T1, T2, T3, T4>(this, open);
        _actions[key] = proxy;
        return proxy;
    }

    public ScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5> CreateAsyncActionMethod<T1, T2, T3, T4, T5>(string methodName)
    {
        var uniqueKey = new MemberKey(methodName, MethodKind.AsyncAction);
        if (_uniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5> uniqueProxy)
        {
            return uniqueProxy;
        }

        // 类型级唯一层命中说明方法名在该类型中唯一，直接构造对象级代理，不拼接形状键。
        var open = ScriptObjectFuncHelper.GetAsyncAction<T1, T2, T3, T4, T5>(InstanceType, uniqueKey);
        if (open is not null)
        {
            var shared = new ScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5>(this, open);
            _uniqueProxies[uniqueKey] = shared;
            return shared;
        }

        var key = CacheKey(methodName, "async-action", typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5));
        if (_actions.TryGetValue(key, out var cachedHit) && cachedHit is ScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5> cachedProxy)
        {
            return cachedProxy;
        }

        open = ScriptObjectFuncHelper.GetAsyncAction<T1, T2, T3, T4, T5>(InstanceType, key);
        if (open is null)
        {
            var (overloads, method) = Script.FindInstanceMethod(Instance, methodName, 5, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5)]);
            open = ScriptObjectFuncHelper.CreateAsyncAction<T1, T2, T3, T4, T5>(InstanceType, uniqueKey, key, overloads, method);
            var created = open is not null ? new ScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5>(this, open) : new ScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5>(this, method);
            _actions[key] = created;
            if (overloads == 1)
            {
                _uniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        var proxy = new ScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5>(this, open);
        _actions[key] = proxy;
        return proxy;
    }

    public ScriptObjectAsyncFuncMethod<TResult> CreateAsyncFuncMethod<TResult>(string methodName)
    {
        var uniqueKey = new MemberKey(methodName, MethodKind.AsyncFunc);
        if (_uniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptObjectAsyncFuncMethod<TResult> uniqueProxy)
        {
            return uniqueProxy;
        }

        // 类型级唯一层命中说明方法名在该类型中唯一，直接构造对象级代理，不拼接形状键。
        var open = ScriptObjectFuncHelper.GetAsyncFunc<TResult>(InstanceType, uniqueKey);
        if (open is not null)
        {
            var shared = new ScriptObjectAsyncFuncMethod<TResult>(this, open);
            _uniqueProxies[uniqueKey] = shared;
            return shared;
        }

        var key = CacheKey(methodName, "async-func", typeof(TResult));
        if (_actions.TryGetValue(key, out var cachedHit) && cachedHit is ScriptObjectAsyncFuncMethod<TResult> cachedProxy)
        {
            return cachedProxy;
        }

        open = ScriptObjectFuncHelper.GetAsyncFunc<TResult>(InstanceType, key);
        if (open is null)
        {
            var (overloads, method) = Script.FindInstanceMethod(Instance, methodName, 0);
            open = ScriptObjectFuncHelper.CreateAsyncFunc<TResult>(InstanceType, uniqueKey, key, overloads, method);
            var created = open is not null ? new ScriptObjectAsyncFuncMethod<TResult>(this, open) : new ScriptObjectAsyncFuncMethod<TResult>(this, method);
            _actions[key] = created;
            if (overloads == 1)
            {
                _uniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        var proxy = new ScriptObjectAsyncFuncMethod<TResult>(this, open);
        _actions[key] = proxy;
        return proxy;
    }

    public ScriptObjectAsyncFuncMethod<T1, TResult> CreateAsyncFuncMethod<T1, TResult>(string methodName)
    {
        var uniqueKey = new MemberKey(methodName, MethodKind.AsyncFunc);
        if (_uniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptObjectAsyncFuncMethod<T1, TResult> uniqueProxy)
        {
            return uniqueProxy;
        }

        // 类型级唯一层命中说明方法名在该类型中唯一，直接构造对象级代理，不拼接形状键。
        var open = ScriptObjectFuncHelper.GetAsyncFunc<T1, TResult>(InstanceType, uniqueKey);
        if (open is not null)
        {
            var shared = new ScriptObjectAsyncFuncMethod<T1, TResult>(this, open);
            _uniqueProxies[uniqueKey] = shared;
            return shared;
        }

        var key = CacheKey(methodName, "async-func", typeof(T1), typeof(TResult));
        if (_actions.TryGetValue(key, out var cachedHit) && cachedHit is ScriptObjectAsyncFuncMethod<T1, TResult> cachedProxy)
        {
            return cachedProxy;
        }

        open = ScriptObjectFuncHelper.GetAsyncFunc<T1, TResult>(InstanceType, key);
        if (open is null)
        {
            var (overloads, method) = Script.FindInstanceMethod(Instance, methodName, 1, [typeof(T1)]);
            open = ScriptObjectFuncHelper.CreateAsyncFunc<T1, TResult>(InstanceType, uniqueKey, key, overloads, method);
            var created = open is not null ? new ScriptObjectAsyncFuncMethod<T1, TResult>(this, open) : new ScriptObjectAsyncFuncMethod<T1, TResult>(this, method);
            _actions[key] = created;
            if (overloads == 1)
            {
                _uniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        var proxy = new ScriptObjectAsyncFuncMethod<T1, TResult>(this, open);
        _actions[key] = proxy;
        return proxy;
    }

    public ScriptObjectAsyncFuncMethod<T1, T2, TResult> CreateAsyncFuncMethod<T1, T2, TResult>(string methodName)
    {
        var uniqueKey = new MemberKey(methodName, MethodKind.AsyncFunc);
        if (_uniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptObjectAsyncFuncMethod<T1, T2, TResult> uniqueProxy)
        {
            return uniqueProxy;
        }

        // 类型级唯一层命中说明方法名在该类型中唯一，直接构造对象级代理，不拼接形状键。
        var open = ScriptObjectFuncHelper.GetAsyncFunc<T1, T2, TResult>(InstanceType, uniqueKey);
        if (open is not null)
        {
            var shared = new ScriptObjectAsyncFuncMethod<T1, T2, TResult>(this, open);
            _uniqueProxies[uniqueKey] = shared;
            return shared;
        }

        var key = CacheKey(methodName, "async-func", typeof(T1), typeof(T2), typeof(TResult));
        if (_actions.TryGetValue(key, out var cachedHit) && cachedHit is ScriptObjectAsyncFuncMethod<T1, T2, TResult> cachedProxy)
        {
            return cachedProxy;
        }

        open = ScriptObjectFuncHelper.GetAsyncFunc<T1, T2, TResult>(InstanceType, key);
        if (open is null)
        {
            var (overloads, method) = Script.FindInstanceMethod(Instance, methodName, 2, [typeof(T1), typeof(T2)]);
            open = ScriptObjectFuncHelper.CreateAsyncFunc<T1, T2, TResult>(InstanceType, uniqueKey, key, overloads, method);
            var created = open is not null ? new ScriptObjectAsyncFuncMethod<T1, T2, TResult>(this, open) : new ScriptObjectAsyncFuncMethod<T1, T2, TResult>(this, method);
            _actions[key] = created;
            if (overloads == 1)
            {
                _uniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        var proxy = new ScriptObjectAsyncFuncMethod<T1, T2, TResult>(this, open);
        _actions[key] = proxy;
        return proxy;
    }

    public ScriptObjectAsyncFuncMethod<T1, T2, T3, TResult> CreateAsyncFuncMethod<T1, T2, T3, TResult>(string methodName)
    {
        var uniqueKey = new MemberKey(methodName, MethodKind.AsyncFunc);
        if (_uniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptObjectAsyncFuncMethod<T1, T2, T3, TResult> uniqueProxy)
        {
            return uniqueProxy;
        }

        // 类型级唯一层命中说明方法名在该类型中唯一，直接构造对象级代理，不拼接形状键。
        var open = ScriptObjectFuncHelper.GetAsyncFunc<T1, T2, T3, TResult>(InstanceType, uniqueKey);
        if (open is not null)
        {
            var shared = new ScriptObjectAsyncFuncMethod<T1, T2, T3, TResult>(this, open);
            _uniqueProxies[uniqueKey] = shared;
            return shared;
        }

        var key = CacheKey(methodName, "async-func", typeof(T1), typeof(T2), typeof(T3), typeof(TResult));
        if (_actions.TryGetValue(key, out var cachedHit) && cachedHit is ScriptObjectAsyncFuncMethod<T1, T2, T3, TResult> cachedProxy)
        {
            return cachedProxy;
        }

        open = ScriptObjectFuncHelper.GetAsyncFunc<T1, T2, T3, TResult>(InstanceType, key);
        if (open is null)
        {
            var (overloads, method) = Script.FindInstanceMethod(Instance, methodName, 3, [typeof(T1), typeof(T2), typeof(T3)]);
            open = ScriptObjectFuncHelper.CreateAsyncFunc<T1, T2, T3, TResult>(InstanceType, uniqueKey, key, overloads, method);
            var created = open is not null ? new ScriptObjectAsyncFuncMethod<T1, T2, T3, TResult>(this, open) : new ScriptObjectAsyncFuncMethod<T1, T2, T3, TResult>(this, method);
            _actions[key] = created;
            if (overloads == 1)
            {
                _uniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        var proxy = new ScriptObjectAsyncFuncMethod<T1, T2, T3, TResult>(this, open);
        _actions[key] = proxy;
        return proxy;
    }

    public ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, TResult> CreateAsyncFuncMethod<T1, T2, T3, T4, TResult>(string methodName)
    {
        var uniqueKey = new MemberKey(methodName, MethodKind.AsyncFunc);
        if (_uniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, TResult> uniqueProxy)
        {
            return uniqueProxy;
        }

        // 类型级唯一层命中说明方法名在该类型中唯一，直接构造对象级代理，不拼接形状键。
        var open = ScriptObjectFuncHelper.GetAsyncFunc<T1, T2, T3, T4, TResult>(InstanceType, uniqueKey);
        if (open is not null)
        {
            var shared = new ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, TResult>(this, open);
            _uniqueProxies[uniqueKey] = shared;
            return shared;
        }

        var key = CacheKey(methodName, "async-func", typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(TResult));
        if (_actions.TryGetValue(key, out var cachedHit) && cachedHit is ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, TResult> cachedProxy)
        {
            return cachedProxy;
        }

        open = ScriptObjectFuncHelper.GetAsyncFunc<T1, T2, T3, T4, TResult>(InstanceType, key);
        if (open is null)
        {
            var (overloads, method) = Script.FindInstanceMethod(Instance, methodName, 4, [typeof(T1), typeof(T2), typeof(T3), typeof(T4)]);
            open = ScriptObjectFuncHelper.CreateAsyncFunc<T1, T2, T3, T4, TResult>(InstanceType, uniqueKey, key, overloads, method);
            var created = open is not null ? new ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, TResult>(this, open) : new ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, TResult>(this, method);
            _actions[key] = created;
            if (overloads == 1)
            {
                _uniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        var proxy = new ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, TResult>(this, open);
        _actions[key] = proxy;
        return proxy;
    }

    public ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, TResult> CreateAsyncFuncMethod<T1, T2, T3, T4, T5, TResult>(string methodName)
    {
        var uniqueKey = new MemberKey(methodName, MethodKind.AsyncFunc);
        if (_uniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, TResult> uniqueProxy)
        {
            return uniqueProxy;
        }

        // 类型级唯一层命中说明方法名在该类型中唯一，直接构造对象级代理，不拼接形状键。
        var open = ScriptObjectFuncHelper.GetAsyncFunc<T1, T2, T3, T4, T5, TResult>(InstanceType, uniqueKey);
        if (open is not null)
        {
            var shared = new ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, TResult>(this, open);
            _uniqueProxies[uniqueKey] = shared;
            return shared;
        }

        var key = CacheKey(methodName, "async-func", typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(TResult));
        if (_actions.TryGetValue(key, out var cachedHit) && cachedHit is ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, TResult> cachedProxy)
        {
            return cachedProxy;
        }

        open = ScriptObjectFuncHelper.GetAsyncFunc<T1, T2, T3, T4, T5, TResult>(InstanceType, key);
        if (open is null)
        {
            var (overloads, method) = Script.FindInstanceMethod(Instance, methodName, 5, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5)]);
            open = ScriptObjectFuncHelper.CreateAsyncFunc<T1, T2, T3, T4, T5, TResult>(InstanceType, uniqueKey, key, overloads, method);
            var created = open is not null ? new ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, TResult>(this, open) : new ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, TResult>(this, method);
            _actions[key] = created;
            if (overloads == 1)
            {
                _uniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        var proxy = new ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, TResult>(this, open);
        _actions[key] = proxy;
        return proxy;
    }

    public ScriptObjectActionMethod<T1, T2, T3, T4, T5, T6> CreateAction<T1, T2, T3, T4, T5, T6>(string methodName)
    {
        var uniqueKey = new MemberKey(methodName, MethodKind.Action);
        if (_uniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptObjectActionMethod<T1, T2, T3, T4, T5, T6> uniqueProxy)
        {
            return uniqueProxy;
        }

        // 类型级唯一层命中说明方法名在该类型中唯一，直接构造对象级代理，不拼接形状键。
        var open = ScriptObjectFuncHelper.GetAction<T1, T2, T3, T4, T5, T6>(InstanceType, uniqueKey);
        if (open is not null)
        {
            var shared = new ScriptObjectActionMethod<T1, T2, T3, T4, T5, T6>(this, open);
            _uniqueProxies[uniqueKey] = shared;
            return shared;
        }

        var key = CacheKey(methodName, "action", typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6));
        if (_actions.TryGetValue(key, out var cachedHit) && cachedHit is ScriptObjectActionMethod<T1, T2, T3, T4, T5, T6> cachedProxy)
        {
            return cachedProxy;
        }

        open = ScriptObjectFuncHelper.GetAction<T1, T2, T3, T4, T5, T6>(InstanceType, key);
        if (open is null)
        {
            var (overloads, method) = Script.FindInstanceMethod(Instance, methodName, 6, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6)]);
            open = ScriptObjectFuncHelper.CreateAction<T1, T2, T3, T4, T5, T6>(InstanceType, uniqueKey, key, overloads, method);
            var created = open is not null ? new ScriptObjectActionMethod<T1, T2, T3, T4, T5, T6>(this, open) : new ScriptObjectActionMethod<T1, T2, T3, T4, T5, T6>(this, method);
            _actions[key] = created;
            if (overloads == 1)
            {
                _uniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        var proxy = new ScriptObjectActionMethod<T1, T2, T3, T4, T5, T6>(this, open);
        _actions[key] = proxy;
        return proxy;
    }

    public ScriptObjectActionMethod<T1, T2, T3, T4, T5, T6, T7> CreateAction<T1, T2, T3, T4, T5, T6, T7>(string methodName)
    {
        var uniqueKey = new MemberKey(methodName, MethodKind.Action);
        if (_uniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptObjectActionMethod<T1, T2, T3, T4, T5, T6, T7> uniqueProxy)
        {
            return uniqueProxy;
        }

        // 类型级唯一层命中说明方法名在该类型中唯一，直接构造对象级代理，不拼接形状键。
        var open = ScriptObjectFuncHelper.GetAction<T1, T2, T3, T4, T5, T6, T7>(InstanceType, uniqueKey);
        if (open is not null)
        {
            var shared = new ScriptObjectActionMethod<T1, T2, T3, T4, T5, T6, T7>(this, open);
            _uniqueProxies[uniqueKey] = shared;
            return shared;
        }

        var key = CacheKey(methodName, "action", typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7));
        if (_actions.TryGetValue(key, out var cachedHit) && cachedHit is ScriptObjectActionMethod<T1, T2, T3, T4, T5, T6, T7> cachedProxy)
        {
            return cachedProxy;
        }

        open = ScriptObjectFuncHelper.GetAction<T1, T2, T3, T4, T5, T6, T7>(InstanceType, key);
        if (open is null)
        {
            var (overloads, method) = Script.FindInstanceMethod(Instance, methodName, 7, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7)]);
            open = ScriptObjectFuncHelper.CreateAction<T1, T2, T3, T4, T5, T6, T7>(InstanceType, uniqueKey, key, overloads, method);
            var created = open is not null ? new ScriptObjectActionMethod<T1, T2, T3, T4, T5, T6, T7>(this, open) : new ScriptObjectActionMethod<T1, T2, T3, T4, T5, T6, T7>(this, method);
            _actions[key] = created;
            if (overloads == 1)
            {
                _uniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        var proxy = new ScriptObjectActionMethod<T1, T2, T3, T4, T5, T6, T7>(this, open);
        _actions[key] = proxy;
        return proxy;
    }

    public ScriptObjectActionMethod<T1, T2, T3, T4, T5, T6, T7, T8> CreateAction<T1, T2, T3, T4, T5, T6, T7, T8>(string methodName)
    {
        var uniqueKey = new MemberKey(methodName, MethodKind.Action);
        if (_uniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptObjectActionMethod<T1, T2, T3, T4, T5, T6, T7, T8> uniqueProxy)
        {
            return uniqueProxy;
        }

        // 类型级唯一层命中说明方法名在该类型中唯一，直接构造对象级代理，不拼接形状键。
        var open = ScriptObjectFuncHelper.GetAction<T1, T2, T3, T4, T5, T6, T7, T8>(InstanceType, uniqueKey);
        if (open is not null)
        {
            var shared = new ScriptObjectActionMethod<T1, T2, T3, T4, T5, T6, T7, T8>(this, open);
            _uniqueProxies[uniqueKey] = shared;
            return shared;
        }

        var key = CacheKey(methodName, "action", typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8));
        if (_actions.TryGetValue(key, out var cachedHit) && cachedHit is ScriptObjectActionMethod<T1, T2, T3, T4, T5, T6, T7, T8> cachedProxy)
        {
            return cachedProxy;
        }

        open = ScriptObjectFuncHelper.GetAction<T1, T2, T3, T4, T5, T6, T7, T8>(InstanceType, key);
        if (open is null)
        {
            var (overloads, method) = Script.FindInstanceMethod(Instance, methodName, 8, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8)]);
            open = ScriptObjectFuncHelper.CreateAction<T1, T2, T3, T4, T5, T6, T7, T8>(InstanceType, uniqueKey, key, overloads, method);
            var created = open is not null ? new ScriptObjectActionMethod<T1, T2, T3, T4, T5, T6, T7, T8>(this, open) : new ScriptObjectActionMethod<T1, T2, T3, T4, T5, T6, T7, T8>(this, method);
            _actions[key] = created;
            if (overloads == 1)
            {
                _uniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        var proxy = new ScriptObjectActionMethod<T1, T2, T3, T4, T5, T6, T7, T8>(this, open);
        _actions[key] = proxy;
        return proxy;
    }

    public ScriptObjectActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9> CreateAction<T1, T2, T3, T4, T5, T6, T7, T8, T9>(string methodName)
    {
        var uniqueKey = new MemberKey(methodName, MethodKind.Action);
        if (_uniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptObjectActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9> uniqueProxy)
        {
            return uniqueProxy;
        }

        // 类型级唯一层命中说明方法名在该类型中唯一，直接构造对象级代理，不拼接形状键。
        var open = ScriptObjectFuncHelper.GetAction<T1, T2, T3, T4, T5, T6, T7, T8, T9>(InstanceType, uniqueKey);
        if (open is not null)
        {
            var shared = new ScriptObjectActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9>(this, open);
            _uniqueProxies[uniqueKey] = shared;
            return shared;
        }

        var key = CacheKey(methodName, "action", typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8), typeof(T9));
        if (_actions.TryGetValue(key, out var cachedHit) && cachedHit is ScriptObjectActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9> cachedProxy)
        {
            return cachedProxy;
        }

        open = ScriptObjectFuncHelper.GetAction<T1, T2, T3, T4, T5, T6, T7, T8, T9>(InstanceType, key);
        if (open is null)
        {
            var (overloads, method) = Script.FindInstanceMethod(Instance, methodName, 9, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8), typeof(T9)]);
            open = ScriptObjectFuncHelper.CreateAction<T1, T2, T3, T4, T5, T6, T7, T8, T9>(InstanceType, uniqueKey, key, overloads, method);
            var created = open is not null ? new ScriptObjectActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9>(this, open) : new ScriptObjectActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9>(this, method);
            _actions[key] = created;
            if (overloads == 1)
            {
                _uniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        var proxy = new ScriptObjectActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9>(this, open);
        _actions[key] = proxy;
        return proxy;
    }

    public ScriptObjectActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10> CreateAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(string methodName)
    {
        var uniqueKey = new MemberKey(methodName, MethodKind.Action);
        if (_uniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptObjectActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10> uniqueProxy)
        {
            return uniqueProxy;
        }

        // 类型级唯一层命中说明方法名在该类型中唯一，直接构造对象级代理，不拼接形状键。
        var open = ScriptObjectFuncHelper.GetAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(InstanceType, uniqueKey);
        if (open is not null)
        {
            var shared = new ScriptObjectActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(this, open);
            _uniqueProxies[uniqueKey] = shared;
            return shared;
        }

        var key = CacheKey(methodName, "action", typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8), typeof(T9), typeof(T10));
        if (_actions.TryGetValue(key, out var cachedHit) && cachedHit is ScriptObjectActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10> cachedProxy)
        {
            return cachedProxy;
        }

        open = ScriptObjectFuncHelper.GetAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(InstanceType, key);
        if (open is null)
        {
            var (overloads, method) = Script.FindInstanceMethod(Instance, methodName, 10, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8), typeof(T9), typeof(T10)]);
            open = ScriptObjectFuncHelper.CreateAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(InstanceType, uniqueKey, key, overloads, method);
            var created = open is not null ? new ScriptObjectActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(this, open) : new ScriptObjectActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(this, method);
            _actions[key] = created;
            if (overloads == 1)
            {
                _uniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        var proxy = new ScriptObjectActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(this, open);
        _actions[key] = proxy;
        return proxy;
    }

    public ScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, TResult> CreateFunc<T1, T2, T3, T4, T5, T6, TResult>(string methodName)
    {
        var uniqueKey = new MemberKey(methodName, MethodKind.Func);
        if (_uniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, TResult> uniqueProxy)
        {
            return uniqueProxy;
        }

        // 类型级唯一层命中说明方法名在该类型中唯一，直接构造对象级代理，不拼接形状键。
        var open = ScriptObjectFuncHelper.GetFunc<T1, T2, T3, T4, T5, T6, TResult>(InstanceType, uniqueKey);
        if (open is not null)
        {
            var shared = new ScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, TResult>(this, open);
            _uniqueProxies[uniqueKey] = shared;
            return shared;
        }

        var key = CacheKey(methodName, "func", typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(TResult));
        if (_actions.TryGetValue(key, out var cachedHit) && cachedHit is ScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, TResult> cachedProxy)
        {
            return cachedProxy;
        }

        open = ScriptObjectFuncHelper.GetFunc<T1, T2, T3, T4, T5, T6, TResult>(InstanceType, key);
        if (open is null)
        {
            var (overloads, method) = Script.FindInstanceMethod(Instance, methodName, 6, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(TResult)]);
            open = ScriptObjectFuncHelper.CreateFunc<T1, T2, T3, T4, T5, T6, TResult>(InstanceType, uniqueKey, key, overloads, method);
            var created = open is not null ? new ScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, TResult>(this, open) : new ScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, TResult>(this, method);
            _actions[key] = created;
            if (overloads == 1)
            {
                _uniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        var proxy = new ScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, TResult>(this, open);
        _actions[key] = proxy;
        return proxy;
    }

    public ScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, TResult> CreateFunc<T1, T2, T3, T4, T5, T6, T7, TResult>(string methodName)
    {
        var uniqueKey = new MemberKey(methodName, MethodKind.Func);
        if (_uniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, TResult> uniqueProxy)
        {
            return uniqueProxy;
        }

        // 类型级唯一层命中说明方法名在该类型中唯一，直接构造对象级代理，不拼接形状键。
        var open = ScriptObjectFuncHelper.GetFunc<T1, T2, T3, T4, T5, T6, T7, TResult>(InstanceType, uniqueKey);
        if (open is not null)
        {
            var shared = new ScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, TResult>(this, open);
            _uniqueProxies[uniqueKey] = shared;
            return shared;
        }

        var key = CacheKey(methodName, "func", typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(TResult));
        if (_actions.TryGetValue(key, out var cachedHit) && cachedHit is ScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, TResult> cachedProxy)
        {
            return cachedProxy;
        }

        open = ScriptObjectFuncHelper.GetFunc<T1, T2, T3, T4, T5, T6, T7, TResult>(InstanceType, key);
        if (open is null)
        {
            var (overloads, method) = Script.FindInstanceMethod(Instance, methodName, 7, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(TResult)]);
            open = ScriptObjectFuncHelper.CreateFunc<T1, T2, T3, T4, T5, T6, T7, TResult>(InstanceType, uniqueKey, key, overloads, method);
            var created = open is not null ? new ScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, TResult>(this, open) : new ScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, TResult>(this, method);
            _actions[key] = created;
            if (overloads == 1)
            {
                _uniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        var proxy = new ScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, TResult>(this, open);
        _actions[key] = proxy;
        return proxy;
    }

    public ScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, TResult> CreateFunc<T1, T2, T3, T4, T5, T6, T7, T8, TResult>(string methodName)
    {
        var uniqueKey = new MemberKey(methodName, MethodKind.Func);
        if (_uniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, TResult> uniqueProxy)
        {
            return uniqueProxy;
        }

        // 类型级唯一层命中说明方法名在该类型中唯一，直接构造对象级代理，不拼接形状键。
        var open = ScriptObjectFuncHelper.GetFunc<T1, T2, T3, T4, T5, T6, T7, T8, TResult>(InstanceType, uniqueKey);
        if (open is not null)
        {
            var shared = new ScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, TResult>(this, open);
            _uniqueProxies[uniqueKey] = shared;
            return shared;
        }

        var key = CacheKey(methodName, "func", typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8), typeof(TResult));
        if (_actions.TryGetValue(key, out var cachedHit) && cachedHit is ScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, TResult> cachedProxy)
        {
            return cachedProxy;
        }

        open = ScriptObjectFuncHelper.GetFunc<T1, T2, T3, T4, T5, T6, T7, T8, TResult>(InstanceType, key);
        if (open is null)
        {
            var (overloads, method) = Script.FindInstanceMethod(Instance, methodName, 8, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8), typeof(TResult)]);
            open = ScriptObjectFuncHelper.CreateFunc<T1, T2, T3, T4, T5, T6, T7, T8, TResult>(InstanceType, uniqueKey, key, overloads, method);
            var created = open is not null ? new ScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, TResult>(this, open) : new ScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, TResult>(this, method);
            _actions[key] = created;
            if (overloads == 1)
            {
                _uniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        var proxy = new ScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, TResult>(this, open);
        _actions[key] = proxy;
        return proxy;
    }

    public ScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult> CreateFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>(string methodName)
    {
        var uniqueKey = new MemberKey(methodName, MethodKind.Func);
        if (_uniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult> uniqueProxy)
        {
            return uniqueProxy;
        }

        // 类型级唯一层命中说明方法名在该类型中唯一，直接构造对象级代理，不拼接形状键。
        var open = ScriptObjectFuncHelper.GetFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>(InstanceType, uniqueKey);
        if (open is not null)
        {
            var shared = new ScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>(this, open);
            _uniqueProxies[uniqueKey] = shared;
            return shared;
        }

        var key = CacheKey(methodName, "func", typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8), typeof(T9), typeof(TResult));
        if (_actions.TryGetValue(key, out var cachedHit) && cachedHit is ScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult> cachedProxy)
        {
            return cachedProxy;
        }

        open = ScriptObjectFuncHelper.GetFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>(InstanceType, key);
        if (open is null)
        {
            var (overloads, method) = Script.FindInstanceMethod(Instance, methodName, 9, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8), typeof(T9), typeof(TResult)]);
            open = ScriptObjectFuncHelper.CreateFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>(InstanceType, uniqueKey, key, overloads, method);
            var created = open is not null ? new ScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>(this, open) : new ScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>(this, method);
            _actions[key] = created;
            if (overloads == 1)
            {
                _uniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        var proxy = new ScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>(this, open);
        _actions[key] = proxy;
        return proxy;
    }

    public ScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult> CreateFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>(string methodName)
    {
        var uniqueKey = new MemberKey(methodName, MethodKind.Func);
        if (_uniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult> uniqueProxy)
        {
            return uniqueProxy;
        }

        // 类型级唯一层命中说明方法名在该类型中唯一，直接构造对象级代理，不拼接形状键。
        var open = ScriptObjectFuncHelper.GetFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>(InstanceType, uniqueKey);
        if (open is not null)
        {
            var shared = new ScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>(this, open);
            _uniqueProxies[uniqueKey] = shared;
            return shared;
        }

        var key = CacheKey(methodName, "func", typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8), typeof(T9), typeof(T10), typeof(TResult));
        if (_actions.TryGetValue(key, out var cachedHit) && cachedHit is ScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult> cachedProxy)
        {
            return cachedProxy;
        }

        open = ScriptObjectFuncHelper.GetFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>(InstanceType, key);
        if (open is null)
        {
            var (overloads, method) = Script.FindInstanceMethod(Instance, methodName, 10, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8), typeof(T9), typeof(T10), typeof(TResult)]);
            open = ScriptObjectFuncHelper.CreateFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>(InstanceType, uniqueKey, key, overloads, method);
            var created = open is not null ? new ScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>(this, open) : new ScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>(this, method);
            _actions[key] = created;
            if (overloads == 1)
            {
                _uniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        var proxy = new ScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>(this, open);
        _actions[key] = proxy;
        return proxy;
    }

    public ScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6> CreateAsyncAction<T1, T2, T3, T4, T5, T6>(string methodName)
    {
        var uniqueKey = new MemberKey(methodName, MethodKind.AsyncAction);
        if (_uniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6> uniqueProxy)
        {
            return uniqueProxy;
        }

        // 类型级唯一层命中说明方法名在该类型中唯一，直接构造对象级代理，不拼接形状键。
        var open = ScriptObjectFuncHelper.GetAsyncAction<T1, T2, T3, T4, T5, T6>(InstanceType, uniqueKey);
        if (open is not null)
        {
            var shared = new ScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6>(this, open);
            _uniqueProxies[uniqueKey] = shared;
            return shared;
        }

        var key = CacheKey(methodName, "async-action", typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6));
        if (_actions.TryGetValue(key, out var cachedHit) && cachedHit is ScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6> cachedProxy)
        {
            return cachedProxy;
        }

        open = ScriptObjectFuncHelper.GetAsyncAction<T1, T2, T3, T4, T5, T6>(InstanceType, key);
        if (open is null)
        {
            var (overloads, method) = Script.FindInstanceMethod(Instance, methodName, 6, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6)]);
            open = ScriptObjectFuncHelper.CreateAsyncAction<T1, T2, T3, T4, T5, T6>(InstanceType, uniqueKey, key, overloads, method);
            var created = open is not null ? new ScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6>(this, open) : new ScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6>(this, method);
            _actions[key] = created;
            if (overloads == 1)
            {
                _uniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        var proxy = new ScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6>(this, open);
        _actions[key] = proxy;
        return proxy;
    }

    public ScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7> CreateAsyncAction<T1, T2, T3, T4, T5, T6, T7>(string methodName)
    {
        var uniqueKey = new MemberKey(methodName, MethodKind.AsyncAction);
        if (_uniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7> uniqueProxy)
        {
            return uniqueProxy;
        }

        // 类型级唯一层命中说明方法名在该类型中唯一，直接构造对象级代理，不拼接形状键。
        var open = ScriptObjectFuncHelper.GetAsyncAction<T1, T2, T3, T4, T5, T6, T7>(InstanceType, uniqueKey);
        if (open is not null)
        {
            var shared = new ScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7>(this, open);
            _uniqueProxies[uniqueKey] = shared;
            return shared;
        }

        var key = CacheKey(methodName, "async-action", typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7));
        if (_actions.TryGetValue(key, out var cachedHit) && cachedHit is ScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7> cachedProxy)
        {
            return cachedProxy;
        }

        open = ScriptObjectFuncHelper.GetAsyncAction<T1, T2, T3, T4, T5, T6, T7>(InstanceType, key);
        if (open is null)
        {
            var (overloads, method) = Script.FindInstanceMethod(Instance, methodName, 7, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7)]);
            open = ScriptObjectFuncHelper.CreateAsyncAction<T1, T2, T3, T4, T5, T6, T7>(InstanceType, uniqueKey, key, overloads, method);
            var created = open is not null ? new ScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7>(this, open) : new ScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7>(this, method);
            _actions[key] = created;
            if (overloads == 1)
            {
                _uniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        var proxy = new ScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7>(this, open);
        _actions[key] = proxy;
        return proxy;
    }

    public ScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7, T8> CreateAsyncAction<T1, T2, T3, T4, T5, T6, T7, T8>(string methodName)
    {
        var uniqueKey = new MemberKey(methodName, MethodKind.AsyncAction);
        if (_uniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7, T8> uniqueProxy)
        {
            return uniqueProxy;
        }

        // 类型级唯一层命中说明方法名在该类型中唯一，直接构造对象级代理，不拼接形状键。
        var open = ScriptObjectFuncHelper.GetAsyncAction<T1, T2, T3, T4, T5, T6, T7, T8>(InstanceType, uniqueKey);
        if (open is not null)
        {
            var shared = new ScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7, T8>(this, open);
            _uniqueProxies[uniqueKey] = shared;
            return shared;
        }

        var key = CacheKey(methodName, "async-action", typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8));
        if (_actions.TryGetValue(key, out var cachedHit) && cachedHit is ScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7, T8> cachedProxy)
        {
            return cachedProxy;
        }

        open = ScriptObjectFuncHelper.GetAsyncAction<T1, T2, T3, T4, T5, T6, T7, T8>(InstanceType, key);
        if (open is null)
        {
            var (overloads, method) = Script.FindInstanceMethod(Instance, methodName, 8, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8)]);
            open = ScriptObjectFuncHelper.CreateAsyncAction<T1, T2, T3, T4, T5, T6, T7, T8>(InstanceType, uniqueKey, key, overloads, method);
            var created = open is not null ? new ScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7, T8>(this, open) : new ScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7, T8>(this, method);
            _actions[key] = created;
            if (overloads == 1)
            {
                _uniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        var proxy = new ScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7, T8>(this, open);
        _actions[key] = proxy;
        return proxy;
    }

    public ScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9> CreateAsyncAction<T1, T2, T3, T4, T5, T6, T7, T8, T9>(string methodName)
    {
        var uniqueKey = new MemberKey(methodName, MethodKind.AsyncAction);
        if (_uniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9> uniqueProxy)
        {
            return uniqueProxy;
        }

        // 类型级唯一层命中说明方法名在该类型中唯一，直接构造对象级代理，不拼接形状键。
        var open = ScriptObjectFuncHelper.GetAsyncAction<T1, T2, T3, T4, T5, T6, T7, T8, T9>(InstanceType, uniqueKey);
        if (open is not null)
        {
            var shared = new ScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9>(this, open);
            _uniqueProxies[uniqueKey] = shared;
            return shared;
        }

        var key = CacheKey(methodName, "async-action", typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8), typeof(T9));
        if (_actions.TryGetValue(key, out var cachedHit) && cachedHit is ScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9> cachedProxy)
        {
            return cachedProxy;
        }

        open = ScriptObjectFuncHelper.GetAsyncAction<T1, T2, T3, T4, T5, T6, T7, T8, T9>(InstanceType, key);
        if (open is null)
        {
            var (overloads, method) = Script.FindInstanceMethod(Instance, methodName, 9, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8), typeof(T9)]);
            open = ScriptObjectFuncHelper.CreateAsyncAction<T1, T2, T3, T4, T5, T6, T7, T8, T9>(InstanceType, uniqueKey, key, overloads, method);
            var created = open is not null ? new ScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9>(this, open) : new ScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9>(this, method);
            _actions[key] = created;
            if (overloads == 1)
            {
                _uniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        var proxy = new ScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9>(this, open);
        _actions[key] = proxy;
        return proxy;
    }

    public ScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10> CreateAsyncAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(string methodName)
    {
        var uniqueKey = new MemberKey(methodName, MethodKind.AsyncAction);
        if (_uniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10> uniqueProxy)
        {
            return uniqueProxy;
        }

        // 类型级唯一层命中说明方法名在该类型中唯一，直接构造对象级代理，不拼接形状键。
        var open = ScriptObjectFuncHelper.GetAsyncAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(InstanceType, uniqueKey);
        if (open is not null)
        {
            var shared = new ScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(this, open);
            _uniqueProxies[uniqueKey] = shared;
            return shared;
        }

        var key = CacheKey(methodName, "async-action", typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8), typeof(T9), typeof(T10));
        if (_actions.TryGetValue(key, out var cachedHit) && cachedHit is ScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10> cachedProxy)
        {
            return cachedProxy;
        }

        open = ScriptObjectFuncHelper.GetAsyncAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(InstanceType, key);
        if (open is null)
        {
            var (overloads, method) = Script.FindInstanceMethod(Instance, methodName, 10, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8), typeof(T9), typeof(T10)]);
            open = ScriptObjectFuncHelper.CreateAsyncAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(InstanceType, uniqueKey, key, overloads, method);
            var created = open is not null ? new ScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(this, open) : new ScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(this, method);
            _actions[key] = created;
            if (overloads == 1)
            {
                _uniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        var proxy = new ScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(this, open);
        _actions[key] = proxy;
        return proxy;
    }

    public ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, TResult> CreateAsyncFunc<T1, T2, T3, T4, T5, T6, TResult>(string methodName)
    {
        var uniqueKey = new MemberKey(methodName, MethodKind.AsyncFunc);
        if (_uniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, TResult> uniqueProxy)
        {
            return uniqueProxy;
        }

        // 类型级唯一层命中说明方法名在该类型中唯一，直接构造对象级代理，不拼接形状键。
        var open = ScriptObjectFuncHelper.GetAsyncFunc<T1, T2, T3, T4, T5, T6, TResult>(InstanceType, uniqueKey);
        if (open is not null)
        {
            var shared = new ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, TResult>(this, open);
            _uniqueProxies[uniqueKey] = shared;
            return shared;
        }

        var key = CacheKey(methodName, "async-func", typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(TResult));
        if (_actions.TryGetValue(key, out var cachedHit) && cachedHit is ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, TResult> cachedProxy)
        {
            return cachedProxy;
        }

        open = ScriptObjectFuncHelper.GetAsyncFunc<T1, T2, T3, T4, T5, T6, TResult>(InstanceType, key);
        if (open is null)
        {
            var (overloads, method) = Script.FindInstanceMethod(Instance, methodName, 6, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(TResult)]);
            open = ScriptObjectFuncHelper.CreateAsyncFunc<T1, T2, T3, T4, T5, T6, TResult>(InstanceType, uniqueKey, key, overloads, method);
            var created = open is not null ? new ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, TResult>(this, open) : new ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, TResult>(this, method);
            _actions[key] = created;
            if (overloads == 1)
            {
                _uniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        var proxy = new ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, TResult>(this, open);
        _actions[key] = proxy;
        return proxy;
    }

    public ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, TResult> CreateAsyncFunc<T1, T2, T3, T4, T5, T6, T7, TResult>(string methodName)
    {
        var uniqueKey = new MemberKey(methodName, MethodKind.AsyncFunc);
        if (_uniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, TResult> uniqueProxy)
        {
            return uniqueProxy;
        }

        // 类型级唯一层命中说明方法名在该类型中唯一，直接构造对象级代理，不拼接形状键。
        var open = ScriptObjectFuncHelper.GetAsyncFunc<T1, T2, T3, T4, T5, T6, T7, TResult>(InstanceType, uniqueKey);
        if (open is not null)
        {
            var shared = new ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, TResult>(this, open);
            _uniqueProxies[uniqueKey] = shared;
            return shared;
        }

        var key = CacheKey(methodName, "async-func", typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(TResult));
        if (_actions.TryGetValue(key, out var cachedHit) && cachedHit is ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, TResult> cachedProxy)
        {
            return cachedProxy;
        }

        open = ScriptObjectFuncHelper.GetAsyncFunc<T1, T2, T3, T4, T5, T6, T7, TResult>(InstanceType, key);
        if (open is null)
        {
            var (overloads, method) = Script.FindInstanceMethod(Instance, methodName, 7, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(TResult)]);
            open = ScriptObjectFuncHelper.CreateAsyncFunc<T1, T2, T3, T4, T5, T6, T7, TResult>(InstanceType, uniqueKey, key, overloads, method);
            var created = open is not null ? new ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, TResult>(this, open) : new ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, TResult>(this, method);
            _actions[key] = created;
            if (overloads == 1)
            {
                _uniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        var proxy = new ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, TResult>(this, open);
        _actions[key] = proxy;
        return proxy;
    }

    public ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, TResult> CreateAsyncFunc<T1, T2, T3, T4, T5, T6, T7, T8, TResult>(string methodName)
    {
        var uniqueKey = new MemberKey(methodName, MethodKind.AsyncFunc);
        if (_uniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, TResult> uniqueProxy)
        {
            return uniqueProxy;
        }

        // 类型级唯一层命中说明方法名在该类型中唯一，直接构造对象级代理，不拼接形状键。
        var open = ScriptObjectFuncHelper.GetAsyncFunc<T1, T2, T3, T4, T5, T6, T7, T8, TResult>(InstanceType, uniqueKey);
        if (open is not null)
        {
            var shared = new ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, TResult>(this, open);
            _uniqueProxies[uniqueKey] = shared;
            return shared;
        }

        var key = CacheKey(methodName, "async-func", typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8), typeof(TResult));
        if (_actions.TryGetValue(key, out var cachedHit) && cachedHit is ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, TResult> cachedProxy)
        {
            return cachedProxy;
        }

        open = ScriptObjectFuncHelper.GetAsyncFunc<T1, T2, T3, T4, T5, T6, T7, T8, TResult>(InstanceType, key);
        if (open is null)
        {
            var (overloads, method) = Script.FindInstanceMethod(Instance, methodName, 8, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8), typeof(TResult)]);
            open = ScriptObjectFuncHelper.CreateAsyncFunc<T1, T2, T3, T4, T5, T6, T7, T8, TResult>(InstanceType, uniqueKey, key, overloads, method);
            var created = open is not null ? new ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, TResult>(this, open) : new ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, TResult>(this, method);
            _actions[key] = created;
            if (overloads == 1)
            {
                _uniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        var proxy = new ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, TResult>(this, open);
        _actions[key] = proxy;
        return proxy;
    }

    public ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult> CreateAsyncFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>(string methodName)
    {
        var uniqueKey = new MemberKey(methodName, MethodKind.AsyncFunc);
        if (_uniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult> uniqueProxy)
        {
            return uniqueProxy;
        }

        // 类型级唯一层命中说明方法名在该类型中唯一，直接构造对象级代理，不拼接形状键。
        var open = ScriptObjectFuncHelper.GetAsyncFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>(InstanceType, uniqueKey);
        if (open is not null)
        {
            var shared = new ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>(this, open);
            _uniqueProxies[uniqueKey] = shared;
            return shared;
        }

        var key = CacheKey(methodName, "async-func", typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8), typeof(T9), typeof(TResult));
        if (_actions.TryGetValue(key, out var cachedHit) && cachedHit is ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult> cachedProxy)
        {
            return cachedProxy;
        }

        open = ScriptObjectFuncHelper.GetAsyncFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>(InstanceType, key);
        if (open is null)
        {
            var (overloads, method) = Script.FindInstanceMethod(Instance, methodName, 9, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8), typeof(T9), typeof(TResult)]);
            open = ScriptObjectFuncHelper.CreateAsyncFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>(InstanceType, uniqueKey, key, overloads, method);
            var created = open is not null ? new ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>(this, open) : new ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>(this, method);
            _actions[key] = created;
            if (overloads == 1)
            {
                _uniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        var proxy = new ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>(this, open);
        _actions[key] = proxy;
        return proxy;
    }

    public ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult> CreateAsyncFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>(string methodName)
    {
        var uniqueKey = new MemberKey(methodName, MethodKind.AsyncFunc);
        if (_uniqueProxies.TryGetValue(uniqueKey, out var uniqueHit) && uniqueHit is ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult> uniqueProxy)
        {
            return uniqueProxy;
        }

        // 类型级唯一层命中说明方法名在该类型中唯一，直接构造对象级代理，不拼接形状键。
        var open = ScriptObjectFuncHelper.GetAsyncFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>(InstanceType, uniqueKey);
        if (open is not null)
        {
            var shared = new ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>(this, open);
            _uniqueProxies[uniqueKey] = shared;
            return shared;
        }

        var key = CacheKey(methodName, "async-func", typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8), typeof(T9), typeof(T10), typeof(TResult));
        if (_actions.TryGetValue(key, out var cachedHit) && cachedHit is ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult> cachedProxy)
        {
            return cachedProxy;
        }

        open = ScriptObjectFuncHelper.GetAsyncFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>(InstanceType, key);
        if (open is null)
        {
            var (overloads, method) = Script.FindInstanceMethod(Instance, methodName, 10, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8), typeof(T9), typeof(T10), typeof(TResult)]);
            open = ScriptObjectFuncHelper.CreateAsyncFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>(InstanceType, uniqueKey, key, overloads, method);
            var created = open is not null ? new ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>(this, open) : new ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>(this, method);
            _actions[key] = created;
            if (overloads == 1)
            {
                _uniqueProxies[uniqueKey] = created;
            }

            return created;
        }

        var proxy = new ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>(this, open);
        _actions[key] = proxy;
        return proxy;
    }

    // ---- 便捷调用入口 ----

    public void InvokeAction(string methodName) => CreateActionMethod(methodName).Invoke();

    public void InvokeAction<T1>(string methodName, T1 arg1) => CreateActionMethod<T1>(methodName).Invoke(arg1);

    public void InvokeAction<T1, T2>(string methodName, T1 arg1, T2 arg2) => CreateActionMethod<T1, T2>(methodName).Invoke(arg1, arg2);

    public void InvokeAction<T1, T2, T3>(string methodName, T1 arg1, T2 arg2, T3 arg3) => CreateActionMethod<T1, T2, T3>(methodName).Invoke(arg1, arg2, arg3);

    public void InvokeAction<T1, T2, T3, T4>(string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4) => CreateActionMethod<T1, T2, T3, T4>(methodName).Invoke(arg1, arg2, arg3, arg4);

    public void InvokeAction<T1, T2, T3, T4, T5>(string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5) => CreateActionMethod<T1, T2, T3, T4, T5>(methodName).Invoke(arg1, arg2, arg3, arg4, arg5);
    public void InvokeAction<T1, T2, T3, T4, T5, T6>(string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6) => CreateAction<T1, T2, T3, T4, T5, T6>(methodName).Invoke(arg1, arg2, arg3, arg4, arg5, arg6);

    public void InvokeAction<T1, T2, T3, T4, T5, T6, T7>(string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7) => CreateAction<T1, T2, T3, T4, T5, T6, T7>(methodName).Invoke(arg1, arg2, arg3, arg4, arg5, arg6, arg7);

    public void InvokeAction<T1, T2, T3, T4, T5, T6, T7, T8>(string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8) => CreateAction<T1, T2, T3, T4, T5, T6, T7, T8>(methodName).Invoke(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8);

    public void InvokeAction<T1, T2, T3, T4, T5, T6, T7, T8, T9>(string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9) => CreateAction<T1, T2, T3, T4, T5, T6, T7, T8, T9>(methodName).Invoke(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9);

    public void InvokeAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10) => CreateAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(methodName).Invoke(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10);


    public TResult InvokeFunc<TResult>(string methodName) => CreateFuncMethod<TResult>(methodName).Invoke();

    public TResult InvokeFunc<T1, TResult>(string methodName, T1 arg1) => CreateFuncMethod<T1, TResult>(methodName).Invoke(arg1);

    public TResult InvokeFunc<T1, T2, TResult>(string methodName, T1 arg1, T2 arg2) => CreateFuncMethod<T1, T2, TResult>(methodName).Invoke(arg1, arg2);

    public TResult InvokeFunc<T1, T2, T3, TResult>(string methodName, T1 arg1, T2 arg2, T3 arg3) => CreateFuncMethod<T1, T2, T3, TResult>(methodName).Invoke(arg1, arg2, arg3);

    public TResult InvokeFunc<T1, T2, T3, T4, TResult>(string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4) => CreateFuncMethod<T1, T2, T3, T4, TResult>(methodName).Invoke(arg1, arg2, arg3, arg4);

    public TResult InvokeFunc<T1, T2, T3, T4, T5, TResult>(string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5) => CreateFuncMethod<T1, T2, T3, T4, T5, TResult>(methodName).Invoke(arg1, arg2, arg3, arg4, arg5);
    public TResult InvokeFunc<T1, T2, T3, T4, T5, T6, TResult>(string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6) => CreateFunc<T1, T2, T3, T4, T5, T6, TResult>(methodName).Invoke(arg1, arg2, arg3, arg4, arg5, arg6);

    public TResult InvokeFunc<T1, T2, T3, T4, T5, T6, T7, TResult>(string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7) => CreateFunc<T1, T2, T3, T4, T5, T6, T7, TResult>(methodName).Invoke(arg1, arg2, arg3, arg4, arg5, arg6, arg7);

    public TResult InvokeFunc<T1, T2, T3, T4, T5, T6, T7, T8, TResult>(string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8) => CreateFunc<T1, T2, T3, T4, T5, T6, T7, T8, TResult>(methodName).Invoke(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8);

    public TResult InvokeFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>(string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9) => CreateFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>(methodName).Invoke(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9);

    public TResult InvokeFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>(string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10) => CreateFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>(methodName).Invoke(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10);


    public Task InvokeAsyncAction(string methodName) => CreateAsyncActionMethod(methodName).InvokeAsync();

    public Task InvokeAsyncAction<T1>(string methodName, T1 arg1) => CreateAsyncActionMethod<T1>(methodName).InvokeAsync(arg1);

    public Task InvokeAsyncAction<T1, T2>(string methodName, T1 arg1, T2 arg2) => CreateAsyncActionMethod<T1, T2>(methodName).InvokeAsync(arg1, arg2);

    public Task InvokeAsyncAction<T1, T2, T3>(string methodName, T1 arg1, T2 arg2, T3 arg3) => CreateAsyncActionMethod<T1, T2, T3>(methodName).InvokeAsync(arg1, arg2, arg3);

    public Task InvokeAsyncAction<T1, T2, T3, T4>(string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4) => CreateAsyncActionMethod<T1, T2, T3, T4>(methodName).InvokeAsync(arg1, arg2, arg3, arg4);

    public Task InvokeAsyncAction<T1, T2, T3, T4, T5>(string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5) => CreateAsyncActionMethod<T1, T2, T3, T4, T5>(methodName).InvokeAsync(arg1, arg2, arg3, arg4, arg5);
    public Task InvokeAsyncAction<T1, T2, T3, T4, T5, T6>(string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6) => CreateAsyncAction<T1, T2, T3, T4, T5, T6>(methodName).InvokeAsync(arg1, arg2, arg3, arg4, arg5, arg6);

    public Task InvokeAsyncAction<T1, T2, T3, T4, T5, T6, T7>(string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7) => CreateAsyncAction<T1, T2, T3, T4, T5, T6, T7>(methodName).InvokeAsync(arg1, arg2, arg3, arg4, arg5, arg6, arg7);

    public Task InvokeAsyncAction<T1, T2, T3, T4, T5, T6, T7, T8>(string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8) => CreateAsyncAction<T1, T2, T3, T4, T5, T6, T7, T8>(methodName).InvokeAsync(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8);

    public Task InvokeAsyncAction<T1, T2, T3, T4, T5, T6, T7, T8, T9>(string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9) => CreateAsyncAction<T1, T2, T3, T4, T5, T6, T7, T8, T9>(methodName).InvokeAsync(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9);

    public Task InvokeAsyncAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10) => CreateAsyncAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(methodName).InvokeAsync(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10);


    public Task<TResult> InvokeAsyncFunc<TResult>(string methodName) => CreateAsyncFuncMethod<TResult>(methodName).InvokeAsync();

    public Task<TResult> InvokeAsyncFunc<T1, TResult>(string methodName, T1 arg1) => CreateAsyncFuncMethod<T1, TResult>(methodName).InvokeAsync(arg1);

    public Task<TResult> InvokeAsyncFunc<T1, T2, TResult>(string methodName, T1 arg1, T2 arg2) => CreateAsyncFuncMethod<T1, T2, TResult>(methodName).InvokeAsync(arg1, arg2);

    public Task<TResult> InvokeAsyncFunc<T1, T2, T3, TResult>(string methodName, T1 arg1, T2 arg2, T3 arg3) => CreateAsyncFuncMethod<T1, T2, T3, TResult>(methodName).InvokeAsync(arg1, arg2, arg3);

    public Task<TResult> InvokeAsyncFunc<T1, T2, T3, T4, TResult>(string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4) => CreateAsyncFuncMethod<T1, T2, T3, T4, TResult>(methodName).InvokeAsync(arg1, arg2, arg3, arg4);

    public Task<TResult> InvokeAsyncFunc<T1, T2, T3, T4, T5, TResult>(string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5) => CreateAsyncFuncMethod<T1, T2, T3, T4, T5, TResult>(methodName).InvokeAsync(arg1, arg2, arg3, arg4, arg5);
    public Task<TResult> InvokeAsyncFunc<T1, T2, T3, T4, T5, T6, TResult>(string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6) => CreateAsyncFunc<T1, T2, T3, T4, T5, T6, TResult>(methodName).InvokeAsync(arg1, arg2, arg3, arg4, arg5, arg6);

    public Task<TResult> InvokeAsyncFunc<T1, T2, T3, T4, T5, T6, T7, TResult>(string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7) => CreateAsyncFunc<T1, T2, T3, T4, T5, T6, T7, TResult>(methodName).InvokeAsync(arg1, arg2, arg3, arg4, arg5, arg6, arg7);

    public Task<TResult> InvokeAsyncFunc<T1, T2, T3, T4, T5, T6, T7, T8, TResult>(string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8) => CreateAsyncFunc<T1, T2, T3, T4, T5, T6, T7, T8, TResult>(methodName).InvokeAsync(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8);

    public Task<TResult> InvokeAsyncFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>(string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9) => CreateAsyncFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>(methodName).InvokeAsync(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9);

    public Task<TResult> InvokeAsyncFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>(string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10) => CreateAsyncFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>(methodName).InvokeAsync(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10);


    private static string CacheKey(string methodName, string kind, params Type[] types) =>
        $"{methodName}:{kind}:{string.Join(",", types.Select(type => type.FullName))}";
}
