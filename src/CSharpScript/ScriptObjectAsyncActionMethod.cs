using System.Reflection;

namespace CSharpScript;

public interface IScriptObjectAsyncActionMethod
{
    Task InvokeAsync(object instance);
}

public interface IScriptObjectAsyncActionMethod<T1>
{
    Task InvokeAsync(object instance, T1 arg1);
}

public interface IScriptObjectAsyncActionMethod<T1, T2>
{
    Task InvokeAsync(object instance, T1 arg1, T2 arg2);
}

public interface IScriptObjectAsyncActionMethod<T1, T2, T3>
{
    Task InvokeAsync(object instance, T1 arg1, T2 arg2, T3 arg3);
}

public interface IScriptObjectAsyncActionMethod<T1, T2, T3, T4>
{
    Task InvokeAsync(object instance, T1 arg1, T2 arg2, T3 arg3, T4 arg4);
}

public interface IScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5>
{
    Task InvokeAsync(object instance, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5);
}

public sealed class ScriptObjectOpenAsyncActionMethod<TI> : IScriptObjectAsyncActionMethod
{
    private readonly Func<TI, Task> _method;

    internal ScriptObjectOpenAsyncActionMethod(MethodInfo method)
    {
        _method = (Func<TI, Task>)method.CreateDelegate(TypesHelper.FuncType(typeof(Task), typeof(TI)));
    }

    public Task InvokeAsync(object instance) => _method((TI)instance);
}

public sealed class ScriptObjectOpenAsyncActionMethod<TI, T1> : IScriptObjectAsyncActionMethod<T1>
{
    private readonly Func<TI, T1, Task> _method;

    internal ScriptObjectOpenAsyncActionMethod(MethodInfo method)
    {
        _method = (Func<TI, T1, Task>)method.CreateDelegate(TypesHelper.FuncType(typeof(Task), typeof(TI), typeof(T1)));
    }

    public Task InvokeAsync(object instance, T1 arg1) => _method((TI)instance, arg1);
}

public sealed class ScriptObjectOpenAsyncActionMethod<TI, T1, T2> : IScriptObjectAsyncActionMethod<T1, T2>
{
    private readonly Func<TI, T1, T2, Task> _method;

    internal ScriptObjectOpenAsyncActionMethod(MethodInfo method)
    {
        _method = (Func<TI, T1, T2, Task>)method.CreateDelegate(TypesHelper.FuncType(typeof(Task), typeof(TI), typeof(T1), typeof(T2)));
    }

    public Task InvokeAsync(object instance, T1 arg1, T2 arg2) => _method((TI)instance, arg1, arg2);
}

public sealed class ScriptObjectOpenAsyncActionMethod<TI, T1, T2, T3> : IScriptObjectAsyncActionMethod<T1, T2, T3>
{
    private readonly Func<TI, T1, T2, T3, Task> _method;

    internal ScriptObjectOpenAsyncActionMethod(MethodInfo method)
    {
        _method = (Func<TI, T1, T2, T3, Task>)method.CreateDelegate(TypesHelper.FuncType(typeof(Task), typeof(TI), typeof(T1), typeof(T2), typeof(T3)));
    }

    public Task InvokeAsync(object instance, T1 arg1, T2 arg2, T3 arg3) => _method((TI)instance, arg1, arg2, arg3);
}

public sealed class ScriptObjectOpenAsyncActionMethod<TI, T1, T2, T3, T4> : IScriptObjectAsyncActionMethod<T1, T2, T3, T4>
{
    private readonly Func<TI, T1, T2, T3, T4, Task> _method;

    internal ScriptObjectOpenAsyncActionMethod(MethodInfo method)
    {
        _method = (Func<TI, T1, T2, T3, T4, Task>)method.CreateDelegate(TypesHelper.FuncType(typeof(Task), typeof(TI), typeof(T1), typeof(T2), typeof(T3), typeof(T4)));
    }

    public Task InvokeAsync(object instance, T1 arg1, T2 arg2, T3 arg3, T4 arg4) => _method((TI)instance, arg1, arg2, arg3, arg4);
}

public sealed class ScriptObjectOpenAsyncActionMethod<TI, T1, T2, T3, T4, T5> : IScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5>
{
    private readonly Func<TI, T1, T2, T3, T4, T5, Task> _method;

    internal ScriptObjectOpenAsyncActionMethod(MethodInfo method)
    {
        _method = (Func<TI, T1, T2, T3, T4, T5, Task>)method.CreateDelegate(TypesHelper.FuncType(typeof(Task), typeof(TI), typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5)));
    }

    public Task InvokeAsync(object instance, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5) => _method((TI)instance, arg1, arg2, arg3, arg4, arg5);
}

public sealed class ScriptObjectAsyncActionMethod
{
    private readonly ScriptObject _scriptObject;
    private readonly IScriptObjectAsyncActionMethod? _open;
    private readonly Func<Task>? _closed;

    internal ScriptObjectAsyncActionMethod(ScriptObject scriptObject, IScriptObjectAsyncActionMethod open)
    {
        _scriptObject = scriptObject;
        _open = open;
    }

    internal ScriptObjectAsyncActionMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _closed = (Func<Task>)method.CreateDelegate(TypesHelper.FuncType(typeof(Task)), scriptObject.Instance);
    }

    public Task InvokeAsync()
    {
        _scriptObject.Script.ThrowIfDisposed();
        return _open is not null ? _open.InvokeAsync(_scriptObject.Instance) : _closed!();
    }
}

public sealed class ScriptObjectAsyncActionMethod<T1>
{
    private readonly ScriptObject _scriptObject;
    private readonly IScriptObjectAsyncActionMethod<T1>? _open;
    private readonly Func<T1, Task>? _closed;

    internal ScriptObjectAsyncActionMethod(ScriptObject scriptObject, IScriptObjectAsyncActionMethod<T1> open)
    {
        _scriptObject = scriptObject;
        _open = open;
    }

    internal ScriptObjectAsyncActionMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _closed = (Func<T1, Task>)method.CreateDelegate(TypesHelper.FuncType(typeof(Task), typeof(T1)), scriptObject.Instance);
    }

    public Task InvokeAsync(T1 arg1)
    {
        _scriptObject.Script.ThrowIfDisposed();
        return _open is not null ? _open.InvokeAsync(_scriptObject.Instance, arg1) : _closed!(arg1);
    }
}

public sealed class ScriptObjectAsyncActionMethod<T1, T2>
{
    private readonly ScriptObject _scriptObject;
    private readonly IScriptObjectAsyncActionMethod<T1, T2>? _open;
    private readonly Func<T1, T2, Task>? _closed;

    internal ScriptObjectAsyncActionMethod(ScriptObject scriptObject, IScriptObjectAsyncActionMethod<T1, T2> open)
    {
        _scriptObject = scriptObject;
        _open = open;
    }

    internal ScriptObjectAsyncActionMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _closed = (Func<T1, T2, Task>)method.CreateDelegate(TypesHelper.FuncType(typeof(Task), typeof(T1), typeof(T2)), scriptObject.Instance);
    }

    public Task InvokeAsync(T1 arg1, T2 arg2)
    {
        _scriptObject.Script.ThrowIfDisposed();
        return _open is not null ? _open.InvokeAsync(_scriptObject.Instance, arg1, arg2) : _closed!(arg1, arg2);
    }
}

public sealed class ScriptObjectAsyncActionMethod<T1, T2, T3>
{
    private readonly ScriptObject _scriptObject;
    private readonly IScriptObjectAsyncActionMethod<T1, T2, T3>? _open;
    private readonly Func<T1, T2, T3, Task>? _closed;

    internal ScriptObjectAsyncActionMethod(ScriptObject scriptObject, IScriptObjectAsyncActionMethod<T1, T2, T3> open)
    {
        _scriptObject = scriptObject;
        _open = open;
    }

    internal ScriptObjectAsyncActionMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _closed = (Func<T1, T2, T3, Task>)method.CreateDelegate(TypesHelper.FuncType(typeof(Task), typeof(T1), typeof(T2), typeof(T3)), scriptObject.Instance);
    }

    public Task InvokeAsync(T1 arg1, T2 arg2, T3 arg3)
    {
        _scriptObject.Script.ThrowIfDisposed();
        return _open is not null ? _open.InvokeAsync(_scriptObject.Instance, arg1, arg2, arg3) : _closed!(arg1, arg2, arg3);
    }
}

public sealed class ScriptObjectAsyncActionMethod<T1, T2, T3, T4>
{
    private readonly ScriptObject _scriptObject;
    private readonly IScriptObjectAsyncActionMethod<T1, T2, T3, T4>? _open;
    private readonly Func<T1, T2, T3, T4, Task>? _closed;

    internal ScriptObjectAsyncActionMethod(ScriptObject scriptObject, IScriptObjectAsyncActionMethod<T1, T2, T3, T4> open)
    {
        _scriptObject = scriptObject;
        _open = open;
    }

    internal ScriptObjectAsyncActionMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _closed = (Func<T1, T2, T3, T4, Task>)method.CreateDelegate(TypesHelper.FuncType(typeof(Task), typeof(T1), typeof(T2), typeof(T3), typeof(T4)), scriptObject.Instance);
    }

    public Task InvokeAsync(T1 arg1, T2 arg2, T3 arg3, T4 arg4)
    {
        _scriptObject.Script.ThrowIfDisposed();
        return _open is not null ? _open.InvokeAsync(_scriptObject.Instance, arg1, arg2, arg3, arg4) : _closed!(arg1, arg2, arg3, arg4);
    }
}

public sealed class ScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5>
{
    private readonly ScriptObject _scriptObject;
    private readonly IScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5>? _open;
    private readonly Func<T1, T2, T3, T4, T5, Task>? _closed;

    internal ScriptObjectAsyncActionMethod(ScriptObject scriptObject, IScriptObjectAsyncActionMethod<T1, T2, T3, T4, T5> open)
    {
        _scriptObject = scriptObject;
        _open = open;
    }

    internal ScriptObjectAsyncActionMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _closed = (Func<T1, T2, T3, T4, T5, Task>)method.CreateDelegate(TypesHelper.FuncType(typeof(Task), typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5)), scriptObject.Instance);
    }

    public Task InvokeAsync(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
    {
        _scriptObject.Script.ThrowIfDisposed();
        return _open is not null ? _open.InvokeAsync(_scriptObject.Instance, arg1, arg2, arg3, arg4, arg5) : _closed!(arg1, arg2, arg3, arg4, arg5);
    }
}
