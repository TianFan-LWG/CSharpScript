using System.Reflection;

namespace CSharpScript;

public sealed class ScriptActionMethod
{
    private readonly CompiledScript _script;
    private readonly Action _method;

    internal ScriptActionMethod(CompiledScript script, MethodInfo method)
    {
        _script = script;
        _method = (Action)method.CreateDelegate(typeof(Action));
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
        _method = (Action<T1>)method.CreateDelegate(typeof(Action<T1>));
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
        _method = (Action<T1, T2>)method.CreateDelegate(typeof(Action<T1, T2>));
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
        _method = (Action<T1, T2, T3>)method.CreateDelegate(typeof(Action<T1, T2, T3>));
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
        _method = (Action<T1, T2, T3, T4>)method.CreateDelegate(typeof(Action<T1, T2, T3, T4>));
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
        _method = (Action<T1, T2, T3, T4, T5>)method.CreateDelegate(typeof(Action<T1, T2, T3, T4, T5>));
    }

    public void Invoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
    {
        _script.ThrowIfDisposed();
        _method(arg1, arg2, arg3, arg4, arg5);
    }
}

public sealed class ScriptActionMethod<T1, T2, T3, T4, T5, T6>
{
    private readonly CompiledScript _script;
    private readonly Action<T1, T2, T3, T4, T5, T6> _method;

    internal ScriptActionMethod(CompiledScript script, MethodInfo method)
    {
        _script = script;
        _method = (Action<T1, T2, T3, T4, T5, T6>)method.CreateDelegate(typeof(Action<T1, T2, T3, T4, T5, T6>));
    }

    public void Invoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6)
    {
        _script.ThrowIfDisposed();
        _method(arg1, arg2, arg3, arg4, arg5, arg6);
    }
}

public sealed class ScriptActionMethod<T1, T2, T3, T4, T5, T6, T7>
{
    private readonly CompiledScript _script;
    private readonly Action<T1, T2, T3, T4, T5, T6, T7> _method;

    internal ScriptActionMethod(CompiledScript script, MethodInfo method)
    {
        _script = script;
        _method = (Action<T1, T2, T3, T4, T5, T6, T7>)method.CreateDelegate(typeof(Action<T1, T2, T3, T4, T5, T6, T7>));
    }

    public void Invoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7)
    {
        _script.ThrowIfDisposed();
        _method(arg1, arg2, arg3, arg4, arg5, arg6, arg7);
    }
}

public sealed class ScriptActionMethod<T1, T2, T3, T4, T5, T6, T7, T8>
{
    private readonly CompiledScript _script;
    private readonly Action<T1, T2, T3, T4, T5, T6, T7, T8> _method;

    internal ScriptActionMethod(CompiledScript script, MethodInfo method)
    {
        _script = script;
        _method = (Action<T1, T2, T3, T4, T5, T6, T7, T8>)method.CreateDelegate(typeof(Action<T1, T2, T3, T4, T5, T6, T7, T8>));
    }

    public void Invoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8)
    {
        _script.ThrowIfDisposed();
        _method(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8);
    }
}

public sealed class ScriptActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9>
{
    private readonly CompiledScript _script;
    private readonly Action<T1, T2, T3, T4, T5, T6, T7, T8, T9> _method;

    internal ScriptActionMethod(CompiledScript script, MethodInfo method)
    {
        _script = script;
        _method = (Action<T1, T2, T3, T4, T5, T6, T7, T8, T9>)method.CreateDelegate(typeof(Action<T1, T2, T3, T4, T5, T6, T7, T8, T9>));
    }

    public void Invoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9)
    {
        _script.ThrowIfDisposed();
        _method(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9);
    }
}

public sealed class ScriptActionMethod<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>
{
    private readonly CompiledScript _script;
    private readonly Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10> _method;

    internal ScriptActionMethod(CompiledScript script, MethodInfo method)
    {
        _script = script;
        _method = (Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>)method.CreateDelegate(typeof(Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>));
    }

    public void Invoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10)
    {
        _script.ThrowIfDisposed();
        _method(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10);
    }
}

