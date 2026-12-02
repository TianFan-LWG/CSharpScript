using System.Reflection;

namespace CSharpScript;

public sealed class ScriptObjectActionMethod
{
    private readonly ScriptObject _scriptObject;
    private readonly Action _method;

    internal ScriptObjectActionMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _method = (Action)method.CreateDelegate(TypesHelper.ActionType(), scriptObject.Instance);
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
        _method = (Action<T1>)method.CreateDelegate(TypesHelper.ActionType(typeof(T1)), scriptObject.Instance);
    }

    public void Invoke(T1 arg1)
    {
        _scriptObject.Script.ThrowIfDisposed();
        _method(arg1);
    }
}

public sealed class ScriptObjectActionMethod<T1, T2>
{
    private readonly ScriptObject _scriptObject;
    private readonly Action<T1, T2> _method;

    internal ScriptObjectActionMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _method = (Action<T1, T2>)method.CreateDelegate(TypesHelper.ActionType(typeof(T1), typeof(T2)), scriptObject.Instance);
    }

    public void Invoke(T1 arg1, T2 arg2)
    {
        _scriptObject.Script.ThrowIfDisposed();
        _method(arg1, arg2);
    }
}

public sealed class ScriptObjectActionMethod<T1, T2, T3>
{
    private readonly ScriptObject _scriptObject;
    private readonly Action<T1, T2, T3> _method;

    internal ScriptObjectActionMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _method = (Action<T1, T2, T3>)method.CreateDelegate(TypesHelper.ActionType(typeof(T1), typeof(T2), typeof(T3)), scriptObject.Instance);
    }

    public void Invoke(T1 arg1, T2 arg2, T3 arg3)
    {
        _scriptObject.Script.ThrowIfDisposed();
        _method(arg1, arg2, arg3);
    }
}

public sealed class ScriptObjectActionMethod<T1, T2, T3, T4>
{
    private readonly ScriptObject _scriptObject;
    private readonly Action<T1, T2, T3, T4> _method;

    internal ScriptObjectActionMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _method = (Action<T1, T2, T3, T4>)method.CreateDelegate(TypesHelper.ActionType(typeof(T1), typeof(T2), typeof(T3), typeof(T4)), scriptObject.Instance);
    }

    public void Invoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4)
    {
        _scriptObject.Script.ThrowIfDisposed();
        _method(arg1, arg2, arg3, arg4);
    }
}

public sealed class ScriptObjectActionMethod<T1, T2, T3, T4, T5>
{
    private readonly ScriptObject _scriptObject;
    private readonly Action<T1, T2, T3, T4, T5> _method;

    internal ScriptObjectActionMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _method = (Action<T1, T2, T3, T4, T5>)method.CreateDelegate(TypesHelper.ActionType(typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5)), scriptObject.Instance);
    }

    public void Invoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
    {
        _scriptObject.Script.ThrowIfDisposed();
        _method(arg1, arg2, arg3, arg4, arg5);
    }
}
