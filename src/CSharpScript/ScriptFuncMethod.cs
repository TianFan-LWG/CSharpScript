using System.Reflection;

namespace CSharpScript;

public sealed class ScriptFuncMethod<TResult>
{
    private readonly CompiledScript _script;
    private readonly Func<TResult> _method;

    internal ScriptFuncMethod(CompiledScript script, MethodInfo method)
    {
        _script = script;
        _method = (Func<TResult>)method.CreateDelegate(TypesHelper.FuncType(typeof(TResult)));
    }

    public TResult Invoke()
    {
        _script.ThrowIfDisposed();
        return _method();
    }
}

public sealed class ScriptFuncMethod<T1, TResult>
{
    private readonly CompiledScript _script;
    private readonly Func<T1, TResult> _method;

    internal ScriptFuncMethod(CompiledScript script, MethodInfo method)
    {
        _script = script;
        _method = (Func<T1, TResult>)method.CreateDelegate(TypesHelper.FuncType(typeof(TResult), typeof(T1)));
    }

    public TResult Invoke(T1 arg1)
    {
        _script.ThrowIfDisposed();
        return _method(arg1);
    }
}

public sealed class ScriptFuncMethod<T1, T2, TResult>
{
    private readonly CompiledScript _script;
    private readonly Func<T1, T2, TResult> _method;

    internal ScriptFuncMethod(CompiledScript script, MethodInfo method)
    {
        _script = script;
        _method = (Func<T1, T2, TResult>)method.CreateDelegate(TypesHelper.FuncType(typeof(TResult), typeof(T1), typeof(T2)));
    }

    public TResult Invoke(T1 arg1, T2 arg2)
    {
        _script.ThrowIfDisposed();
        return _method(arg1, arg2);
    }
}

public sealed class ScriptFuncMethod<T1, T2, T3, TResult>
{
    private readonly CompiledScript _script;
    private readonly Func<T1, T2, T3, TResult> _method;

    internal ScriptFuncMethod(CompiledScript script, MethodInfo method)
    {
        _script = script;
        _method = (Func<T1, T2, T3, TResult>)method.CreateDelegate(TypesHelper.FuncType(typeof(TResult), typeof(T1), typeof(T2), typeof(T3)));
    }

    public TResult Invoke(T1 arg1, T2 arg2, T3 arg3)
    {
        _script.ThrowIfDisposed();
        return _method(arg1, arg2, arg3);
    }
}

public sealed class ScriptFuncMethod<T1, T2, T3, T4, TResult>
{
    private readonly CompiledScript _script;
    private readonly Func<T1, T2, T3, T4, TResult> _method;

    internal ScriptFuncMethod(CompiledScript script, MethodInfo method)
    {
        _script = script;
        _method = (Func<T1, T2, T3, T4, TResult>)method.CreateDelegate(TypesHelper.FuncType(typeof(TResult), typeof(T1), typeof(T2), typeof(T3), typeof(T4)));
    }

    public TResult Invoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4)
    {
        _script.ThrowIfDisposed();
        return _method(arg1, arg2, arg3, arg4);
    }
}

public sealed class ScriptFuncMethod<T1, T2, T3, T4, T5, TResult>
{
    private readonly CompiledScript _script;
    private readonly Func<T1, T2, T3, T4, T5, TResult> _method;

    internal ScriptFuncMethod(CompiledScript script, MethodInfo method)
    {
        _script = script;
        _method = (Func<T1, T2, T3, T4, T5, TResult>)method.CreateDelegate(TypesHelper.FuncType(typeof(TResult), typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5)));
    }

    public TResult Invoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
    {
        _script.ThrowIfDisposed();
        return _method(arg1, arg2, arg3, arg4, arg5);
    }
}

