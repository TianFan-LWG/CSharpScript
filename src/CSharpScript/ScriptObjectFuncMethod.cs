using System.Reflection;

namespace CSharpScript;

public interface IScriptObjectFuncMethod<TResult>
{
    TResult Invoke(object instance);
}

public interface IScriptObjectFuncMethod<T1, TResult>
{
    TResult Invoke(object instance, T1 arg1);
}

public interface IScriptObjectFuncMethod<T1, T2, TResult>
{
    TResult Invoke(object instance, T1 arg1, T2 arg2);
}

public interface IScriptObjectFuncMethod<T1, T2, T3, TResult>
{
    TResult Invoke(object instance, T1 arg1, T2 arg2, T3 arg3);
}

public interface IScriptObjectFuncMethod<T1, T2, T3, T4, TResult>
{
    TResult Invoke(object instance, T1 arg1, T2 arg2, T3 arg3, T4 arg4);
}

public interface IScriptObjectFuncMethod<T1, T2, T3, T4, T5, TResult>
{
    TResult Invoke(object instance, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5);
}

public interface IScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, TResult>
{
    TResult Invoke(object instance, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6);
}

public interface IScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, TResult>
{
    TResult Invoke(object instance, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7);
}

public interface IScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, TResult>
{
    TResult Invoke(object instance, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8);
}

public interface IScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>
{
    TResult Invoke(object instance, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9);
}

public interface IScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>
{
    TResult Invoke(object instance, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10);
}

public sealed class ScriptObjectOpenFuncMethod<TI, TResult> : IScriptObjectFuncMethod<TResult>
{
    private readonly Func<TI, TResult> _method;

    internal ScriptObjectOpenFuncMethod(MethodInfo method)
    {
        _method = (Func<TI, TResult>)method.CreateDelegate(typeof(Func<TI, TResult>));
    }

    public TResult Invoke(object instance) => _method((TI)instance);
}

public sealed class ScriptObjectOpenFuncMethod<TI, T1, TResult> : IScriptObjectFuncMethod<T1, TResult>
{
    private readonly Func<TI, T1, TResult> _method;

    internal ScriptObjectOpenFuncMethod(MethodInfo method)
    {
        _method = (Func<TI, T1, TResult>)method.CreateDelegate(typeof(Func<TI, T1, TResult>));
    }

    public TResult Invoke(object instance, T1 arg1) => _method((TI)instance, arg1);
}

public sealed class ScriptObjectOpenFuncMethod<TI, T1, T2, TResult> : IScriptObjectFuncMethod<T1, T2, TResult>
{
    private readonly Func<TI, T1, T2, TResult> _method;

    internal ScriptObjectOpenFuncMethod(MethodInfo method)
    {
        _method = (Func<TI, T1, T2, TResult>)method.CreateDelegate(typeof(Func<TI, T1, T2, TResult>));
    }

    public TResult Invoke(object instance, T1 arg1, T2 arg2) => _method((TI)instance, arg1, arg2);
}

public sealed class ScriptObjectOpenFuncMethod<TI, T1, T2, T3, TResult> : IScriptObjectFuncMethod<T1, T2, T3, TResult>
{
    private readonly Func<TI, T1, T2, T3, TResult> _method;

    internal ScriptObjectOpenFuncMethod(MethodInfo method)
    {
        _method = (Func<TI, T1, T2, T3, TResult>)method.CreateDelegate(typeof(Func<TI, T1, T2, T3, TResult>));
    }

    public TResult Invoke(object instance, T1 arg1, T2 arg2, T3 arg3) => _method((TI)instance, arg1, arg2, arg3);
}

public sealed class ScriptObjectOpenFuncMethod<TI, T1, T2, T3, T4, TResult> : IScriptObjectFuncMethod<T1, T2, T3, T4, TResult>
{
    private readonly Func<TI, T1, T2, T3, T4, TResult> _method;

    internal ScriptObjectOpenFuncMethod(MethodInfo method)
    {
        _method = (Func<TI, T1, T2, T3, T4, TResult>)method.CreateDelegate(typeof(Func<TI, T1, T2, T3, T4, TResult>));
    }

    public TResult Invoke(object instance, T1 arg1, T2 arg2, T3 arg3, T4 arg4) => _method((TI)instance, arg1, arg2, arg3, arg4);
}

public sealed class ScriptObjectOpenFuncMethod<TI, T1, T2, T3, T4, T5, TResult> : IScriptObjectFuncMethod<T1, T2, T3, T4, T5, TResult>
{
    private readonly Func<TI, T1, T2, T3, T4, T5, TResult> _method;

    internal ScriptObjectOpenFuncMethod(MethodInfo method)
    {
        _method = (Func<TI, T1, T2, T3, T4, T5, TResult>)method.CreateDelegate(typeof(Func<TI, T1, T2, T3, T4, T5, TResult>));
    }

    public TResult Invoke(object instance, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5) => _method((TI)instance, arg1, arg2, arg3, arg4, arg5);
}

public sealed class ScriptObjectOpenFuncMethod<TI, T1, T2, T3, T4, T5, T6, TResult> : IScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, TResult>
{
    private readonly Func<TI, T1, T2, T3, T4, T5, T6, TResult> _method;

    internal ScriptObjectOpenFuncMethod(MethodInfo method)
    {
        _method = (Func<TI, T1, T2, T3, T4, T5, T6, TResult>)method.CreateDelegate(typeof(Func<TI, T1, T2, T3, T4, T5, T6, TResult>));
    }

    public TResult Invoke(object instance, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6) => _method((TI)instance, arg1, arg2, arg3, arg4, arg5, arg6);
}

public sealed class ScriptObjectOpenFuncMethod<TI, T1, T2, T3, T4, T5, T6, T7, TResult> : IScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, TResult>
{
    private readonly Func<TI, T1, T2, T3, T4, T5, T6, T7, TResult> _method;

    internal ScriptObjectOpenFuncMethod(MethodInfo method)
    {
        _method = (Func<TI, T1, T2, T3, T4, T5, T6, T7, TResult>)method.CreateDelegate(typeof(Func<TI, T1, T2, T3, T4, T5, T6, T7, TResult>));
    }

    public TResult Invoke(object instance, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7) => _method((TI)instance, arg1, arg2, arg3, arg4, arg5, arg6, arg7);
}

public sealed class ScriptObjectOpenFuncMethod<TI, T1, T2, T3, T4, T5, T6, T7, T8, TResult> : IScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, TResult>
{
    private readonly Func<TI, T1, T2, T3, T4, T5, T6, T7, T8, TResult> _method;

    internal ScriptObjectOpenFuncMethod(MethodInfo method)
    {
        _method = (Func<TI, T1, T2, T3, T4, T5, T6, T7, T8, TResult>)method.CreateDelegate(typeof(Func<TI, T1, T2, T3, T4, T5, T6, T7, T8, TResult>));
    }

    public TResult Invoke(object instance, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8) => _method((TI)instance, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8);
}

public sealed class ScriptObjectOpenFuncMethod<TI, T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult> : IScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>
{
    private readonly Func<TI, T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult> _method;

    internal ScriptObjectOpenFuncMethod(MethodInfo method)
    {
        _method = (Func<TI, T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>)method.CreateDelegate(typeof(Func<TI, T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>));
    }

    public TResult Invoke(object instance, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9) => _method((TI)instance, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9);
}

public sealed class ScriptObjectOpenFuncMethod<TI, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult> : IScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>
{
    private readonly Func<TI, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult> _method;

    internal ScriptObjectOpenFuncMethod(MethodInfo method)
    {
        _method = (Func<TI, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>)method.CreateDelegate(typeof(Func<TI, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>));
    }

    public TResult Invoke(object instance, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10) => _method((TI)instance, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10);
}

public sealed class ScriptObjectFuncMethod<TResult>
{
    private readonly ScriptObject _scriptObject;
    private readonly IScriptObjectFuncMethod<TResult>? _open;
    private readonly Func<TResult>? _closed;

    internal ScriptObjectFuncMethod(ScriptObject scriptObject, IScriptObjectFuncMethod<TResult> open)
    {
        _scriptObject = scriptObject;
        _open = open;
    }

    internal ScriptObjectFuncMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _closed = (Func<TResult>)method.CreateDelegate(typeof(Func<TResult>), scriptObject.Instance);
    }

    public TResult Invoke()
    {
        _scriptObject.Script.ThrowIfDisposed();
        return _open is not null ? _open.Invoke(_scriptObject.Instance) : _closed!();
    }
}

public sealed class ScriptObjectFuncMethod<T1, TResult>
{
    private readonly ScriptObject _scriptObject;
    private readonly IScriptObjectFuncMethod<T1, TResult>? _open;
    private readonly Func<T1, TResult>? _closed;

    internal ScriptObjectFuncMethod(ScriptObject scriptObject, IScriptObjectFuncMethod<T1, TResult> open)
    {
        _scriptObject = scriptObject;
        _open = open;
    }

    internal ScriptObjectFuncMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _closed = (Func<T1, TResult>)method.CreateDelegate(typeof(Func<T1, TResult>), scriptObject.Instance);
    }

    public TResult Invoke(T1 arg1)
    {
        _scriptObject.Script.ThrowIfDisposed();
        return _open is not null ? _open.Invoke(_scriptObject.Instance, arg1) : _closed!(arg1);
    }
}

public sealed class ScriptObjectFuncMethod<T1, T2, TResult>
{
    private readonly ScriptObject _scriptObject;
    private readonly IScriptObjectFuncMethod<T1, T2, TResult>? _open;
    private readonly Func<T1, T2, TResult>? _closed;

    internal ScriptObjectFuncMethod(ScriptObject scriptObject, IScriptObjectFuncMethod<T1, T2, TResult> open)
    {
        _scriptObject = scriptObject;
        _open = open;
    }

    internal ScriptObjectFuncMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _closed = (Func<T1, T2, TResult>)method.CreateDelegate(typeof(Func<T1, T2, TResult>), scriptObject.Instance);
    }

    public TResult Invoke(T1 arg1, T2 arg2)
    {
        _scriptObject.Script.ThrowIfDisposed();
        return _open is not null ? _open.Invoke(_scriptObject.Instance, arg1, arg2) : _closed!(arg1, arg2);
    }
}

public sealed class ScriptObjectFuncMethod<T1, T2, T3, TResult>
{
    private readonly ScriptObject _scriptObject;
    private readonly IScriptObjectFuncMethod<T1, T2, T3, TResult>? _open;
    private readonly Func<T1, T2, T3, TResult>? _closed;

    internal ScriptObjectFuncMethod(ScriptObject scriptObject, IScriptObjectFuncMethod<T1, T2, T3, TResult> open)
    {
        _scriptObject = scriptObject;
        _open = open;
    }

    internal ScriptObjectFuncMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _closed = (Func<T1, T2, T3, TResult>)method.CreateDelegate(typeof(Func<T1, T2, T3, TResult>), scriptObject.Instance);
    }

    public TResult Invoke(T1 arg1, T2 arg2, T3 arg3)
    {
        _scriptObject.Script.ThrowIfDisposed();
        return _open is not null ? _open.Invoke(_scriptObject.Instance, arg1, arg2, arg3) : _closed!(arg1, arg2, arg3);
    }
}

public sealed class ScriptObjectFuncMethod<T1, T2, T3, T4, TResult>
{
    private readonly ScriptObject _scriptObject;
    private readonly IScriptObjectFuncMethod<T1, T2, T3, T4, TResult>? _open;
    private readonly Func<T1, T2, T3, T4, TResult>? _closed;

    internal ScriptObjectFuncMethod(ScriptObject scriptObject, IScriptObjectFuncMethod<T1, T2, T3, T4, TResult> open)
    {
        _scriptObject = scriptObject;
        _open = open;
    }

    internal ScriptObjectFuncMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _closed = (Func<T1, T2, T3, T4, TResult>)method.CreateDelegate(typeof(Func<T1, T2, T3, T4, TResult>), scriptObject.Instance);
    }

    public TResult Invoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4)
    {
        _scriptObject.Script.ThrowIfDisposed();
        return _open is not null ? _open.Invoke(_scriptObject.Instance, arg1, arg2, arg3, arg4) : _closed!(arg1, arg2, arg3, arg4);
    }
}

public sealed class ScriptObjectFuncMethod<T1, T2, T3, T4, T5, TResult>
{
    private readonly ScriptObject _scriptObject;
    private readonly IScriptObjectFuncMethod<T1, T2, T3, T4, T5, TResult>? _open;
    private readonly Func<T1, T2, T3, T4, T5, TResult>? _closed;

    internal ScriptObjectFuncMethod(ScriptObject scriptObject, IScriptObjectFuncMethod<T1, T2, T3, T4, T5, TResult> open)
    {
        _scriptObject = scriptObject;
        _open = open;
    }

    internal ScriptObjectFuncMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _closed = (Func<T1, T2, T3, T4, T5, TResult>)method.CreateDelegate(typeof(Func<T1, T2, T3, T4, T5, TResult>), scriptObject.Instance);
    }

    public TResult Invoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
    {
        _scriptObject.Script.ThrowIfDisposed();
        return _open is not null ? _open.Invoke(_scriptObject.Instance, arg1, arg2, arg3, arg4, arg5) : _closed!(arg1, arg2, arg3, arg4, arg5);
    }
}

public sealed class ScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, TResult>
{
    private readonly ScriptObject _scriptObject;
    private readonly IScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, TResult>? _open;
    private readonly Func<T1, T2, T3, T4, T5, T6, TResult>? _closed;

    internal ScriptObjectFuncMethod(ScriptObject scriptObject, IScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, TResult> open)
    {
        _scriptObject = scriptObject;
        _open = open;
    }

    internal ScriptObjectFuncMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _closed = (Func<T1, T2, T3, T4, T5, T6, TResult>)method.CreateDelegate(typeof(Func<T1, T2, T3, T4, T5, T6, TResult>), scriptObject.Instance);
    }

    public TResult Invoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6)
    {
        _scriptObject.Script.ThrowIfDisposed();
        if (_open is not null)
        {
            return _open.Invoke(_scriptObject.Instance, arg1, arg2, arg3, arg4, arg5, arg6);
        }
        else
        {
            return _closed!(arg1, arg2, arg3, arg4, arg5, arg6);
        }
    }
}

public sealed class ScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, TResult>
{
    private readonly ScriptObject _scriptObject;
    private readonly IScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, TResult>? _open;
    private readonly Func<T1, T2, T3, T4, T5, T6, T7, TResult>? _closed;

    internal ScriptObjectFuncMethod(ScriptObject scriptObject, IScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, TResult> open)
    {
        _scriptObject = scriptObject;
        _open = open;
    }

    internal ScriptObjectFuncMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _closed = (Func<T1, T2, T3, T4, T5, T6, T7, TResult>)method.CreateDelegate(typeof(Func<T1, T2, T3, T4, T5, T6, T7, TResult>), scriptObject.Instance);
    }

    public TResult Invoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7)
    {
        _scriptObject.Script.ThrowIfDisposed();
        if (_open is not null)
        {
            return _open.Invoke(_scriptObject.Instance, arg1, arg2, arg3, arg4, arg5, arg6, arg7);
        }
        else
        {
            return _closed!(arg1, arg2, arg3, arg4, arg5, arg6, arg7);
        }
    }
}

public sealed class ScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, TResult>
{
    private readonly ScriptObject _scriptObject;
    private readonly IScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, TResult>? _open;
    private readonly Func<T1, T2, T3, T4, T5, T6, T7, T8, TResult>? _closed;

    internal ScriptObjectFuncMethod(ScriptObject scriptObject, IScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, TResult> open)
    {
        _scriptObject = scriptObject;
        _open = open;
    }

    internal ScriptObjectFuncMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _closed = (Func<T1, T2, T3, T4, T5, T6, T7, T8, TResult>)method.CreateDelegate(typeof(Func<T1, T2, T3, T4, T5, T6, T7, T8, TResult>), scriptObject.Instance);
    }

    public TResult Invoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8)
    {
        _scriptObject.Script.ThrowIfDisposed();
        if (_open is not null)
        {
            return _open.Invoke(_scriptObject.Instance, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8);
        }
        else
        {
            return _closed!(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8);
        }
    }
}

public sealed class ScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>
{
    private readonly ScriptObject _scriptObject;
    private readonly IScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>? _open;
    private readonly Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>? _closed;

    internal ScriptObjectFuncMethod(ScriptObject scriptObject, IScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult> open)
    {
        _scriptObject = scriptObject;
        _open = open;
    }

    internal ScriptObjectFuncMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _closed = (Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>)method.CreateDelegate(typeof(Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>), scriptObject.Instance);
    }

    public TResult Invoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9)
    {
        _scriptObject.Script.ThrowIfDisposed();
        if (_open is not null)
        {
            return _open.Invoke(_scriptObject.Instance, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9);
        }
        else
        {
            return _closed!(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9);
        }
    }
}

public sealed class ScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>
{
    private readonly ScriptObject _scriptObject;
    private readonly IScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>? _open;
    private readonly Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>? _closed;

    internal ScriptObjectFuncMethod(ScriptObject scriptObject, IScriptObjectFuncMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult> open)
    {
        _scriptObject = scriptObject;
        _open = open;
    }

    internal ScriptObjectFuncMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _closed = (Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>)method.CreateDelegate(typeof(Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>), scriptObject.Instance);
    }

    public TResult Invoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10)
    {
        _scriptObject.Script.ThrowIfDisposed();
        if (_open is not null)
        {
            return _open.Invoke(_scriptObject.Instance, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10);
        }
        else
        {
            return _closed!(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10);
        }
    }
}

