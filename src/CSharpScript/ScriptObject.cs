using System.Collections.Concurrent;

namespace CSharpScript;

public sealed class ScriptObject
{
    public CompiledScript Script { get; }
    public object Instance { get; }
    public Type InstanceType { get; }
    private readonly ConcurrentDictionary<string, object> _actions = new();
    private readonly ConcurrentDictionary<string, object> _members = new();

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
        var key = CacheKey(memberName, "get", typeof(T));
        if (_members.TryGetValue(key, out var cached) && cached is Func<object?, T> getter)
        {
            return getter(Instance);
        }

        getter = MemberAccessor.GetGetter<T>(InstanceType, key)
            ?? MemberAccessor.CreateGetter<T>(InstanceType, key,
                CompiledScript.FindMember(InstanceType, memberName, writable: false), Instance);
        _members[key] = getter;
        return getter(Instance);
    }

    public void Set(string memberName, object? value) => Set<object?>(memberName, value);

    public void Set<T>(string memberName, T value)
    {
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
        setter(Instance, value);
    }

    public ScriptObjectActionMethod CreateActionMethod(string methodName)
    {
        var key = CacheKey(methodName, "action");
        if (_actions.TryGetValue(key, out var cached) && cached is ScriptObjectActionMethod action)
        {
            return action;
        }

        var open = ScriptObjectFuncHelper.GetAction(InstanceType, key);
        if (open is not null)
        {
            action = new ScriptObjectActionMethod(this, open);
        }
        else
        {
            var method = Script.FindInstanceMethod(Instance, methodName, 0);
            open = ScriptObjectFuncHelper.CreateAction(InstanceType, key, method);
            action = open is not null
                ? new ScriptObjectActionMethod(this, open)
                : new ScriptObjectActionMethod(this, method);
        }

        _actions[key] = action;
        return action;
    }

    public ScriptObjectActionMethod<T1> CreateActionMethod<T1>(string methodName)
    {
        var key = CacheKey(methodName, "action", typeof(T1));
        if (_actions.TryGetValue(key, out var cached) && cached is ScriptObjectActionMethod<T1> action)
        {
            return action;
        }

        var open = ScriptObjectFuncHelper.GetAction<T1>(InstanceType, key);
        if (open is not null)
        {
            action = new ScriptObjectActionMethod<T1>(this, open);
        }
        else
        {
            var method = Script.FindInstanceMethod(Instance, methodName, 1, [typeof(T1)]);
            open = ScriptObjectFuncHelper.CreateAction<T1>(InstanceType, key, method);
            action = open is not null
                ? new ScriptObjectActionMethod<T1>(this, open)
                : new ScriptObjectActionMethod<T1>(this, method);
        }

        _actions[key] = action;
        return action;
    }

    public ScriptObjectActionMethod<T1, T2> CreateActionMethod<T1, T2>(string methodName)
    {
        var key = CacheKey(methodName, "action", typeof(T1), typeof(T2));
        if (_actions.TryGetValue(key, out var cached) && cached is ScriptObjectActionMethod<T1, T2> action)
        {
            return action;
        }

        var open = ScriptObjectFuncHelper.GetAction<T1, T2>(InstanceType, key);
        if (open is not null)
        {
            action = new ScriptObjectActionMethod<T1, T2>(this, open);
        }
        else
        {
            var method = Script.FindInstanceMethod(Instance, methodName, 2, [typeof(T1), typeof(T2)]);
            open = ScriptObjectFuncHelper.CreateAction<T1, T2>(InstanceType, key, method);
            action = open is not null
                ? new ScriptObjectActionMethod<T1, T2>(this, open)
                : new ScriptObjectActionMethod<T1, T2>(this, method);
        }

        _actions[key] = action;
        return action;
    }

    public ScriptObjectActionMethod<T1, T2, T3> CreateActionMethod<T1, T2, T3>(string methodName)
    {
        var key = CacheKey(methodName, "action", typeof(T1), typeof(T2), typeof(T3));
        if (_actions.TryGetValue(key, out var cached) && cached is ScriptObjectActionMethod<T1, T2, T3> action)
        {
            return action;
        }

        var open = ScriptObjectFuncHelper.GetAction<T1, T2, T3>(InstanceType, key);
        if (open is not null)
        {
            action = new ScriptObjectActionMethod<T1, T2, T3>(this, open);
        }
        else
        {
            var method = Script.FindInstanceMethod(Instance, methodName, 3, [typeof(T1), typeof(T2), typeof(T3)]);
            open = ScriptObjectFuncHelper.CreateAction<T1, T2, T3>(InstanceType, key, method);
            action = open is not null
                ? new ScriptObjectActionMethod<T1, T2, T3>(this, open)
                : new ScriptObjectActionMethod<T1, T2, T3>(this, method);
        }

        _actions[key] = action;
        return action;
    }

    public ScriptObjectActionMethod<T1, T2, T3, T4> CreateActionMethod<T1, T2, T3, T4>(string methodName)
    {
        var key = CacheKey(methodName, "action", typeof(T1), typeof(T2), typeof(T3), typeof(T4));
        if (_actions.TryGetValue(key, out var cached) && cached is ScriptObjectActionMethod<T1, T2, T3, T4> action)
        {
            return action;
        }

        var open = ScriptObjectFuncHelper.GetAction<T1, T2, T3, T4>(InstanceType, key);
        if (open is not null)
        {
            action = new ScriptObjectActionMethod<T1, T2, T3, T4>(this, open);
        }
        else
        {
            var method = Script.FindInstanceMethod(Instance, methodName, 4, [typeof(T1), typeof(T2), typeof(T3), typeof(T4)]);
            open = ScriptObjectFuncHelper.CreateAction<T1, T2, T3, T4>(InstanceType, key, method);
            action = open is not null
                ? new ScriptObjectActionMethod<T1, T2, T3, T4>(this, open)
                : new ScriptObjectActionMethod<T1, T2, T3, T4>(this, method);
        }

        _actions[key] = action;
        return action;
    }

    public ScriptObjectActionMethod<T1, T2, T3, T4, T5> CreateActionMethod<T1, T2, T3, T4, T5>(string methodName)
    {
        var key = CacheKey(methodName, "action", typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5));
        if (_actions.TryGetValue(key, out var cached) && cached is ScriptObjectActionMethod<T1, T2, T3, T4, T5> action)
        {
            return action;
        }

        var open = ScriptObjectFuncHelper.GetAction<T1, T2, T3, T4, T5>(InstanceType, key);
        if (open is not null)
        {
            action = new ScriptObjectActionMethod<T1, T2, T3, T4, T5>(this, open);
        }
        else
        {
            var method = Script.FindInstanceMethod(Instance, methodName, 5, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5)]);
            open = ScriptObjectFuncHelper.CreateAction<T1, T2, T3, T4, T5>(InstanceType, key, method);
            action = open is not null
                ? new ScriptObjectActionMethod<T1, T2, T3, T4, T5>(this, open)
                : new ScriptObjectActionMethod<T1, T2, T3, T4, T5>(this, method);
        }

        _actions[key] = action;
        return action;
    }

    public ScriptObjectFuncMethod<TResult> CreateFuncMethod<TResult>(string methodName)
    {
        var key = CacheKey(methodName, "func", typeof(TResult));
        if (_actions.TryGetValue(key, out var cached) && cached is ScriptObjectFuncMethod<TResult> func)
        {
            return func;
        }

        var open = ScriptObjectFuncHelper.GetFunc<TResult>(InstanceType, key);
        if (open is not null)
        {
            func = new ScriptObjectFuncMethod<TResult>(this, open);
        }
        else
        {
            var method = Script.FindInstanceMethod(Instance, methodName, 0);
            open = ScriptObjectFuncHelper.CreateFunc<TResult>(InstanceType, key, method);
            func = open is not null
                ? new ScriptObjectFuncMethod<TResult>(this, open)
                : new ScriptObjectFuncMethod<TResult>(this, method);
        }

        _actions[key] = func;
        return func;
    }

    public ScriptObjectFuncMethod<T1, TResult> CreateFuncMethod<T1, TResult>(string methodName)
    {
        var key = CacheKey(methodName, "func", typeof(T1), typeof(TResult));
        if (_actions.TryGetValue(key, out var cached) && cached is ScriptObjectFuncMethod<T1, TResult> func)
        {
            return func;
        }

        var open = ScriptObjectFuncHelper.GetFunc<T1, TResult>(InstanceType, key);
        if (open is not null)
        {
            func = new ScriptObjectFuncMethod<T1, TResult>(this, open);
        }
        else
        {
            var method = Script.FindInstanceMethod(Instance, methodName, 1, [typeof(T1)]);
            open = ScriptObjectFuncHelper.CreateFunc<T1, TResult>(InstanceType, key, method);
            func = open is not null
                ? new ScriptObjectFuncMethod<T1, TResult>(this, open)
                : new ScriptObjectFuncMethod<T1, TResult>(this, method);
        }

        _actions[key] = func;
        return func;
    }

    public ScriptObjectFuncMethod<T1, T2, TResult> CreateFuncMethod<T1, T2, TResult>(string methodName)
    {
        var key = CacheKey(methodName, "func", typeof(T1), typeof(T2), typeof(TResult));
        if (_actions.TryGetValue(key, out var cached) && cached is ScriptObjectFuncMethod<T1, T2, TResult> func)
        {
            return func;
        }

        var open = ScriptObjectFuncHelper.GetFunc<T1, T2, TResult>(InstanceType, key);
        if (open is not null)
        {
            func = new ScriptObjectFuncMethod<T1, T2, TResult>(this, open);
        }
        else
        {
            var method = Script.FindInstanceMethod(Instance, methodName, 2, [typeof(T1), typeof(T2)]);
            open = ScriptObjectFuncHelper.CreateFunc<T1, T2, TResult>(InstanceType, key, method);
            func = open is not null
                ? new ScriptObjectFuncMethod<T1, T2, TResult>(this, open)
                : new ScriptObjectFuncMethod<T1, T2, TResult>(this, method);
        }

        _actions[key] = func;
        return func;
    }

    public ScriptObjectFuncMethod<T1, T2, T3, TResult> CreateFuncMethod<T1, T2, T3, TResult>(string methodName)
    {
        var key = CacheKey(methodName, "func", typeof(T1), typeof(T2), typeof(T3), typeof(TResult));
        if (_actions.TryGetValue(key, out var cached) && cached is ScriptObjectFuncMethod<T1, T2, T3, TResult> func)
        {
            return func;
        }

        var open = ScriptObjectFuncHelper.GetFunc<T1, T2, T3, TResult>(InstanceType, key);
        if (open is not null)
        {
            func = new ScriptObjectFuncMethod<T1, T2, T3, TResult>(this, open);
        }
        else
        {
            var method = Script.FindInstanceMethod(Instance, methodName, 3, [typeof(T1), typeof(T2), typeof(T3)]);
            open = ScriptObjectFuncHelper.CreateFunc<T1, T2, T3, TResult>(InstanceType, key, method);
            func = open is not null
                ? new ScriptObjectFuncMethod<T1, T2, T3, TResult>(this, open)
                : new ScriptObjectFuncMethod<T1, T2, T3, TResult>(this, method);
        }

        _actions[key] = func;
        return func;
    }

    public ScriptObjectFuncMethod<T1, T2, T3, T4, TResult> CreateFuncMethod<T1, T2, T3, T4, TResult>(string methodName)
    {
        var key = CacheKey(methodName, "func", typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(TResult));
        if (_actions.TryGetValue(key, out var cached) && cached is ScriptObjectFuncMethod<T1, T2, T3, T4, TResult> func)
        {
            return func;
        }

        var open = ScriptObjectFuncHelper.GetFunc<T1, T2, T3, T4, TResult>(InstanceType, key);
        if (open is not null)
        {
            func = new ScriptObjectFuncMethod<T1, T2, T3, T4, TResult>(this, open);
        }
        else
        {
            var method = Script.FindInstanceMethod(Instance, methodName, 4, [typeof(T1), typeof(T2), typeof(T3), typeof(T4)]);
            open = ScriptObjectFuncHelper.CreateFunc<T1, T2, T3, T4, TResult>(InstanceType, key, method);
            func = open is not null
                ? new ScriptObjectFuncMethod<T1, T2, T3, T4, TResult>(this, open)
                : new ScriptObjectFuncMethod<T1, T2, T3, T4, TResult>(this, method);
        }

        _actions[key] = func;
        return func;
    }

    public ScriptObjectFuncMethod<T1, T2, T3, T4, T5, TResult> CreateFuncMethod<T1, T2, T3, T4, T5, TResult>(string methodName)
    {
        var key = CacheKey(methodName, "func", typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(TResult));
        if (_actions.TryGetValue(key, out var cached) && cached is ScriptObjectFuncMethod<T1, T2, T3, T4, T5, TResult> func)
        {
            return func;
        }

        var open = ScriptObjectFuncHelper.GetFunc<T1, T2, T3, T4, T5, TResult>(InstanceType, key);
        if (open is not null)
        {
            func = new ScriptObjectFuncMethod<T1, T2, T3, T4, T5, TResult>(this, open);
        }
        else
        {
            var method = Script.FindInstanceMethod(Instance, methodName, 5, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5)]);
            open = ScriptObjectFuncHelper.CreateFunc<T1, T2, T3, T4, T5, TResult>(InstanceType, key, method);
            func = open is not null
                ? new ScriptObjectFuncMethod<T1, T2, T3, T4, T5, TResult>(this, open)
                : new ScriptObjectFuncMethod<T1, T2, T3, T4, T5, TResult>(this, method);
        }

        _actions[key] = func;
        return func;
    }

    public ScriptObjectAsyncActionMethod CreateAsyncActionMethod(string methodName)
    {
        var key = CacheKey(methodName, "async-action");
        if (_actions.TryGetValue(key, out var cached) && cached is ScriptObjectAsyncActionMethod action)
        {
            return action;
        }

        var open = ScriptObjectFuncHelper.GetAsyncAction(InstanceType, key);
        if (open is not null)
        {
            action = new ScriptObjectAsyncActionMethod(this, open);
        }
        else
        {
            var method = Script.FindInstanceMethod(Instance, methodName, 0);
            open = ScriptObjectFuncHelper.CreateAsyncAction(InstanceType, key, method);
            action = open is not null
                ? new ScriptObjectAsyncActionMethod(this, open)
                : new ScriptObjectAsyncActionMethod(this, method);
        }

        _actions[key] = action;
        return action;
    }

    public ScriptObjectAsyncActionMethod<T1> CreateAsyncActionMethod<T1>(string methodName)
    {
        var key = CacheKey(methodName, "async-action", typeof(T1));
        if (_actions.TryGetValue(key, out var cached) && cached is ScriptObjectAsyncActionMethod<T1> action)
        {
            return action;
        }

        var open = ScriptObjectFuncHelper.GetAsyncAction<T1>(InstanceType, key);
        if (open is not null)
        {
            action = new ScriptObjectAsyncActionMethod<T1>(this, open);
        }
        else
        {
            var method = Script.FindInstanceMethod(Instance, methodName, 1, [typeof(T1)]);
            open = ScriptObjectFuncHelper.CreateAsyncAction<T1>(InstanceType, key, method);
            action = open is not null
                ? new ScriptObjectAsyncActionMethod<T1>(this, open)
                : new ScriptObjectAsyncActionMethod<T1>(this, method);
        }

        _actions[key] = action;
        return action;
    }

    public ScriptObjectAsyncActionMethod<T1, T2> CreateAsyncActionMethod<T1, T2>(string methodName)
    {
        var key = CacheKey(methodName, "async-action", typeof(T1), typeof(T2));
        if (_actions.TryGetValue(key, out var cached) && cached is ScriptObjectAsyncActionMethod<T1, T2> action)
        {
            return action;
        }

        var open = ScriptObjectFuncHelper.GetAsyncAction<T1, T2>(InstanceType, key);
        if (open is not null)
        {
            action = new ScriptObjectAsyncActionMethod<T1, T2>(this, open);
        }
        else
        {
            var method = Script.FindInstanceMethod(Instance, methodName, 2, [typeof(T1), typeof(T2)]);
            open = ScriptObjectFuncHelper.CreateAsyncAction<T1, T2>(InstanceType, key, method);
            action = open is not null
                ? new ScriptObjectAsyncActionMethod<T1, T2>(this, open)
                : new ScriptObjectAsyncActionMethod<T1, T2>(this, method);
        }

        _actions[key] = action;
        return action;
    }

    public ScriptObjectAsyncActionMethod<T1, T2, T3> CreateAsyncActionMethod<T1, T2, T3>(string methodName)
    {
        var key = CacheKey(methodName, "async-action", typeof(T1), typeof(T2), typeof(T3));
        if (_actions.TryGetValue(key, out var cached) && cached is ScriptObjectAsyncActionMethod<T1, T2, T3> action)
        {
            return action;
        }

        var open = ScriptObjectFuncHelper.GetAsyncAction<T1, T2, T3>(InstanceType, key);
        if (open is not null)
        {
            action = new ScriptObjectAsyncActionMethod<T1, T2, T3>(this, open);
        }
        else
        {
            var method = Script.FindInstanceMethod(Instance, methodName, 3, [typeof(T1), typeof(T2), typeof(T3)]);
            open = ScriptObjectFuncHelper.CreateAsyncAction<T1, T2, T3>(InstanceType, key, method);
            action = open is not null
                ? new ScriptObjectAsyncActionMethod<T1, T2, T3>(this, open)
                : new ScriptObjectAsyncActionMethod<T1, T2, T3>(this, method);
        }

        _actions[key] = action;
        return action;
    }

    public ScriptObjectAsyncActionMethod<T1, T2, T3, T4> CreateAsyncActionMethod<T1, T2, T3, T4>(string methodName)
    {
        var key = CacheKey(methodName, "async-action", typeof(T1), typeof(T2), typeof(T3), typeof(T4));
        if (_actions.TryGetValue(key, out var cached) && cached is ScriptObjectAsyncActionMethod<T1, T2, T3, T4> action)
        {
            return action;
        }

        var open = ScriptObjectFuncHelper.GetAsyncAction<T1, T2, T3, T4>(InstanceType, key);
        if (open is not null)
        {
            action = new ScriptObjectAsyncActionMethod<T1, T2, T3, T4>(this, open);
        }
        else
        {
            var method = Script.FindInstanceMethod(Instance, methodName, 4, [typeof(T1), typeof(T2), typeof(T3), typeof(T4)]);
            open = ScriptObjectFuncHelper.CreateAsyncAction<T1, T2, T3, T4>(InstanceType, key, method);
            action = open is not null
                ? new ScriptObjectAsyncActionMethod<T1, T2, T3, T4>(this, open)
                : new ScriptObjectAsyncActionMethod<T1, T2, T3, T4>(this, method);
        }

        _actions[key] = action;
        return action;
    }

    public ScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5> CreateAsyncActionMethod<T1, T2, T3, T4, T5>(string methodName)
    {
        var key = CacheKey(methodName, "async-action", typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5));
        if (_actions.TryGetValue(key, out var cached) && cached is ScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5> action)
        {
            return action;
        }

        var open = ScriptObjectFuncHelper.GetAsyncAction<T1, T2, T3, T4, T5>(InstanceType, key);
        if (open is not null)
        {
            action = new ScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5>(this, open);
        }
        else
        {
            var method = Script.FindInstanceMethod(Instance, methodName, 5, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5)]);
            open = ScriptObjectFuncHelper.CreateAsyncAction<T1, T2, T3, T4, T5>(InstanceType, key, method);
            action = open is not null
                ? new ScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5>(this, open)
                : new ScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5>(this, method);
        }

        _actions[key] = action;
        return action;
    }

    public ScriptObjectAsyncFuncMethod<TResult> CreateAsyncFuncMethod<TResult>(string methodName)
    {
        var key = CacheKey(methodName, "async-func", typeof(TResult));
        if (_actions.TryGetValue(key, out var cached) && cached is ScriptObjectAsyncFuncMethod<TResult> func)
        {
            return func;
        }

        var open = ScriptObjectFuncHelper.GetAsyncFunc<TResult>(InstanceType, key);
        if (open is not null)
        {
            func = new ScriptObjectAsyncFuncMethod<TResult>(this, open);
        }
        else
        {
            var method = Script.FindInstanceMethod(Instance, methodName, 0);
            open = ScriptObjectFuncHelper.CreateAsyncFunc<TResult>(InstanceType, key, method);
            func = open is not null
                ? new ScriptObjectAsyncFuncMethod<TResult>(this, open)
                : new ScriptObjectAsyncFuncMethod<TResult>(this, method);
        }

        _actions[key] = func;
        return func;
    }

    public ScriptObjectAsyncFuncMethod<T1, TResult> CreateAsyncFuncMethod<T1, TResult>(string methodName)
    {
        var key = CacheKey(methodName, "async-func", typeof(T1), typeof(TResult));
        if (_actions.TryGetValue(key, out var cached) && cached is ScriptObjectAsyncFuncMethod<T1, TResult> func)
        {
            return func;
        }

        var open = ScriptObjectFuncHelper.GetAsyncFunc<T1, TResult>(InstanceType, key);
        if (open is not null)
        {
            func = new ScriptObjectAsyncFuncMethod<T1, TResult>(this, open);
        }
        else
        {
            var method = Script.FindInstanceMethod(Instance, methodName, 1, [typeof(T1)]);
            open = ScriptObjectFuncHelper.CreateAsyncFunc<T1, TResult>(InstanceType, key, method);
            func = open is not null
                ? new ScriptObjectAsyncFuncMethod<T1, TResult>(this, open)
                : new ScriptObjectAsyncFuncMethod<T1, TResult>(this, method);
        }

        _actions[key] = func;
        return func;
    }

    public ScriptObjectAsyncFuncMethod<T1, T2, TResult> CreateAsyncFuncMethod<T1, T2, TResult>(string methodName)
    {
        var key = CacheKey(methodName, "async-func", typeof(T1), typeof(T2), typeof(TResult));
        if (_actions.TryGetValue(key, out var cached) && cached is ScriptObjectAsyncFuncMethod<T1, T2, TResult> func)
        {
            return func;
        }

        var open = ScriptObjectFuncHelper.GetAsyncFunc<T1, T2, TResult>(InstanceType, key);
        if (open is not null)
        {
            func = new ScriptObjectAsyncFuncMethod<T1, T2, TResult>(this, open);
        }
        else
        {
            var method = Script.FindInstanceMethod(Instance, methodName, 2, [typeof(T1), typeof(T2)]);
            open = ScriptObjectFuncHelper.CreateAsyncFunc<T1, T2, TResult>(InstanceType, key, method);
            func = open is not null
                ? new ScriptObjectAsyncFuncMethod<T1, T2, TResult>(this, open)
                : new ScriptObjectAsyncFuncMethod<T1, T2, TResult>(this, method);
        }

        _actions[key] = func;
        return func;
    }

    public ScriptObjectAsyncFuncMethod<T1, T2, T3, TResult> CreateAsyncFuncMethod<T1, T2, T3, TResult>(string methodName)
    {
        var key = CacheKey(methodName, "async-func", typeof(T1), typeof(T2), typeof(T3), typeof(TResult));
        if (_actions.TryGetValue(key, out var cached) && cached is ScriptObjectAsyncFuncMethod<T1, T2, T3, TResult> func)
        {
            return func;
        }

        var open = ScriptObjectFuncHelper.GetAsyncFunc<T1, T2, T3, TResult>(InstanceType, key);
        if (open is not null)
        {
            func = new ScriptObjectAsyncFuncMethod<T1, T2, T3, TResult>(this, open);
        }
        else
        {
            var method = Script.FindInstanceMethod(Instance, methodName, 3, [typeof(T1), typeof(T2), typeof(T3)]);
            open = ScriptObjectFuncHelper.CreateAsyncFunc<T1, T2, T3, TResult>(InstanceType, key, method);
            func = open is not null
                ? new ScriptObjectAsyncFuncMethod<T1, T2, T3, TResult>(this, open)
                : new ScriptObjectAsyncFuncMethod<T1, T2, T3, TResult>(this, method);
        }

        _actions[key] = func;
        return func;
    }

    public ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, TResult> CreateAsyncFuncMethod<T1, T2, T3, T4, TResult>(string methodName)
    {
        var key = CacheKey(methodName, "async-func", typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(TResult));
        if (_actions.TryGetValue(key, out var cached) && cached is ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, TResult> func)
        {
            return func;
        }

        var open = ScriptObjectFuncHelper.GetAsyncFunc<T1, T2, T3, T4, TResult>(InstanceType, key);
        if (open is not null)
        {
            func = new ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, TResult>(this, open);
        }
        else
        {
            var method = Script.FindInstanceMethod(Instance, methodName, 4, [typeof(T1), typeof(T2), typeof(T3), typeof(T4)]);
            open = ScriptObjectFuncHelper.CreateAsyncFunc<T1, T2, T3, T4, TResult>(InstanceType, key, method);
            func = open is not null
                ? new ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, TResult>(this, open)
                : new ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, TResult>(this, method);
        }

        _actions[key] = func;
        return func;
    }

    public ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, TResult> CreateAsyncFuncMethod<T1, T2, T3, T4, T5, TResult>(string methodName)
    {
        var key = CacheKey(methodName, "async-func", typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(TResult));
        if (_actions.TryGetValue(key, out var cached) && cached is ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, TResult> func)
        {
            return func;
        }

        var open = ScriptObjectFuncHelper.GetAsyncFunc<T1, T2, T3, T4, T5, TResult>(InstanceType, key);
        if (open is not null)
        {
            func = new ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, TResult>(this, open);
        }
        else
        {
            var method = Script.FindInstanceMethod(Instance, methodName, 5, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5)]);
            open = ScriptObjectFuncHelper.CreateAsyncFunc<T1, T2, T3, T4, T5, TResult>(InstanceType, key, method);
            func = open is not null
                ? new ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, TResult>(this, open)
                : new ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, TResult>(this, method);
        }

        _actions[key] = func;
        return func;
    }

    public void InvokeAction(string methodName) => CreateActionMethod(methodName).Invoke();

    public void InvokeAction<T1>(string methodName, T1 arg1) => CreateActionMethod<T1>(methodName).Invoke(arg1);

    public void InvokeAction<T1, T2>(string methodName, T1 arg1, T2 arg2) => CreateActionMethod<T1, T2>(methodName).Invoke(arg1, arg2);

    public void InvokeAction<T1, T2, T3>(string methodName, T1 arg1, T2 arg2, T3 arg3) => CreateActionMethod<T1, T2, T3>(methodName).Invoke(arg1, arg2, arg3);

    public void InvokeAction<T1, T2, T3, T4>(string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4) => CreateActionMethod<T1, T2, T3, T4>(methodName).Invoke(arg1, arg2, arg3, arg4);

    public void InvokeAction<T1, T2, T3, T4, T5>(string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5) => CreateActionMethod<T1, T2, T3, T4, T5>(methodName).Invoke(arg1, arg2, arg3, arg4, arg5);

    public TResult InvokeFunc<TResult>(string methodName) => CreateFuncMethod<TResult>(methodName).Invoke();

    public TResult InvokeFunc<T1, TResult>(string methodName, T1 arg1) => CreateFuncMethod<T1, TResult>(methodName).Invoke(arg1);

    public TResult InvokeFunc<T1, T2, TResult>(string methodName, T1 arg1, T2 arg2) => CreateFuncMethod<T1, T2, TResult>(methodName).Invoke(arg1, arg2);

    public TResult InvokeFunc<T1, T2, T3, TResult>(string methodName, T1 arg1, T2 arg2, T3 arg3) => CreateFuncMethod<T1, T2, T3, TResult>(methodName).Invoke(arg1, arg2, arg3);

    public TResult InvokeFunc<T1, T2, T3, T4, TResult>(string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4) => CreateFuncMethod<T1, T2, T3, T4, TResult>(methodName).Invoke(arg1, arg2, arg3, arg4);

    public TResult InvokeFunc<T1, T2, T3, T4, T5, TResult>(string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5) => CreateFuncMethod<T1, T2, T3, T4, T5, TResult>(methodName).Invoke(arg1, arg2, arg3, arg4, arg5);

    public Task InvokeAsyncAction(string methodName) => CreateAsyncActionMethod(methodName).InvokeAsync();

    public Task InvokeAsyncAction<T1>(string methodName, T1 arg1) => CreateAsyncActionMethod<T1>(methodName).InvokeAsync(arg1);

    public Task InvokeAsyncAction<T1, T2>(string methodName, T1 arg1, T2 arg2) => CreateAsyncActionMethod<T1, T2>(methodName).InvokeAsync(arg1, arg2);

    public Task InvokeAsyncAction<T1, T2, T3>(string methodName, T1 arg1, T2 arg2, T3 arg3) => CreateAsyncActionMethod<T1, T2, T3>(methodName).InvokeAsync(arg1, arg2, arg3);

    public Task InvokeAsyncAction<T1, T2, T3, T4>(string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4) => CreateAsyncActionMethod<T1, T2, T3, T4>(methodName).InvokeAsync(arg1, arg2, arg3, arg4);

    public Task InvokeAsyncAction<T1, T2, T3, T4, T5>(string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5) => CreateAsyncActionMethod<T1, T2, T3, T4, T5>(methodName).InvokeAsync(arg1, arg2, arg3, arg4, arg5);

    public Task<TResult> InvokeAsyncFunc<TResult>(string methodName) => CreateAsyncFuncMethod<TResult>(methodName).InvokeAsync();

    public Task<TResult> InvokeAsyncFunc<T1, TResult>(string methodName, T1 arg1) => CreateAsyncFuncMethod<T1, TResult>(methodName).InvokeAsync(arg1);

    public Task<TResult> InvokeAsyncFunc<T1, T2, TResult>(string methodName, T1 arg1, T2 arg2) => CreateAsyncFuncMethod<T1, T2, TResult>(methodName).InvokeAsync(arg1, arg2);

    public Task<TResult> InvokeAsyncFunc<T1, T2, T3, TResult>(string methodName, T1 arg1, T2 arg2, T3 arg3) => CreateAsyncFuncMethod<T1, T2, T3, TResult>(methodName).InvokeAsync(arg1, arg2, arg3);

    public Task<TResult> InvokeAsyncFunc<T1, T2, T3, T4, TResult>(string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4) => CreateAsyncFuncMethod<T1, T2, T3, T4, TResult>(methodName).InvokeAsync(arg1, arg2, arg3, arg4);

    public Task<TResult> InvokeAsyncFunc<T1, T2, T3, T4, T5, TResult>(string methodName, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5) => CreateAsyncFuncMethod<T1, T2, T3, T4, T5, TResult>(methodName).InvokeAsync(arg1, arg2, arg3, arg4, arg5);

    private static string CacheKey(string methodName, string kind, params Type[] types) =>
        $"{methodName}:{kind}:{string.Join(",", types.Select(type => type.FullName))}";
}
