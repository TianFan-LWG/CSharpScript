using System.Reflection;

namespace CSharpScript;

public sealed class ScriptObjectAsyncFuncMethod<TResult>
{
    private readonly ScriptObject _scriptObject;
    private readonly Func<Task<TResult>> _method;

    internal ScriptObjectAsyncFuncMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _method = (Func<Task<TResult>>)method.CreateDelegate(TypesHelper.FuncType(typeof(Task<TResult>)), scriptObject.Instance);
    }

    public Task<TResult> InvokeAsync()
    {
        _scriptObject.Script.ThrowIfDisposed();
        return _method();
    }
}

public sealed class ScriptObjectAsyncFuncMethod<T1, TResult>
{
    private readonly ScriptObject _scriptObject;
    private readonly Func<T1, Task<TResult>> _method;

    internal ScriptObjectAsyncFuncMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _method = (Func<T1, Task<TResult>>)method.CreateDelegate(TypesHelper.FuncType(typeof(Task<TResult>), typeof(T1)), scriptObject.Instance);
    }

    public Task<TResult> InvokeAsync(T1 arg1)
    {
        _scriptObject.Script.ThrowIfDisposed();
        return _method(arg1);
    }
}

public sealed class ScriptObjectAsyncFuncMethod<T1, T2, TResult>
{
    private readonly ScriptObject _scriptObject;
    private readonly Func<T1, T2, Task<TResult>> _method;

    internal ScriptObjectAsyncFuncMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _method = (Func<T1, T2, Task<TResult>>)method.CreateDelegate(TypesHelper.FuncType(typeof(Task<TResult>), typeof(T1), typeof(T2)), scriptObject.Instance);
    }

    public Task<TResult> InvokeAsync(T1 arg1, T2 arg2)
    {
        _scriptObject.Script.ThrowIfDisposed();
        return _method(arg1, arg2);
    }
}

public sealed class ScriptObjectAsyncFuncMethod<T1, T2, T3, TResult>
{
    private readonly ScriptObject _scriptObject;
    private readonly Func<T1, T2, T3, Task<TResult>> _method;

    internal ScriptObjectAsyncFuncMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _method = (Func<T1, T2, T3, Task<TResult>>)method.CreateDelegate(TypesHelper.FuncType(typeof(Task<TResult>), typeof(T1), typeof(T2), typeof(T3)), scriptObject.Instance);
    }

    public Task<TResult> InvokeAsync(T1 arg1, T2 arg2, T3 arg3)
    {
        _scriptObject.Script.ThrowIfDisposed();
        return _method(arg1, arg2, arg3);
    }
}

public sealed class ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, TResult>
{
    private readonly ScriptObject _scriptObject;
    private readonly Func<T1, T2, T3, T4, Task<TResult>> _method;

    internal ScriptObjectAsyncFuncMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _method = (Func<T1, T2, T3, T4, Task<TResult>>)method.CreateDelegate(TypesHelper.FuncType(typeof(Task<TResult>), typeof(T1), typeof(T2), typeof(T3), typeof(T4)), scriptObject.Instance);
    }

    public Task<TResult> InvokeAsync(T1 arg1, T2 arg2, T3 arg3, T4 arg4)
    {
        _scriptObject.Script.ThrowIfDisposed();
        return _method(arg1, arg2, arg3, arg4);
    }
}

public sealed class ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, TResult>
{
    private readonly ScriptObject _scriptObject;
    private readonly Func<T1, T2, T3, T4, T5, Task<TResult>> _method;

    internal ScriptObjectAsyncFuncMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _method = (Func<T1, T2, T3, T4, T5, Task<TResult>>)method.CreateDelegate(TypesHelper.FuncType(typeof(Task<TResult>), typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5)), scriptObject.Instance);
    }

    public Task<TResult> InvokeAsync(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
    {
        _scriptObject.Script.ThrowIfDisposed();
        return _method(arg1, arg2, arg3, arg4, arg5);
    }
}
