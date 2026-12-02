using CSharpScript.Exceptions;

namespace CSharpScript.Tests;

public class GenericProxyTests
{
    [Fact]
    public void CreateActionMethod_InvokesStaticVoidMethod()
    {
        const string source = """
            static class S
            {
                private static int _last;
                public static void Set(int value) => _last = value;
                public static int GetLast() => _last;
            }
            """;
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource("void.scs", source);

        var set = script.CreateActionMethod<int>("S", "Set");
        set.Invoke(7);

        Assert.Equal(7, script.Invoke<int>("S.GetLast"));
    }

    [Fact]
    public void CreateActionMethod_SupportsSeveralParameters()
    {
        const string source = "static class S { private static int _sum; public static void Add(int a, int b) => _sum = a + b; public static int GetSum() => _sum; }";
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource("void.scs", source);

        script.CreateActionMethod<int, int>("S.Add").Invoke(3, 4);

        Assert.Equal(7, script.Invoke<int>("S.GetSum"));
    }

    [Fact]
    public void CreateFuncMethod_ReturnsTypedResult()
    {
        const string source = "static class Calc { public static int Add(int a, int b) => a + b; }";
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource("func.scs", source);

        var add = script.CreateFuncMethod<int, int, int>("Calc.Add");

        Assert.Equal(9, add.Invoke(4, 5));
    }

    [Fact]
    public void CreateFuncMethod_ResolvesOverloadByGenericTypes()
    {
        const string source = "static class Ops { public static string Run(int x) => \"int\"; public static string Run(string x) => \"string\"; }";
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource("overload.scs", source);

        Assert.Equal("int", script.CreateFuncMethod<int, string>("Ops.Run").Invoke(1));
        Assert.Equal("string", script.CreateFuncMethod<string, string>("Ops.Run").Invoke("x"));
    }

    [Fact]
    public async Task CreateAsyncActionMethod_AwaitsTask()
    {
        const string source = "static class A { private static bool _done; public static async Task Mark() { await Task.Yield(); _done = true; } public static bool IsDone() => _done; }";
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource("async-action.scs", source);

        await script.CreateAsyncActionMethod("A.Mark").InvokeAsync();

        Assert.True(script.Invoke<bool>("A.IsDone"));
    }

    [Fact]
    public async Task CreateAsyncFuncMethod_ReturnsTaskResult()
    {
        const string source = "static class A { public static async Task<int> GetAsync(int x) { await Task.Yield(); return x + 1; } }";
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource("async-func.scs", source);

        var get = script.CreateAsyncFuncMethod<int, int>("A.GetAsync");

        Assert.Equal(8, await get.InvokeAsync(7));
    }

    [Fact]
    public void ScriptObject_CreateActionMethod_BindsInstanceDelegate()
    {
        const string source = "class Counter { private int _v; public void Add(int x) => _v += x; public int Value => _v; }";
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource("counter.scs", source);
        var counter = script.CreateObject("Counter");

        var add = counter.CreateActionMethod<int>("Add");
        add.Invoke(5);

        Assert.Equal(5, counter.Get<int>("Value"));
    }

    [Fact]
    public void ScriptObject_ActionProxyIsCached()
    {
        const string source = "class Counter { private int _v; public void Add(int x) => _v += x; public int Value => _v; }";
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource("counter.scs", source);
        var counter = script.CreateObject("Counter");

        var first = counter.CreateActionMethod<int>("Add");
        var second = counter.CreateActionMethod<int>("Add");

        Assert.Same(first, second);
    }

    [Fact]
    public void DelegateProxy_ThrowsAfterDispose()
    {
        var engine = new ScriptEngine();
        var script = engine.LoadSource("one.scs", "static class S { public static void Ping() { } }");
        var ping = script.CreateActionMethod("S.Ping");

        engine.Dispose();

        Assert.Throws<ObjectDisposedException>(() => ping.Invoke());
    }

    [Fact]
    public void DelegateProxy_ThrowsWhenMethodMissing()
    {
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource("empty.scs", "static class Empty { }");

        Assert.Throws<ScriptInvocationException>(() => script.CreateActionMethod("Empty", "Missing"));
    }
}
