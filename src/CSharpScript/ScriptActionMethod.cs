using System.Reflection;

namespace CSharpScript;

public sealed class ScriptActionMethod
{
    private readonly CompiledScript _script;
    private readonly Action _method;

    internal ScriptActionMethod(CompiledScript script, MethodInfo method)
    {
        _script = script;
        _method = (Action)method.CreateDelegate(TypesHelper.ActionType());
    }

    public void Invoke()
    {
        _script.ThrowIfDisposed();
        _method();
    }
}

public sealed class ScriptActionMethod<T1>
{
    private readonly CompiledScript _script;
    private readonly Action<T1> _method;

    internal ScriptActionMethod(CompiledScript script, MethodInfo method)
    {
        _script = script;
        _method = (Action<T1>)method.CreateDelegate(TypesHelper.ActionType(typeof(T1)));
    }

    public void Invoke(T1 arg1)
    {
        _script.ThrowIfDisposed();
        _method(arg1);
    }
}

public sealed class ScriptActionMethod<T1, T2>
{
    private readonly CompiledScript _script;
    private readonly Action<T1, T2> _method;

    internal ScriptActionMethod(CompiledScript script, MethodInfo method)
    {
        _script = script;
        _method = (Action<T1, T2>)method.CreateDelegate(TypesHelper.ActionType(typeof(T1), typeof(T2)));
    }

    public void Invoke(T1 arg1, T2 arg2)
    {
        _script.ThrowIfDisposed();
        _method(arg1, arg2);
    }
}

public sealed class ScriptActionMethod<T1, T2, T3>
{
    private readonly CompiledScript _script;
    private readonly Action<T1, T2, T3> _method;

    internal ScriptActionMethod(CompiledScript script, MethodInfo method)
    {
        _script = script;
        _method = (Action<T1, T2, T3>)method.CreateDelegate(TypesHelper.ActionType(typeof(T1), typeof(T2), typeof(T3)));
    }

    public void Invoke(T1 arg1, T2 arg2, T3 arg3)
    {
        _script.ThrowIfDisposed();
        _method(arg1, arg2, arg3);
    }
}

public sealed class ScriptActionMethod<T1, T2, T3, T4>
{
    private readonly CompiledScript _script;
    private readonly Action<T1, T2, T3, T4> _method;

    internal ScriptActionMethod(CompiledScript script, MethodInfo method)
    {
        _script = script;
        _method = (Action<T1, T2, T3, T4>)method.CreateDelegate(TypesHelper.ActionType(typeof(T1), typeof(T2), typeof(T3), typeof(T4)));
    }

    public void Invoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4)
    {
        _script.ThrowIfDisposed();
        _method(arg1, arg2, arg3, arg4);
    }
}

public sealed class ScriptActionMethod<T1, T2, T3, T4, T5>
{
    private readonly CompiledScript _script;
    private readonly Action<T1, T2, T3, T4, T5> _method;

    internal ScriptActionMethod(CompiledScript script, MethodInfo method)
    {
        _script = script;
        _method = (Action<T1, T2, T3, T4, T5>)method.CreateDelegate(TypesHelper.ActionType(typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5)));
    }

    public void Invoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
    {
        _script.ThrowIfDisposed();
        _method(arg1, arg2, arg3, arg4, arg5);
    }
}

