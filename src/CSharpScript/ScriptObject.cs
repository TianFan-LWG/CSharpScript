using System.Collections.Concurrent;

namespace CSharpScript;

public sealed class ScriptObject
{
    public CompiledScript Script { get; }
    public object Instance { get; }
    public Type InstanceType { get; }
    private readonly ConcurrentDictionary<string, object> _actions = new();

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

    public object? Get(string memberName) => Script.GetMember(Instance, memberName);

    public T Get<T>(string memberName) => Script.GetMember<T>(Instance, memberName);

    public void Set(string memberName, object? value) => Script.SetMember(Instance, memberName, value);

    public ScriptObjectActionMethod CreateActionMethod(string methodName)
    {
        var key = CacheKey(methodName, "action");
        if (_actions.TryGetValue(key, out var cached) && cached is ScriptObjectActionMethod action)
        {
            return action;
        }

        var created = new ScriptObjectActionMethod(this, Script.FindInstanceMethod(Instance, methodName, 0));
        _actions[key] = created;
        return created;
    }

    public ScriptObjectActionMethod<T1> CreateActionMethod<T1>(string methodName)
    {
        var key = CacheKey(methodName, "action", typeof(T1));
        if (_actions.TryGetValue(key, out var cached) && cached is ScriptObjectActionMethod<T1> action)
        {
            return action;
        }

        var created = new ScriptObjectActionMethod<T1>(
            this, Script.FindInstanceMethod(Instance, methodName, 1, [typeof(T1)]));
        _actions[key] = created;
        return created;
    }

    public ScriptObjectActionMethod<T1, T2> CreateActionMethod<T1, T2>(string methodName)
    {
        var key = CacheKey(methodName, "action", typeof(T1), typeof(T2));
        if (_actions.TryGetValue(key, out var cached) && cached is ScriptObjectActionMethod<T1, T2> action)
        {
            return action;
        }

        var created = new ScriptObjectActionMethod<T1, T2>(
            this, Script.FindInstanceMethod(Instance, methodName, 2, [typeof(T1), typeof(T2)]));
        _actions[key] = created;
        return created;
    }

    public ScriptObjectActionMethod<T1, T2, T3> CreateActionMethod<T1, T2, T3>(string methodName)
    {
        var key = CacheKey(methodName, "action", typeof(T1), typeof(T2), typeof(T3));
        if (_actions.TryGetValue(key, out var cached) && cached is ScriptObjectActionMethod<T1, T2, T3> action)
        {
            return action;
        }

        var created = new ScriptObjectActionMethod<T1, T2, T3>(
            this, Script.FindInstanceMethod(Instance, methodName, 3, [typeof(T1), typeof(T2), typeof(T3)]));
        _actions[key] = created;
        return created;
    }

    public ScriptObjectActionMethod<T1, T2, T3, T4> CreateActionMethod<T1, T2, T3, T4>(string methodName)
    {
        var key = CacheKey(methodName, "action", typeof(T1), typeof(T2), typeof(T3), typeof(T4));
        if (_actions.TryGetValue(key, out var cached) && cached is ScriptObjectActionMethod<T1, T2, T3, T4> action)
        {
            return action;
        }

        var created = new ScriptObjectActionMethod<T1, T2, T3, T4>(
            this, Script.FindInstanceMethod(Instance, methodName, 4, [typeof(T1), typeof(T2), typeof(T3), typeof(T4)]));
        _actions[key] = created;
        return created;
    }

    public ScriptObjectActionMethod<T1, T2, T3, T4, T5> CreateActionMethod<T1, T2, T3, T4, T5>(string methodName)
    {
        var key = CacheKey(methodName, "action", typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5));
        if (_actions.TryGetValue(key, out var cached) && cached is ScriptObjectActionMethod<T1, T2, T3, T4, T5> action)
        {
            return action;
        }

        var created = new ScriptObjectActionMethod<T1, T2, T3, T4, T5>(
            this, Script.FindInstanceMethod(Instance, methodName, 5, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5)]));
        _actions[key] = created;
        return created;
    }

    public ScriptObjectFuncMethod<TResult> CreateFuncMethod<TResult>(string methodName)
    {
        var key = CacheKey(methodName, "func", typeof(TResult));
        if (_actions.TryGetValue(key, out var cached) && cached is ScriptObjectFuncMethod<TResult> func)
        {
            return func;
        }

        var created = new ScriptObjectFuncMethod<TResult>(
            this, Script.FindInstanceMethod(Instance, methodName, 0));
        _actions[key] = created;
        return created;
    }

    public ScriptObjectFuncMethod<T1, TResult> CreateFuncMethod<T1, TResult>(string methodName)
    {
        var key = CacheKey(methodName, "func", typeof(T1), typeof(TResult));
        if (_actions.TryGetValue(key, out var cached) && cached is ScriptObjectFuncMethod<T1, TResult> func)
        {
            return func;
        }

        var created = new ScriptObjectFuncMethod<T1, TResult>(
            this, Script.FindInstanceMethod(Instance, methodName, 1, [typeof(T1)]));
        _actions[key] = created;
        return created;
    }

    public ScriptObjectFuncMethod<T1, T2, TResult> CreateFuncMethod<T1, T2, TResult>(string methodName)
    {
        var key = CacheKey(methodName, "func", typeof(T1), typeof(T2), typeof(TResult));
        if (_actions.TryGetValue(key, out var cached) && cached is ScriptObjectFuncMethod<T1, T2, TResult> func)
        {
            return func;
        }

        var created = new ScriptObjectFuncMethod<T1, T2, TResult>(
            this, Script.FindInstanceMethod(Instance, methodName, 2, [typeof(T1), typeof(T2)]));
        _actions[key] = created;
        return created;
    }

    public ScriptObjectFuncMethod<T1, T2, T3, TResult> CreateFuncMethod<T1, T2, T3, TResult>(string methodName)
    {
        var key = CacheKey(methodName, "func", typeof(T1), typeof(T2), typeof(T3), typeof(TResult));
        if (_actions.TryGetValue(key, out var cached) && cached is ScriptObjectFuncMethod<T1, T2, T3, TResult> func)
        {
            return func;
        }

        var created = new ScriptObjectFuncMethod<T1, T2, T3, TResult>(
            this, Script.FindInstanceMethod(Instance, methodName, 3, [typeof(T1), typeof(T2), typeof(T3)]));
        _actions[key] = created;
        return created;
    }

    public ScriptObjectFuncMethod<T1, T2, T3, T4, TResult> CreateFuncMethod<T1, T2, T3, T4, TResult>(string methodName)
    {
        var key = CacheKey(methodName, "func", typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(TResult));
        if (_actions.TryGetValue(key, out var cached) && cached is ScriptObjectFuncMethod<T1, T2, T3, T4, TResult> func)
        {
            return func;
        }

        var created = new ScriptObjectFuncMethod<T1, T2, T3, T4, TResult>(
            this, Script.FindInstanceMethod(Instance, methodName, 4, [typeof(T1), typeof(T2), typeof(T3), typeof(T4)]));
        _actions[key] = created;
        return created;
    }

    public ScriptObjectFuncMethod<T1, T2, T3, T4, T5, TResult> CreateFuncMethod<T1, T2, T3, T4, T5, TResult>(string methodName)
    {
        var key = CacheKey(methodName, "func", typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(TResult));
        if (_actions.TryGetValue(key, out var cached) && cached is ScriptObjectFuncMethod<T1, T2, T3, T4, T5, TResult> func)
        {
            return func;
        }

        var created = new ScriptObjectFuncMethod<T1, T2, T3, T4, T5, TResult>(
            this, Script.FindInstanceMethod(Instance, methodName, 5, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5)]));
        _actions[key] = created;
        return created;
    }

    public ScriptObjectAsyncActionMethod CreateAsyncActionMethod(string methodName)
    {
        var key = CacheKey(methodName, "async-action");
        if (_actions.TryGetValue(key, out var cached) && cached is ScriptObjectAsyncActionMethod action)
        {
            return action;
        }

        var created = new ScriptObjectAsyncActionMethod(this, Script.FindInstanceMethod(Instance, methodName, 0));
        _actions[key] = created;
        return created;
    }

    public ScriptObjectAsyncActionMethod<T1> CreateAsyncActionMethod<T1>(string methodName)
    {
        var key = CacheKey(methodName, "async-action", typeof(T1));
        if (_actions.TryGetValue(key, out var cached) && cached is ScriptObjectAsyncActionMethod<T1> action)
        {
            return action;
        }

        var created = new ScriptObjectAsyncActionMethod<T1>(
            this, Script.FindInstanceMethod(Instance, methodName, 1, [typeof(T1)]));
        _actions[key] = created;
        return created;
    }

    public ScriptObjectAsyncActionMethod<T1, T2> CreateAsyncActionMethod<T1, T2>(string methodName)
    {
        var key = CacheKey(methodName, "async-action", typeof(T1), typeof(T2));
        if (_actions.TryGetValue(key, out var cached) && cached is ScriptObjectAsyncActionMethod<T1, T2> action)
        {
            return action;
        }

        var created = new ScriptObjectAsyncActionMethod<T1, T2>(
            this, Script.FindInstanceMethod(Instance, methodName, 2, [typeof(T1), typeof(T2)]));
        _actions[key] = created;
        return created;
    }

    public ScriptObjectAsyncActionMethod<T1, T2, T3> CreateAsyncActionMethod<T1, T2, T3>(string methodName)
    {
        var key = CacheKey(methodName, "async-action", typeof(T1), typeof(T2), typeof(T3));
        if (_actions.TryGetValue(key, out var cached) && cached is ScriptObjectAsyncActionMethod<T1, T2, T3> action)
        {
            return action;
        }

        var created = new ScriptObjectAsyncActionMethod<T1, T2, T3>(
            this, Script.FindInstanceMethod(Instance, methodName, 3, [typeof(T1), typeof(T2), typeof(T3)]));
        _actions[key] = created;
        return created;
    }

    public ScriptObjectAsyncActionMethod<T1, T2, T3, T4> CreateAsyncActionMethod<T1, T2, T3, T4>(string methodName)
    {
        var key = CacheKey(methodName, "async-action", typeof(T1), typeof(T2), typeof(T3), typeof(T4));
        if (_actions.TryGetValue(key, out var cached) && cached is ScriptObjectAsyncActionMethod<T1, T2, T3, T4> action)
        {
            return action;
        }

        var created = new ScriptObjectAsyncActionMethod<T1, T2, T3, T4>(
            this, Script.FindInstanceMethod(Instance, methodName, 4, [typeof(T1), typeof(T2), typeof(T3), typeof(T4)]));
        _actions[key] = created;
        return created;
    }

    public ScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5> CreateAsyncActionMethod<T1, T2, T3, T4, T5>(string methodName)
    {
        var key = CacheKey(methodName, "async-action", typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5));
        if (_actions.TryGetValue(key, out var cached) && cached is ScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5> action)
        {
            return action;
        }

        var created = new ScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5>(
            this, Script.FindInstanceMethod(Instance, methodName, 5, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5)]));
        _actions[key] = created;
        return created;
    }

    public ScriptObjectAsyncFuncMethod<TResult> CreateAsyncFuncMethod<TResult>(string methodName)
    {
        var key = CacheKey(methodName, "async-func", typeof(TResult));
        if (_actions.TryGetValue(key, out var cached) && cached is ScriptObjectAsyncFuncMethod<TResult> func)
        {
            return func;
        }

        var created = new ScriptObjectAsyncFuncMethod<TResult>(
            this, Script.FindInstanceMethod(Instance, methodName, 0));
        _actions[key] = created;
        return created;
    }

    public ScriptObjectAsyncFuncMethod<T1, TResult> CreateAsyncFuncMethod<T1, TResult>(string methodName)
    {
        var key = CacheKey(methodName, "async-func", typeof(T1), typeof(TResult));
        if (_actions.TryGetValue(key, out var cached) && cached is ScriptObjectAsyncFuncMethod<T1, TResult> func)
        {
            return func;
        }

        var created = new ScriptObjectAsyncFuncMethod<T1, TResult>(
            this, Script.FindInstanceMethod(Instance, methodName, 1, [typeof(T1)]));
        _actions[key] = created;
        return created;
    }

    public ScriptObjectAsyncFuncMethod<T1, T2, TResult> CreateAsyncFuncMethod<T1, T2, TResult>(string methodName)
    {
        var key = CacheKey(methodName, "async-func", typeof(T1), typeof(T2), typeof(TResult));
        if (_actions.TryGetValue(key, out var cached) && cached is ScriptObjectAsyncFuncMethod<T1, T2, TResult> func)
        {
            return func;
        }

        var created = new ScriptObjectAsyncFuncMethod<T1, T2, TResult>(
            this, Script.FindInstanceMethod(Instance, methodName, 2, [typeof(T1), typeof(T2)]));
        _actions[key] = created;
        return created;
    }

    public ScriptObjectAsyncFuncMethod<T1, T2, T3, TResult> CreateAsyncFuncMethod<T1, T2, T3, TResult>(string methodName)
    {
        var key = CacheKey(methodName, "async-func", typeof(T1), typeof(T2), typeof(T3), typeof(TResult));
        if (_actions.TryGetValue(key, out var cached) && cached is ScriptObjectAsyncFuncMethod<T1, T2, T3, TResult> func)
        {
            return func;
        }

        var created = new ScriptObjectAsyncFuncMethod<T1, T2, T3, TResult>(
            this, Script.FindInstanceMethod(Instance, methodName, 3, [typeof(T1), typeof(T2), typeof(T3)]));
        _actions[key] = created;
        return created;
    }

    public ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, TResult> CreateAsyncFuncMethod<T1, T2, T3, T4, TResult>(string methodName)
    {
        var key = CacheKey(methodName, "async-func", typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(TResult));
        if (_actions.TryGetValue(key, out var cached) && cached is ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, TResult> func)
        {
            return func;
        }

        var created = new ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, TResult>(
            this, Script.FindInstanceMethod(Instance, methodName, 4, [typeof(T1), typeof(T2), typeof(T3), typeof(T4)]));
        _actions[key] = created;
        return created;
    }

    public ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, TResult> CreateAsyncFuncMethod<T1, T2, T3, T4, T5, TResult>(string methodName)
    {
        var key = CacheKey(methodName, "async-func", typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(TResult));
        if (_actions.TryGetValue(key, out var cached) && cached is ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, TResult> func)
        {
            return func;
        }

        var created = new ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, TResult>(
            this, Script.FindInstanceMethod(Instance, methodName, 5, [typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5)]));
        _actions[key] = created;
        return created;
    }

    public void InvokeActionMethod(string methodName) => CreateActionMethod(methodName).Invoke();

    public void InvokeActionMethod<T>(string methodName, T arg) => CreateActionMethod<T>(methodName).Invoke(arg);

    private static string CacheKey(string methodName, string kind, params Type[] types) =>
        $"{methodName}:{kind}:{string.Join(",", types.Select(type => type.FullName))}";
}
