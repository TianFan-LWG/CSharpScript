using System.Reflection;

namespace CSharpScript;

public sealed class ScriptAsyncActionMethod
{
    private readonly CompiledScript _script;
    private readonly Func<Task> _method;

    internal ScriptAsyncActionMethod(CompiledScript script, MethodInfo method)
    {
        _script = script;
        _method = (Func<Task>)method.CreateDelegate(typeof(Func<Task>));
    }

    public Task InvokeAsync()
    {
        _script.ThrowIfDisposed();
        return _method();
    }
}

public sealed class ScriptAsyncActionMethod<T1>
{
    private readonly CompiledScript _script;
    private readonly Func<T1, Task> _method;

    internal ScriptAsyncActionMethod(CompiledScript script, MethodInfo method)
    {
        _script = script;
        _method = (Func<T1, Task>)method.CreateDelegate(typeof(Func<T1, Task>));
    }

    public Task InvokeAsync(T1 arg1)
    {
        _script.ThrowIfDisposed();
        return _method(arg1);
    }
}

public sealed class ScriptAsyncActionMethod<T1, T2>
{
    private readonly CompiledScript _script;
    private readonly Func<T1, T2, Task> _method;

    internal ScriptAsyncActionMethod(CompiledScript script, MethodInfo method)
    {
        _script = script;
        _method = (Func<T1, T2, Task>)method.CreateDelegate(typeof(Func<T1, T2, Task>));
    }

    public Task InvokeAsync(T1 arg1, T2 arg2)
    {
        _script.ThrowIfDisposed();
        return _method(arg1, arg2);
    }
}

public sealed class ScriptAsyncActionMethod<T1, T2, T3>
{
    private readonly CompiledScript _script;
    private readonly Func<T1, T2, T3, Task> _method;

    internal ScriptAsyncActionMethod(CompiledScript script, MethodInfo method)
    {
        _script = script;
        _method = (Func<T1, T2, T3, Task>)method.CreateDelegate(typeof(Func<T1, T2, T3, Task>));
    }

    public Task InvokeAsync(T1 arg1, T2 arg2, T3 arg3)
    {
        _script.ThrowIfDisposed();
        return _method(arg1, arg2, arg3);
    }
}

public sealed class ScriptAsyncActionMethod<T1, T2, T3, T4>
{
    private readonly CompiledScript _script;
    private readonly Func<T1, T2, T3, T4, Task> _method;

    internal ScriptAsyncActionMethod(CompiledScript script, MethodInfo method)
    {
        _script = script;
        _method = (Func<T1, T2, T3, T4, Task>)method.CreateDelegate(typeof(Func<T1, T2, T3, T4, Task>));
    }

    public Task InvokeAsync(T1 arg1, T2 arg2, T3 arg3, T4 arg4)
    {
        _script.ThrowIfDisposed();
        return _method(arg1, arg2, arg3, arg4);
    }
}

public sealed class ScriptAsyncActionMethod<T1, T2, T3, T4, T5>
{
    private readonly CompiledScript _script;
    private readonly Func<T1, T2, T3, T4, T5, Task> _method;

    internal ScriptAsyncActionMethod(CompiledScript script, MethodInfo method)
    {
        _script = script;
        _method = (Func<T1, T2, T3, T4, T5, Task>)method.CreateDelegate(typeof(Func<T1, T2, T3, T4, T5, Task>));
    }

    public Task InvokeAsync(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
    {
        _script.ThrowIfDisposed();
        return _method(arg1, arg2, arg3, arg4, arg5);
    }
}

public sealed class ScriptAsyncActionMethod<T1, T2, T3, T4, T5, T6>
{
    private readonly CompiledScript _script;
    private readonly Func<T1, T2, T3, T4, T5, T6, Task> _method;

    internal ScriptAsyncActionMethod(CompiledScript script, MethodInfo method)
    {
        _script = script;
        _method = (Func<T1, T2, T3, T4, T5, T6, Task>)method.CreateDelegate(typeof(Func<T1, T2, T3, T4, T5, T6, Task>));
    }

    public Task InvokeAsync(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6)
    {
        _script.ThrowIfDisposed();
        return _method(arg1, arg2, arg3, arg4, arg5, arg6);
    }
}

public sealed class ScriptAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7>
{
    private readonly CompiledScript _script;
    private readonly Func<T1, T2, T3, T4, T5, T6, T7, Task> _method;

    internal ScriptAsyncActionMethod(CompiledScript script, MethodInfo method)
    {
        _script = script;
        _method = (Func<T1, T2, T3, T4, T5, T6, T7, Task>)method.CreateDelegate(typeof(Func<T1, T2, T3, T4, T5, T6, T7, Task>));
    }

    public Task InvokeAsync(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7)
    {
        _script.ThrowIfDisposed();
        return _method(arg1, arg2, arg3, arg4, arg5, arg6, arg7);
    }
}

public sealed class ScriptAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7, T8>
{
    private readonly CompiledScript _script;
    private readonly Func<T1, T2, T3, T4, T5, T6, T7, T8, Task> _method;

    internal ScriptAsyncActionMethod(CompiledScript script, MethodInfo method)
    {
        _script = script;
        _method = (Func<T1, T2, T3, T4, T5, T6, T7, T8, Task>)method.CreateDelegate(typeof(Func<T1, T2, T3, T4, T5, T6, T7, T8, Task>));
    }

    public Task InvokeAsync(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8)
    {
        _script.ThrowIfDisposed();
        return _method(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8);
    }
}

public sealed class ScriptAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9>
{
    private readonly CompiledScript _script;
    private readonly Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, Task> _method;

    internal ScriptAsyncActionMethod(CompiledScript script, MethodInfo method)
    {
        _script = script;
        _method = (Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, Task>)method.CreateDelegate(typeof(Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, Task>));
    }

    public Task InvokeAsync(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9)
    {
        _script.ThrowIfDisposed();
        return _method(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9);
    }
}

public sealed class ScriptAsyncActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>
{
    private readonly CompiledScript _script;
    private readonly Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, Task> _method;

    internal ScriptAsyncActionMethod(CompiledScript script, MethodInfo method)
    {
        _script = script;
        _method = (Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, Task>)method.CreateDelegate(typeof(Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, Task>));
    }

    public Task InvokeAsync(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10)
    {
        _script.ThrowIfDisposed();
        return _method(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10);
    }
}

