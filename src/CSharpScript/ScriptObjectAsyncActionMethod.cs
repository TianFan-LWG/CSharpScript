using System.Reflection;

namespace CSharpScript;

public sealed class ScriptObjectAsyncActionMethod
{
    private readonly ScriptObject _scriptObject;
    private readonly Func<Task> _method;

    internal ScriptObjectAsyncActionMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _method = (Func<Task>)method.CreateDelegate(TypesHelper.FuncType(typeof(Task)), scriptObject.Instance);
    }

    public Task InvokeAsync()
    {
        _scriptObject.Script.ThrowIfDisposed();
        return _method();
    }
}

public sealed class ScriptObjectAsyncActionMethod<T1>
{
    private readonly ScriptObject _scriptObject;
    private readonly Func<T1, Task> _method;

    internal ScriptObjectAsyncActionMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _method = (Func<T1, Task>)method.CreateDelegate(TypesHelper.FuncType(typeof(Task), typeof(T1)), scriptObject.Instance);
    }

    public Task InvokeAsync(T1 arg1)
    {
        _scriptObject.Script.ThrowIfDisposed();
        return _method(arg1);
    }
}

public sealed class ScriptObjectAsyncActionMethod<T1, T2>
{
    private readonly ScriptObject _scriptObject;
    private readonly Func<T1, T2, Task> _method;

    internal ScriptObjectAsyncActionMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _method = (Func<T1, T2, Task>)method.CreateDelegate(TypesHelper.FuncType(typeof(Task), typeof(T1), typeof(T2)), scriptObject.Instance);
    }

    public Task InvokeAsync(T1 arg1, T2 arg2)
    {
        _scriptObject.Script.ThrowIfDisposed();
        return _method(arg1, arg2);
    }
}

public sealed class ScriptObjectAsyncActionMethod<T1, T2, T3>
{
    private readonly ScriptObject _scriptObject;
    private readonly Func<T1, T2, T3, Task> _method;

    internal ScriptObjectAsyncActionMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _method = (Func<T1, T2, T3, Task>)method.CreateDelegate(TypesHelper.FuncType(typeof(Task), typeof(T1), typeof(T2), typeof(T3)), scriptObject.Instance);
    }

    public Task InvokeAsync(T1 arg1, T2 arg2, T3 arg3)
    {
        _scriptObject.Script.ThrowIfDisposed();
        return _method(arg1, arg2, arg3);
    }
}

public sealed class ScriptObjectAsyncActionMethod<T1, T2, T3, T4>
{
    private readonly ScriptObject _scriptObject;
    private readonly Func<T1, T2, T3, T4, Task> _method;

    internal ScriptObjectAsyncActionMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _method = (Func<T1, T2, T3, T4, Task>)method.CreateDelegate(TypesHelper.FuncType(typeof(Task), typeof(T1), typeof(T2), typeof(T3), typeof(T4)), scriptObject.Instance);
    }

    public Task InvokeAsync(T1 arg1, T2 arg2, T3 arg3, T4 arg4)
    {
        _scriptObject.Script.ThrowIfDisposed();
        return _method(arg1, arg2, arg3, arg4);
    }
}

public sealed class ScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5>
{
    private readonly ScriptObject _scriptObject;
    private readonly Func<T1, T2, T3, T4, T5, Task> _method;

    internal ScriptObjectAsyncActionMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _method = (Func<T1, T2, T3, T4, T5, Task>)method.CreateDelegate(TypesHelper.FuncType(typeof(Task), typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5)), scriptObject.Instance);
    }

    public Task InvokeAsync(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
    {
        _scriptObject.Script.ThrowIfDisposed();
        return _method(arg1, arg2, arg3, arg4, arg5);
    }
}
