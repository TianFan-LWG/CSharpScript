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

public sealed class ScriptObjectOpenFuncMethod<TI, TResult> : IScriptObjectFuncMethod<TResult>
{
    private readonly Func<TI, TResult> _method;

    internal ScriptObjectOpenFuncMethod(MethodInfo method)
    {
        _method = (Func<TI, TResult>)method.CreateDelegate(TypesHelper.FuncType(typeof(TResult), typeof(TI)));
    }

    public TResult Invoke(object instance) => _method((TI)instance);
}

public sealed class ScriptObjectOpenFuncMethod<TI, T1, TResult> : IScriptObjectFuncMethod<T1, TResult>
{
    private readonly Func<TI, T1, TResult> _method;

    internal ScriptObjectOpenFuncMethod(MethodInfo method)
    {
        _method = (Func<TI, T1, TResult>)method.CreateDelegate(TypesHelper.FuncType(typeof(TResult), typeof(TI), typeof(T1)));
    }

    public TResult Invoke(object instance, T1 arg1) => _method((TI)instance, arg1);
}

public sealed class ScriptObjectOpenFuncMethod<TI, T1, T2, TResult> : IScriptObjectFuncMethod<T1, T2, TResult>
{
    private readonly Func<TI, T1, T2, TResult> _method;

    internal ScriptObjectOpenFuncMethod(MethodInfo method)
    {
        _method = (Func<TI, T1, T2, TResult>)method.CreateDelegate(TypesHelper.FuncType(typeof(TResult), typeof(TI), typeof(T1), typeof(T2)));
    }

    public TResult Invoke(object instance, T1 arg1, T2 arg2) => _method((TI)instance, arg1, arg2);
}

public sealed class ScriptObjectOpenFuncMethod<TI, T1, T2, T3, TResult> : IScriptObjectFuncMethod<T1, T2, T3, TResult>
{
    private readonly Func<TI, T1, T2, T3, TResult> _method;

    internal ScriptObjectOpenFuncMethod(MethodInfo method)
    {
        _method = (Func<TI, T1, T2, T3, TResult>)method.CreateDelegate(TypesHelper.FuncType(typeof(TResult), typeof(TI), typeof(T1), typeof(T2), typeof(T3)));
    }

    public TResult Invoke(object instance, T1 arg1, T2 arg2, T3 arg3) => _method((TI)instance, arg1, arg2, arg3);
}

public sealed class ScriptObjectOpenFuncMethod<TI, T1, T2, T3, T4, TResult> : IScriptObjectFuncMethod<T1, T2, T3, T4, TResult>
{
    private readonly Func<TI, T1, T2, T3, T4, TResult> _method;

    internal ScriptObjectOpenFuncMethod(MethodInfo method)
    {
        _method = (Func<TI, T1, T2, T3, T4, TResult>)method.CreateDelegate(TypesHelper.FuncType(typeof(TResult), typeof(TI), typeof(T1), typeof(T2), typeof(T3), typeof(T4)));
    }

    public TResult Invoke(object instance, T1 arg1, T2 arg2, T3 arg3, T4 arg4) => _method((TI)instance, arg1, arg2, arg3, arg4);
}

public sealed class ScriptObjectOpenFuncMethod<TI, T1, T2, T3, T4, T5, TResult> : IScriptObjectFuncMethod<T1, T2, T3, T4, T5, TResult>
{
    private readonly Func<TI, T1, T2, T3, T4, T5, TResult> _method;

    internal ScriptObjectOpenFuncMethod(MethodInfo method)
    {
        _method = (Func<TI, T1, T2, T3, T4, T5, TResult>)method.CreateDelegate(TypesHelper.FuncType(typeof(TResult), typeof(TI), typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5)));
    }

    public TResult Invoke(object instance, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5) => _method((TI)instance, arg1, arg2, arg3, arg4, arg5);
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
        _closed = (Func<TResult>)method.CreateDelegate(TypesHelper.FuncType(typeof(TResult)), scriptObject.Instance);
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
        _closed = (Func<T1, TResult>)method.CreateDelegate(TypesHelper.FuncType(typeof(TResult), typeof(T1)), scriptObject.Instance);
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
        _closed = (Func<T1, T2, TResult>)method.CreateDelegate(TypesHelper.FuncType(typeof(TResult), typeof(T1), typeof(T2)), scriptObject.Instance);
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
        _closed = (Func<T1, T2, T3, TResult>)method.CreateDelegate(TypesHelper.FuncType(typeof(TResult), typeof(T1), typeof(T2), typeof(T3)), scriptObject.Instance);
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
        _closed = (Func<T1, T2, T3, T4, TResult>)method.CreateDelegate(TypesHelper.FuncType(typeof(TResult), typeof(T1), typeof(T2), typeof(T3), typeof(T4)), scriptObject.Instance);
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
        _closed = (Func<T1, T2, T3, T4, T5, TResult>)method.CreateDelegate(TypesHelper.FuncType(typeof(TResult), typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5)), scriptObject.Instance);
    }

    public TResult Invoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
    {
        _scriptObject.Script.ThrowIfDisposed();
        return _open is not null ? _open.Invoke(_scriptObject.Instance, arg1, arg2, arg3, arg4, arg5) : _closed!(arg1, arg2, arg3, arg4, arg5);
    }
}
