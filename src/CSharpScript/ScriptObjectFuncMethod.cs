using System.Reflection;

namespace CSharpScript;

public sealed class ScriptObjectFuncMethod<TResult>
{
    private readonly ScriptObject _scriptObject;
    private readonly Func<TResult> _method;

    internal ScriptObjectFuncMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _method = (Func<TResult>)method.CreateDelegate(typeof(Func<TResult>), scriptObject.Instance);
    }

    public TResult Invoke()
    {
        _scriptObject.Script.ThrowIfDisposed();
        return _method();
    }
}

public sealed class ScriptObjectFuncMethod<T1, TResult>
{
    private readonly ScriptObject _scriptObject;
    private readonly Func<T1, TResult> _method;

    internal ScriptObjectFuncMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _method = (Func<T1, TResult>)method.CreateDelegate(typeof(Func<T1, TResult>), scriptObject.Instance);
    }

    public TResult Invoke(T1 arg1)
    {
        _scriptObject.Script.ThrowIfDisposed();
        return _method(arg1);
    }
}

public sealed class ScriptObjectFuncMethod<T1, T2, TResult>
{
    private readonly ScriptObject _scriptObject;
    private readonly Func<T1, T2, TResult> _method;

    internal ScriptObjectFuncMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _method = (Func<T1, T2, TResult>)method.CreateDelegate(typeof(Func<T1, T2, TResult>), scriptObject.Instance);
    }

    public TResult Invoke(T1 arg1, T2 arg2)
    {
        _scriptObject.Script.ThrowIfDisposed();
        return _method(arg1, arg2);
    }
}

public sealed class ScriptObjectFuncMethod<T1, T2, T3, TResult>
{
    private readonly ScriptObject _scriptObject;
    private readonly Func<T1, T2, T3, TResult> _method;

    internal ScriptObjectFuncMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _method = (Func<T1, T2, T3, TResult>)method.CreateDelegate(typeof(Func<T1, T2, T3, TResult>), scriptObject.Instance);
    }

    public TResult Invoke(T1 arg1, T2 arg2, T3 arg3)
    {
        _scriptObject.Script.ThrowIfDisposed();
        return _method(arg1, arg2, arg3);
    }
}

public sealed class ScriptObjectFuncMethod<T1, T2, T3, T4, TResult>
{
    private readonly ScriptObject _scriptObject;
    private readonly Func<T1, T2, T3, T4, TResult> _method;

    internal ScriptObjectFuncMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _method = (Func<T1, T2, T3, T4, TResult>)method.CreateDelegate(typeof(Func<T1, T2, T3, T4, TResult>), scriptObject.Instance);
    }

    public TResult Invoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4)
    {
        _scriptObject.Script.ThrowIfDisposed();
        return _method(arg1, arg2, arg3, arg4);
    }
}

public sealed class ScriptObjectFuncMethod<T1, T2, T3, T4, T5, TResult>
{
    private readonly ScriptObject _scriptObject;
    private readonly Func<T1, T2, T3, T4, T5, TResult> _method;

    internal ScriptObjectFuncMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _method = (Func<T1, T2, T3, T4, T5, TResult>)method.CreateDelegate(typeof(Func<T1, T2, T3, T4, T5, TResult>), scriptObject.Instance);
    }

    public TResult Invoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
    {
        _scriptObject.Script.ThrowIfDisposed();
        return _method(arg1, arg2, arg3, arg4, arg5);
    }
}
