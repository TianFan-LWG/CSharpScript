using System.Reflection;

namespace CSharpScript;

public sealed class ScriptAsyncActionMethod
{
    private readonly CompiledScript _script;
    private readonly Func<Task> _method;

    internal ScriptAsyncActionMethod(CompiledScript script, MethodInfo method)
    {
        _script = script;
        _method = (Func<Task>)method.CreateDelegate(TypesHelper.FuncType(typeof(Task)));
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
        _method = (Func<T1, Task>)method.CreateDelegate(TypesHelper.FuncType(typeof(Task), typeof(T1)));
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
        _method = (Func<T1, T2, Task>)method.CreateDelegate(TypesHelper.FuncType(typeof(Task), typeof(T1), typeof(T2)));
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
        _method = (Func<T1, T2, T3, Task>)method.CreateDelegate(TypesHelper.FuncType(typeof(Task), typeof(T1), typeof(T2), typeof(T3)));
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
        _method = (Func<T1, T2, T3, T4, Task>)method.CreateDelegate(TypesHelper.FuncType(typeof(Task), typeof(T1), typeof(T2), typeof(T3), typeof(T4)));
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
        _method = (Func<T1, T2, T3, T4, T5, Task>)method.CreateDelegate(TypesHelper.FuncType(typeof(Task), typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5)));
    }

    public Task InvokeAsync(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
    {
        _script.ThrowIfDisposed();
        return _method(arg1, arg2, arg3, arg4, arg5);
    }
}

