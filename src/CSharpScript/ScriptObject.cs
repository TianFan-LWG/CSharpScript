namespace CSharpScript;

public sealed class ScriptObject
{
    private readonly CompiledScript _script;

    internal ScriptObject(CompiledScript script, object instance)
    {
        _script = script;
        Instance = instance;
    }

    public object Instance { get; }

    public object? Invoke(string methodName, params object?[]? args) =>
        _script.Invoke(Instance, methodName, args);

    public T Invoke<T>(string methodName, params object?[]? args) =>
        CompiledScript.ConvertResult<T>(Invoke(methodName, args));

    public Task<T> InvokeAsync<T>(string methodName, params object?[]? args) =>
        CompiledScript.AwaitResult<T>(Invoke(methodName, args));

    public object? Get(string memberName) => _script.GetMember(Instance, memberName);

    public T Get<T>(string memberName) => _script.GetMember<T>(Instance, memberName);

    public void Set(string memberName, object? value) => _script.SetMember(Instance, memberName, value);
}
