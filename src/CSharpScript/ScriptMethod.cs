using System.Reflection;

namespace CSharpScript;

public sealed class ScriptMethod
{
    private readonly CompiledScript _script;
    private readonly MethodInfo _method;

    internal ScriptMethod(CompiledScript script, MethodInfo method)
    {
        _script = script;
        _method = method;
    }

    public string TypeName => _method.DeclaringType?.FullName ?? string.Empty;

    public string MethodName => _method.Name;

    public object? Invoke(params object?[]? args) => _script.InvokeCore(_method, null, args);

    public T Invoke<T>(params object?[]? args) => CompiledScript.ConvertResult<T>(Invoke(args));

    public Task<T> InvokeAsync<T>(params object?[]? args) => CompiledScript.AwaitResult<T>(Invoke(args));
}
