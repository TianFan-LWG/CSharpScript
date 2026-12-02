using System.Reflection;

namespace CSharpScript;

public sealed class ScriptAsyncFuncMethod<TResult>
{
    private readonly CompiledScript _script;
    private readonly Func<Task<TResult>> _method;

    internal ScriptAsyncFuncMethod(CompiledScript script, MethodInfo method)
    {
        _script = script;
        _method = (Func<Task<TResult>>)method.CreateDelegate(typeof(Func<Task<TResult>>));
    }

    public Task<TResult> InvokeAsync()
    {
        _script.ThrowIfDisposed();
        return _method();
    }
}

public sealed class ScriptAsyncFuncMethod<T1, TResult>
{
    private readonly CompiledScript _script;
    private readonly Func<T1, Task<TResult>> _method;

    internal ScriptAsyncFuncMethod(CompiledScript script, MethodInfo method)
    {
        _script = script;
        _method = (Func<T1, Task<TResult>>)method.CreateDelegate(typeof(Func<T1, Task<TResult>>));
    }

    public Task<TResult> InvokeAsync(T1 arg1)
    {
        _script.ThrowIfDisposed();
        return _method(arg1);
    }
}

public sealed class ScriptAsyncFuncMethod<T1, T2, TResult>
{
    private readonly CompiledScript _script;
    private readonly Func<T1, T2, Task<TResult>> _method;

    internal ScriptAsyncFuncMethod(CompiledScript script, MethodInfo method)
    {
        _script = script;
        _method = (Func<T1, T2, Task<TResult>>)method.CreateDelegate(typeof(Func<T1, T2, Task<TResult>>));
    }

    public Task<TResult> InvokeAsync(T1 arg1, T2 arg2)
    {
        _script.ThrowIfDisposed();
        return _method(arg1, arg2);
    }
}

public sealed class ScriptAsyncFuncMethod<T1, T2, T3, TResult>
{
    private readonly CompiledScript _script;
    private readonly Func<T1, T2, T3, Task<TResult>> _method;

    internal ScriptAsyncFuncMethod(CompiledScript script, MethodInfo method)
    {
        _script = script;
        _method = (Func<T1, T2, T3, Task<TResult>>)method.CreateDelegate(typeof(Func<T1, T2, T3, Task<TResult>>));
    }

    public Task<TResult> InvokeAsync(T1 arg1, T2 arg2, T3 arg3)
    {
        _script.ThrowIfDisposed();
        return _method(arg1, arg2, arg3);
    }
}

public sealed class ScriptAsyncFuncMethod<T1, T2, T3, T4, TResult>
{
    private readonly CompiledScript _script;
    private readonly Func<T1, T2, T3, T4, Task<TResult>> _method;

    internal ScriptAsyncFuncMethod(CompiledScript script, MethodInfo method)
    {
        _script = script;
        _method = (Func<T1, T2, T3, T4, Task<TResult>>)method.CreateDelegate(typeof(Func<T1, T2, T3, T4, Task<TResult>>));
    }

    public Task<TResult> InvokeAsync(T1 arg1, T2 arg2, T3 arg3, T4 arg4)
    {
        _script.ThrowIfDisposed();
        return _method(arg1, arg2, arg3, arg4);
    }
}

public sealed class ScriptAsyncFuncMethod<T1, T2, T3, T4, T5, TResult>
{
    private readonly CompiledScript _script;
    private readonly Func<T1, T2, T3, T4, T5, Task<TResult>> _method;

    internal ScriptAsyncFuncMethod(CompiledScript script, MethodInfo method)
    {
        _script = script;
        _method = (Func<T1, T2, T3, T4, T5, Task<TResult>>)method.CreateDelegate(typeof(Func<T1, T2, T3, T4, T5, Task<TResult>>));
    }

    public Task<TResult> InvokeAsync(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
    {
        _script.ThrowIfDisposed();
        return _method(arg1, arg2, arg3, arg4, arg5);
    }
}

