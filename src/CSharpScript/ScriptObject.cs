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
        var key = $"{methodName}:0";
        if (_actions.TryGetValue(key, out var cached) && cached is ScriptObjectActionMethod action)
        {
            return action;
        }

        var created = new ScriptObjectActionMethod(this, Script.FindInstanceMethod(Instance, methodName, 0));
        _actions[key] = created;
        return created;
    }

    public ScriptObjectActionMethod<T> CreateActionMethod<T>(string methodName)
    {
        var key = $"{methodName}:1:{typeof(T).FullName}";
        if (_actions.TryGetValue(key, out var cached) && cached is ScriptObjectActionMethod<T> action)
        {
            return action;
        }

        var created = new ScriptObjectActionMethod<T>(
            this, Script.FindInstanceMethod(Instance, methodName, 1, [typeof(T)]));
        _actions[key] = created;
        return created;
    }

    public void InvokeActionMethod(string methodName) => CreateActionMethod(methodName).Invoke();

    public void InvokeActionMethod<T>(string methodName, T arg) => CreateActionMethod<T>(methodName).Invoke(arg);
}
