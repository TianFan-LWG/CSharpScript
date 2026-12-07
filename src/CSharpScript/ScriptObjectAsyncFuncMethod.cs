using System.Reflection;

namespace CSharpScript;

public interface IScriptObjectAsyncFuncMethod<TResult>
{
    Task<TResult> InvokeAsync(object instance);
}

public interface IScriptObjectAsyncFuncMethod<T1, TResult>
{
    Task<TResult> InvokeAsync(object instance, T1 arg1);
}

public interface IScriptObjectAsyncFuncMethod<T1, T2, TResult>
{
    Task<TResult> InvokeAsync(object instance, T1 arg1, T2 arg2);
}

public interface IScriptObjectAsyncFuncMethod<T1, T2, T3, TResult>
{
    Task<TResult> InvokeAsync(object instance, T1 arg1, T2 arg2, T3 arg3);
}

public interface IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, TResult>
{
    Task<TResult> InvokeAsync(object instance, T1 arg1, T2 arg2, T3 arg3, T4 arg4);
}

public interface IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, TResult>
{
    Task<TResult> InvokeAsync(object instance, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5);
}

public interface IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, TResult>
{
    Task<TResult> InvokeAsync(object instance, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6);
}

public interface IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, TResult>
{
    Task<TResult> InvokeAsync(object instance, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7);
}

public interface IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, TResult>
{
    Task<TResult> InvokeAsync(object instance, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8);
}

public interface IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>
{
    Task<TResult> InvokeAsync(object instance, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9);
}

public interface IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>
{
    Task<TResult> InvokeAsync(object instance, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10);
}

public sealed class ScriptObjectOpenAsyncFuncMethod<TI, TResult> : IScriptObjectAsyncFuncMethod<TResult>
{
    private readonly Func<TI, Task<TResult>> _method;

    internal ScriptObjectOpenAsyncFuncMethod(MethodInfo method)
    {
        _method = (Func<TI, Task<TResult>>)method.CreateDelegate(typeof(Func<TI, Task<TResult>>));
    }

    public Task<TResult> InvokeAsync(object instance) => _method((TI)instance);
}

public sealed class ScriptObjectOpenAsyncFuncMethod<TI, T1, TResult> : IScriptObjectAsyncFuncMethod<T1, TResult>
{
    private readonly Func<TI, T1, Task<TResult>> _method;

    internal ScriptObjectOpenAsyncFuncMethod(MethodInfo method)
    {
        _method = (Func<TI, T1, Task<TResult>>)method.CreateDelegate(typeof(Func<TI, T1, Task<TResult>>));
    }

    public Task<TResult> InvokeAsync(object instance, T1 arg1) => _method((TI)instance, arg1);
}

public sealed class ScriptObjectOpenAsyncFuncMethod<TI, T1, T2, TResult> : IScriptObjectAsyncFuncMethod<T1, T2, TResult>
{
    private readonly Func<TI, T1, T2, Task<TResult>> _method;

    internal ScriptObjectOpenAsyncFuncMethod(MethodInfo method)
    {
        _method = (Func<TI, T1, T2, Task<TResult>>)method.CreateDelegate(typeof(Func<TI, T1, T2, Task<TResult>>));
    }

    public Task<TResult> InvokeAsync(object instance, T1 arg1, T2 arg2) => _method((TI)instance, arg1, arg2);
}

public sealed class ScriptObjectOpenAsyncFuncMethod<TI, T1, T2, T3, TResult> : IScriptObjectAsyncFuncMethod<T1, T2, T3, TResult>
{
    private readonly Func<TI, T1, T2, T3, Task<TResult>> _method;

    internal ScriptObjectOpenAsyncFuncMethod(MethodInfo method)
    {
        _method = (Func<TI, T1, T2, T3, Task<TResult>>)method.CreateDelegate(typeof(Func<TI, T1, T2, T3, Task<TResult>>));
    }

    public Task<TResult> InvokeAsync(object instance, T1 arg1, T2 arg2, T3 arg3) => _method((TI)instance, arg1, arg2, arg3);
}

public sealed class ScriptObjectOpenAsyncFuncMethod<TI, T1, T2, T3, T4, TResult> : IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, TResult>
{
    private readonly Func<TI, T1, T2, T3, T4, Task<TResult>> _method;

    internal ScriptObjectOpenAsyncFuncMethod(MethodInfo method)
    {
        _method = (Func<TI, T1, T2, T3, T4, Task<TResult>>)method.CreateDelegate(typeof(Func<TI, T1, T2, T3, T4, Task<TResult>>));
    }

    public Task<TResult> InvokeAsync(object instance, T1 arg1, T2 arg2, T3 arg3, T4 arg4) => _method((TI)instance, arg1, arg2, arg3, arg4);
}

public sealed class ScriptObjectOpenAsyncFuncMethod<TI, T1, T2, T3, T4, T5, TResult> : IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, TResult>
{
    private readonly Func<TI, T1, T2, T3, T4, T5, Task<TResult>> _method;

    internal ScriptObjectOpenAsyncFuncMethod(MethodInfo method)
    {
        _method = (Func<TI, T1, T2, T3, T4, T5, Task<TResult>>)method.CreateDelegate(typeof(Func<TI, T1, T2, T3, T4, T5, Task<TResult>>));
    }

    public Task<TResult> InvokeAsync(object instance, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5) => _method((TI)instance, arg1, arg2, arg3, arg4, arg5);
}

public sealed class ScriptObjectOpenAsyncFuncMethod<TI, T1, T2, T3, T4, T5, T6, TResult> : IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, TResult>
{
    private readonly Func<TI, T1, T2, T3, T4, T5, T6, Task<TResult>> _method;

    internal ScriptObjectOpenAsyncFuncMethod(MethodInfo method)
    {
        _method = (Func<TI, T1, T2, T3, T4, T5, T6, Task<TResult>>)method.CreateDelegate(typeof(Func<TI, T1, T2, T3, T4, T5, T6, Task<TResult>>));
    }

    public Task<TResult> InvokeAsync(object instance, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6) => _method((TI)instance, arg1, arg2, arg3, arg4, arg5, arg6);
}

public sealed class ScriptObjectOpenAsyncFuncMethod<TI, T1, T2, T3, T4, T5, T6, T7, TResult> : IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, TResult>
{
    private readonly Func<TI, T1, T2, T3, T4, T5, T6, T7, Task<TResult>> _method;

    internal ScriptObjectOpenAsyncFuncMethod(MethodInfo method)
    {
        _method = (Func<TI, T1, T2, T3, T4, T5, T6, T7, Task<TResult>>)method.CreateDelegate(typeof(Func<TI, T1, T2, T3, T4, T5, T6, T7, Task<TResult>>));
    }

    public Task<TResult> InvokeAsync(object instance, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7) => _method((TI)instance, arg1, arg2, arg3, arg4, arg5, arg6, arg7);
}

public sealed class ScriptObjectOpenAsyncFuncMethod<TI, T1, T2, T3, T4, T5, T6, T7, T8, TResult> : IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, TResult>
{
    private readonly Func<TI, T1, T2, T3, T4, T5, T6, T7, T8, Task<TResult>> _method;

    internal ScriptObjectOpenAsyncFuncMethod(MethodInfo method)
    {
        _method = (Func<TI, T1, T2, T3, T4, T5, T6, T7, T8, Task<TResult>>)method.CreateDelegate(typeof(Func<TI, T1, T2, T3, T4, T5, T6, T7, T8, Task<TResult>>));
    }

    public Task<TResult> InvokeAsync(object instance, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8) => _method((TI)instance, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8);
}

public sealed class ScriptObjectOpenAsyncFuncMethod<TI, T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult> : IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>
{
    private readonly Func<TI, T1, T2, T3, T4, T5, T6, T7, T8, T9, Task<TResult>> _method;

    internal ScriptObjectOpenAsyncFuncMethod(MethodInfo method)
    {
        _method = (Func<TI, T1, T2, T3, T4, T5, T6, T7, T8, T9, Task<TResult>>)method.CreateDelegate(typeof(Func<TI, T1, T2, T3, T4, T5, T6, T7, T8, T9, Task<TResult>>));
    }

    public Task<TResult> InvokeAsync(object instance, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9) => _method((TI)instance, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9);
}

public sealed class ScriptObjectOpenAsyncFuncMethod<TI, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult> : IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>
{
    private readonly Func<TI, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, Task<TResult>> _method;

    internal ScriptObjectOpenAsyncFuncMethod(MethodInfo method)
    {
        _method = (Func<TI, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, Task<TResult>>)method.CreateDelegate(typeof(Func<TI, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, Task<TResult>>));
    }

    public Task<TResult> InvokeAsync(object instance, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10) => _method((TI)instance, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10);
}

public sealed class ScriptObjectAsyncFuncMethod<TResult>
{
    private readonly ScriptObject _scriptObject;
    private readonly IScriptObjectAsyncFuncMethod<TResult>? _open;
    private readonly Func<Task<TResult>>? _closed;

    internal ScriptObjectAsyncFuncMethod(ScriptObject scriptObject, IScriptObjectAsyncFuncMethod<TResult> open)
    {
        _scriptObject = scriptObject;
        _open = open;
    }

    internal ScriptObjectAsyncFuncMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _closed = (Func<Task<TResult>>)method.CreateDelegate(typeof(Func<Task<TResult>>), scriptObject.Instance);
    }

    public Task<TResult> InvokeAsync()
    {
        _scriptObject.Script.ThrowIfDisposed();
        return _open is not null ? _open.InvokeAsync(_scriptObject.Instance) : _closed!();
    }
}

public sealed class ScriptObjectAsyncFuncMethod<T1, TResult>
{
    private readonly ScriptObject _scriptObject;
    private readonly IScriptObjectAsyncFuncMethod<T1, TResult>? _open;
    private readonly Func<T1, Task<TResult>>? _closed;

    internal ScriptObjectAsyncFuncMethod(ScriptObject scriptObject, IScriptObjectAsyncFuncMethod<T1, TResult> open)
    {
        _scriptObject = scriptObject;
        _open = open;
    }

    internal ScriptObjectAsyncFuncMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _closed = (Func<T1, Task<TResult>>)method.CreateDelegate(typeof(Func<T1, Task<TResult>>), scriptObject.Instance);
    }

    public Task<TResult> InvokeAsync(T1 arg1)
    {
        _scriptObject.Script.ThrowIfDisposed();
        return _open is not null ? _open.InvokeAsync(_scriptObject.Instance, arg1) : _closed!(arg1);
    }
}

public sealed class ScriptObjectAsyncFuncMethod<T1, T2, TResult>
{
    private readonly ScriptObject _scriptObject;
    private readonly IScriptObjectAsyncFuncMethod<T1, T2, TResult>? _open;
    private readonly Func<T1, T2, Task<TResult>>? _closed;

    internal ScriptObjectAsyncFuncMethod(ScriptObject scriptObject, IScriptObjectAsyncFuncMethod<T1, T2, TResult> open)
    {
        _scriptObject = scriptObject;
        _open = open;
    }

    internal ScriptObjectAsyncFuncMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _closed = (Func<T1, T2, Task<TResult>>)method.CreateDelegate(typeof(Func<T1, T2, Task<TResult>>), scriptObject.Instance);
    }

    public Task<TResult> InvokeAsync(T1 arg1, T2 arg2)
    {
        _scriptObject.Script.ThrowIfDisposed();
        return _open is not null ? _open.InvokeAsync(_scriptObject.Instance, arg1, arg2) : _closed!(arg1, arg2);
    }
}

public sealed class ScriptObjectAsyncFuncMethod<T1, T2, T3, TResult>
{
    private readonly ScriptObject _scriptObject;
    private readonly IScriptObjectAsyncFuncMethod<T1, T2, T3, TResult>? _open;
    private readonly Func<T1, T2, T3, Task<TResult>>? _closed;

    internal ScriptObjectAsyncFuncMethod(ScriptObject scriptObject, IScriptObjectAsyncFuncMethod<T1, T2, T3, TResult> open)
    {
        _scriptObject = scriptObject;
        _open = open;
    }

    internal ScriptObjectAsyncFuncMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _closed = (Func<T1, T2, T3, Task<TResult>>)method.CreateDelegate(typeof(Func<T1, T2, T3, Task<TResult>>), scriptObject.Instance);
    }

    public Task<TResult> InvokeAsync(T1 arg1, T2 arg2, T3 arg3)
    {
        _scriptObject.Script.ThrowIfDisposed();
        return _open is not null ? _open.InvokeAsync(_scriptObject.Instance, arg1, arg2, arg3) : _closed!(arg1, arg2, arg3);
    }
}

public sealed class ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, TResult>
{
    private readonly ScriptObject _scriptObject;
    private readonly IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, TResult>? _open;
    private readonly Func<T1, T2, T3, T4, Task<TResult>>? _closed;

    internal ScriptObjectAsyncFuncMethod(ScriptObject scriptObject, IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, TResult> open)
    {
        _scriptObject = scriptObject;
        _open = open;
    }

    internal ScriptObjectAsyncFuncMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _closed = (Func<T1, T2, T3, T4, Task<TResult>>)method.CreateDelegate(typeof(Func<T1, T2, T3, T4, Task<TResult>>), scriptObject.Instance);
    }

    public Task<TResult> InvokeAsync(T1 arg1, T2 arg2, T3 arg3, T4 arg4)
    {
        _scriptObject.Script.ThrowIfDisposed();
        return _open is not null ? _open.InvokeAsync(_scriptObject.Instance, arg1, arg2, arg3, arg4) : _closed!(arg1, arg2, arg3, arg4);
    }
}

public sealed class ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, TResult>
{
    private readonly ScriptObject _scriptObject;
    private readonly IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, TResult>? _open;
    private readonly Func<T1, T2, T3, T4, T5, Task<TResult>>? _closed;

    internal ScriptObjectAsyncFuncMethod(ScriptObject scriptObject, IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, TResult> open)
    {
        _scriptObject = scriptObject;
        _open = open;
    }

    internal ScriptObjectAsyncFuncMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _closed = (Func<T1, T2, T3, T4, T5, Task<TResult>>)method.CreateDelegate(typeof(Func<T1, T2, T3, T4, T5, Task<TResult>>), scriptObject.Instance);
    }

    public Task<TResult> InvokeAsync(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
    {
        _scriptObject.Script.ThrowIfDisposed();
        return _open is not null ? _open.InvokeAsync(_scriptObject.Instance, arg1, arg2, arg3, arg4, arg5) : _closed!(arg1, arg2, arg3, arg4, arg5);
    }
}

public sealed class ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, TResult>
{
    private readonly ScriptObject _scriptObject;
    private readonly IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, TResult>? _open;
    private readonly Func<T1, T2, T3, T4, T5, T6, Task<TResult>>? _closed;

    internal ScriptObjectAsyncFuncMethod(ScriptObject scriptObject, IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, TResult> open)
    {
        _scriptObject = scriptObject;
        _open = open;
    }

    internal ScriptObjectAsyncFuncMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _closed = (Func<T1, T2, T3, T4, T5, T6, Task<TResult>>)method.CreateDelegate(typeof(Func<T1, T2, T3, T4, T5, T6, Task<TResult>>), scriptObject.Instance);
    }

    public Task<TResult> InvokeAsync(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6)
    {
        _scriptObject.Script.ThrowIfDisposed();
        if (_open is not null)
        {
            return _open.InvokeAsync(_scriptObject.Instance, arg1, arg2, arg3, arg4, arg5, arg6);
        }
        else
        {
            return _closed!(arg1, arg2, arg3, arg4, arg5, arg6);
        }
    }
}

public sealed class ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, TResult>
{
    private readonly ScriptObject _scriptObject;
    private readonly IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, TResult>? _open;
    private readonly Func<T1, T2, T3, T4, T5, T6, T7, Task<TResult>>? _closed;

    internal ScriptObjectAsyncFuncMethod(ScriptObject scriptObject, IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, TResult> open)
    {
        _scriptObject = scriptObject;
        _open = open;
    }

    internal ScriptObjectAsyncFuncMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _closed = (Func<T1, T2, T3, T4, T5, T6, T7, Task<TResult>>)method.CreateDelegate(typeof(Func<T1, T2, T3, T4, T5, T6, T7, Task<TResult>>), scriptObject.Instance);
    }

    public Task<TResult> InvokeAsync(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7)
    {
        _scriptObject.Script.ThrowIfDisposed();
        if (_open is not null)
        {
            return _open.InvokeAsync(_scriptObject.Instance, arg1, arg2, arg3, arg4, arg5, arg6, arg7);
        }
        else
        {
            return _closed!(arg1, arg2, arg3, arg4, arg5, arg6, arg7);
        }
    }
}

public sealed class ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, TResult>
{
    private readonly ScriptObject _scriptObject;
    private readonly IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, TResult>? _open;
    private readonly Func<T1, T2, T3, T4, T5, T6, T7, T8, Task<TResult>>? _closed;

    internal ScriptObjectAsyncFuncMethod(ScriptObject scriptObject, IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, TResult> open)
    {
        _scriptObject = scriptObject;
        _open = open;
    }

    internal ScriptObjectAsyncFuncMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _closed = (Func<T1, T2, T3, T4, T5, T6, T7, T8, Task<TResult>>)method.CreateDelegate(typeof(Func<T1, T2, T3, T4, T5, T6, T7, T8, Task<TResult>>), scriptObject.Instance);
    }

    public Task<TResult> InvokeAsync(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8)
    {
        _scriptObject.Script.ThrowIfDisposed();
        if (_open is not null)
        {
            return _open.InvokeAsync(_scriptObject.Instance, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8);
        }
        else
        {
            return _closed!(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8);
        }
    }
}

public sealed class ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>
{
    private readonly ScriptObject _scriptObject;
    private readonly IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>? _open;
    private readonly Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, Task<TResult>>? _closed;

    internal ScriptObjectAsyncFuncMethod(ScriptObject scriptObject, IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult> open)
    {
        _scriptObject = scriptObject;
        _open = open;
    }

    internal ScriptObjectAsyncFuncMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _closed = (Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, Task<TResult>>)method.CreateDelegate(typeof(Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, Task<TResult>>), scriptObject.Instance);
    }

    public Task<TResult> InvokeAsync(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9)
    {
        _scriptObject.Script.ThrowIfDisposed();
        if (_open is not null)
        {
            return _open.InvokeAsync(_scriptObject.Instance, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9);
        }
        else
        {
            return _closed!(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9);
        }
    }
}

public sealed class ScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>
{
    private readonly ScriptObject _scriptObject;
    private readonly IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>? _open;
    private readonly Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, Task<TResult>>? _closed;

    internal ScriptObjectAsyncFuncMethod(ScriptObject scriptObject, IScriptObjectAsyncFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult> open)
    {
        _scriptObject = scriptObject;
        _open = open;
    }

    internal ScriptObjectAsyncFuncMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _closed = (Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, Task<TResult>>)method.CreateDelegate(typeof(Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, Task<TResult>>), scriptObject.Instance);
    }

    public Task<TResult> InvokeAsync(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10)
    {
        _scriptObject.Script.ThrowIfDisposed();
        if (_open is not null)
        {
            return _open.InvokeAsync(_scriptObject.Instance, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10);
        }
        else
        {
            return _closed!(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10);
        }
    }
}

