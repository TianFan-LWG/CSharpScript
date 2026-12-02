using System.Reflection;

namespace CSharpScript;

public sealed class ScriptObjectActionMethod
{
    private readonly ScriptObject _scriptObject;
    private readonly Action _method;

    internal ScriptObjectActionMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _method = (Action)method.CreateDelegate(typeof(Action), scriptObject.Instance);
    }

    public void Invoke()
    {
        _scriptObject.Script.ThrowIfDisposed();
        _method();
    }
}

public sealed class ScriptObjectActionMethod<T1>
{
    private readonly ScriptObject _scriptObject;
    private readonly Action<T1> _method;

    internal ScriptObjectActionMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _method = (Action<T1>)method.CreateDelegate(typeof(Action<T1>), scriptObject.Instance);
    }

    public void Invoke(T1 arg1)
    {
        _scriptObject.Script.ThrowIfDisposed();
        _method(arg1);
    }
}
