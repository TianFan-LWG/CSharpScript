using System.Reflection;

namespace CSharpScript;

public interface IScriptObjectActionMethod
{
    void Invoke(object instance);
}

public interface IScriptObjectActionMethod<T1>
{
    void Invoke(object instance, T1 arg1);
}

public interface IScriptObjectActionMethod<T1, T2>
{
    void Invoke(object instance, T1 arg1, T2 arg2);
}

public interface IScriptObjectActionMethod<T1, T2, T3>
{
    void Invoke(object instance, T1 arg1, T2 arg2, T3 arg3);
}

public interface IScriptObjectActionMethod<T1, T2, T3, T4>
{
    void Invoke(object instance, T1 arg1, T2 arg2, T3 arg3, T4 arg4);
}

public interface IScriptObjectActionMethod<T1, T2, T3, T4, T5>
{
    void Invoke(object instance, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5);
}

public sealed class ScriptObjectOpenActionMethod<TI> : IScriptObjectActionMethod
{
    private readonly Action<TI> _method;

    internal ScriptObjectOpenActionMethod(MethodInfo method)
    {
        _method = (Action<TI>)method.CreateDelegate(TypesHelper.ActionType(typeof(TI)));
    }

    public void Invoke(object instance) => _method((TI)instance);
}

public sealed class ScriptObjectOpenActionMethod<TI, T1> : IScriptObjectActionMethod<T1>
{
    private readonly Action<TI, T1> _method;

    internal ScriptObjectOpenActionMethod(MethodInfo method)
    {
        _method = (Action<TI, T1>)method.CreateDelegate(TypesHelper.ActionType(typeof(TI), typeof(T1)));
    }

    public void Invoke(object instance, T1 arg1) => _method((TI)instance, arg1);
}

public sealed class ScriptObjectOpenActionMethod<TI, T1, T2> : IScriptObjectActionMethod<T1, T2>
{
    private readonly Action<TI, T1, T2> _method;

    internal ScriptObjectOpenActionMethod(MethodInfo method)
    {
        _method = (Action<TI, T1, T2>)method.CreateDelegate(TypesHelper.ActionType(typeof(TI), typeof(T1), typeof(T2)));
    }

    public void Invoke(object instance, T1 arg1, T2 arg2) => _method((TI)instance, arg1, arg2);
}

public sealed class ScriptObjectOpenActionMethod<TI, T1, T2, T3> : IScriptObjectActionMethod<T1, T2, T3>
{
    private readonly Action<TI, T1, T2, T3> _method;

    internal ScriptObjectOpenActionMethod(MethodInfo method)
    {
        _method = (Action<TI, T1, T2, T3>)method.CreateDelegate(TypesHelper.ActionType(typeof(TI), typeof(T1), typeof(T2), typeof(T3)));
    }

    public void Invoke(object instance, T1 arg1, T2 arg2, T3 arg3) => _method((TI)instance, arg1, arg2, arg3);
}

public sealed class ScriptObjectOpenActionMethod<TI, T1, T2, T3, T4> : IScriptObjectActionMethod<T1, T2, T3, T4>
{
    private readonly Action<TI, T1, T2, T3, T4> _method;

    internal ScriptObjectOpenActionMethod(MethodInfo method)
    {
        _method = (Action<TI, T1, T2, T3, T4>)method.CreateDelegate(TypesHelper.ActionType(typeof(TI), typeof(T1), typeof(T2), typeof(T3), typeof(T4)));
    }

    public void Invoke(object instance, T1 arg1, T2 arg2, T3 arg3, T4 arg4) => _method((TI)instance, arg1, arg2, arg3, arg4);
}

public sealed class ScriptObjectOpenActionMethod<TI, T1, T2, T3, T4, T5> : IScriptObjectActionMethod<T1, T2, T3, T4, T5>
{
    private readonly Action<TI, T1, T2, T3, T4, T5> _method;

    internal ScriptObjectOpenActionMethod(MethodInfo method)
    {
        _method = (Action<TI, T1, T2, T3, T4, T5>)method.CreateDelegate(TypesHelper.ActionType(typeof(TI), typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5)));
    }

    public void Invoke(object instance, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5) => _method((TI)instance, arg1, arg2, arg3, arg4, arg5);
}

public sealed class ScriptObjectActionMethod
{
    private readonly ScriptObject _scriptObject;
    private readonly IScriptObjectActionMethod? _open;
    private readonly Action? _closed;

    internal ScriptObjectActionMethod(ScriptObject scriptObject, IScriptObjectActionMethod open)
    {
        _scriptObject = scriptObject;
        _open = open;
    }

    internal ScriptObjectActionMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _closed = (Action)method.CreateDelegate(TypesHelper.ActionType(), scriptObject.Instance);
    }

    public void Invoke()
    {
        _scriptObject.Script.ThrowIfDisposed();
        if (_open is not null)
        {
            _open.Invoke(_scriptObject.Instance);
        }
        else
        {
            _closed!();
        }
    }
}

public sealed class ScriptObjectActionMethod<T1>
{
    private readonly ScriptObject _scriptObject;
    private readonly IScriptObjectActionMethod<T1>? _open;
    private readonly Action<T1>? _closed;

    internal ScriptObjectActionMethod(ScriptObject scriptObject, IScriptObjectActionMethod<T1> open)
    {
        _scriptObject = scriptObject;
        _open = open;
    }

    internal ScriptObjectActionMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _closed = (Action<T1>)method.CreateDelegate(TypesHelper.ActionType(typeof(T1)), scriptObject.Instance);
    }

    public void Invoke(T1 arg1)
    {
        _scriptObject.Script.ThrowIfDisposed();
        if (_open is not null)
        {
            _open.Invoke(_scriptObject.Instance, arg1);
        }
        else
        {
            _closed!(arg1);
        }
    }
}

public sealed class ScriptObjectActionMethod<T1, T2>
{
    private readonly ScriptObject _scriptObject;
    private readonly IScriptObjectActionMethod<T1, T2>? _open;
    private readonly Action<T1, T2>? _closed;

    internal ScriptObjectActionMethod(ScriptObject scriptObject, IScriptObjectActionMethod<T1, T2> open)
    {
        _scriptObject = scriptObject;
        _open = open;
    }

    internal ScriptObjectActionMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _closed = (Action<T1, T2>)method.CreateDelegate(TypesHelper.ActionType(typeof(T1), typeof(T2)), scriptObject.Instance);
    }

    public void Invoke(T1 arg1, T2 arg2)
    {
        _scriptObject.Script.ThrowIfDisposed();
        if (_open is not null)
        {
            _open.Invoke(_scriptObject.Instance, arg1, arg2);
        }
        else
        {
            _closed!(arg1, arg2);
        }
    }
}

public sealed class ScriptObjectActionMethod<T1, T2, T3>
{
    private readonly ScriptObject _scriptObject;
    private readonly IScriptObjectActionMethod<T1, T2, T3>? _open;
    private readonly Action<T1, T2, T3>? _closed;

    internal ScriptObjectActionMethod(ScriptObject scriptObject, IScriptObjectActionMethod<T1, T2, T3> open)
    {
        _scriptObject = scriptObject;
        _open = open;
    }

    internal ScriptObjectActionMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _closed = (Action<T1, T2, T3>)method.CreateDelegate(TypesHelper.ActionType(typeof(T1), typeof(T2), typeof(T3)), scriptObject.Instance);
    }

    public void Invoke(T1 arg1, T2 arg2, T3 arg3)
    {
        _scriptObject.Script.ThrowIfDisposed();
        if (_open is not null)
        {
            _open.Invoke(_scriptObject.Instance, arg1, arg2, arg3);
        }
        else
        {
            _closed!(arg1, arg2, arg3);
        }
    }
}

public sealed class ScriptObjectActionMethod<T1, T2, T3, T4>
{
    private readonly ScriptObject _scriptObject;
    private readonly IScriptObjectActionMethod<T1, T2, T3, T4>? _open;
    private readonly Action<T1, T2, T3, T4>? _closed;

    internal ScriptObjectActionMethod(ScriptObject scriptObject, IScriptObjectActionMethod<T1, T2, T3, T4> open)
    {
        _scriptObject = scriptObject;
        _open = open;
    }

    internal ScriptObjectActionMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _closed = (Action<T1, T2, T3, T4>)method.CreateDelegate(TypesHelper.ActionType(typeof(T1), typeof(T2), typeof(T3), typeof(T4)), scriptObject.Instance);
    }

    public void Invoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4)
    {
        _scriptObject.Script.ThrowIfDisposed();
        if (_open is not null)
        {
            _open.Invoke(_scriptObject.Instance, arg1, arg2, arg3, arg4);
        }
        else
        {
            _closed!(arg1, arg2, arg3, arg4);
        }
    }
}

public sealed class ScriptObjectActionMethod<T1, T2, T3, T4, T5>
{
    private readonly ScriptObject _scriptObject;
    private readonly IScriptObjectActionMethod<T1, T2, T3, T4, T5>? _open;
    private readonly Action<T1, T2, T3, T4, T5>? _closed;

    internal ScriptObjectActionMethod(ScriptObject scriptObject, IScriptObjectActionMethod<T1, T2, T3, T4, T5> open)
    {
        _scriptObject = scriptObject;
        _open = open;
    }

    internal ScriptObjectActionMethod(ScriptObject scriptObject, MethodInfo method)
    {
        _scriptObject = scriptObject;
        _closed = (Action<T1, T2, T3, T4, T5>)method.CreateDelegate(TypesHelper.ActionType(typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5)), scriptObject.Instance);
    }

    public void Invoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
    {
        _scriptObject.Script.ThrowIfDisposed();
        if (_open is not null)
        {
            _open.Invoke(_scriptObject.Instance, arg1, arg2, arg3, arg4, arg5);
        }
        else
        {
            _closed!(arg1, arg2, arg3, arg4, arg5);
        }
    }
}
