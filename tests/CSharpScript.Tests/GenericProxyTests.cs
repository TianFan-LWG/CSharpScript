using CSharpScript.Exceptions;

namespace CSharpScript.Tests;

public class GenericProxyTests
{
    [Fact]
    public void CreateActionMethod_InvokesStaticVoidMethod()
    {
        const string source = """
            public static class S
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
        const string source = "public static class S { private static int _sum; public static void Add(int a, int b) => _sum = a + b; public static int GetSum() => _sum; }";
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource("void.scs", source);

        script.CreateActionMethod<int, int>("S.Add").Invoke(3, 4);

        Assert.Equal(7, script.Invoke<int>("S.GetSum"));
    }

    [Fact]
    public void CreateFuncMethod_ReturnsTypedResult()
    {
        const string source = "public static class Calc { public static int Add(int a, int b) => a + b; }";
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource("func.scs", source);

        var add = script.CreateFuncMethod<int, int, int>("Calc.Add");

        Assert.Equal(9, add.Invoke(4, 5));
    }

    [Fact]
    public void CreateFuncMethod_ResolvesOverloadByGenericTypes()
    {
        const string source = "public static class Ops { public static string Run(int x) => \"int\"; public static string Run(string x) => \"string\"; }";
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource("overload.scs", source);

        Assert.Equal("int", script.CreateFuncMethod<int, string>("Ops.Run").Invoke(1));
        Assert.Equal("string", script.CreateFuncMethod<string, string>("Ops.Run").Invoke("x"));
    }

    [Fact]
    public async Task CreateAsyncActionMethod_AwaitsTask()
    {
        const string source = "public static class A { private static bool _done; public static async Task Mark() { await Task.Yield(); _done = true; } public static bool IsDone() => _done; }";
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource("async-action.scs", source);

        await script.CreateAsyncActionMethod("A.Mark").InvokeAsync();

        Assert.True(script.Invoke<bool>("A.IsDone"));
    }

    [Fact]
    public async Task CreateAsyncFuncMethod_ReturnsTaskResult()
    {
        const string source = "public static class A { public static async Task<int> GetAsync(int x) { await Task.Yield(); return x + 1; } }";
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource("async-func.scs", source);

        var get = script.CreateAsyncFuncMethod<int, int>("A.GetAsync");

        Assert.Equal(8, await get.InvokeAsync(7));
    }

    [Fact]
    public void ScriptObject_CreateActionMethod_BindsInstanceDelegate()
    {
        const string source = "public class Counter { private int _v; public void Add(int x) => _v += x; public int Value => _v; }";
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
        const string source = "public class Counter { private int _v; public void Add(int x) => _v += x; public int Value => _v; }";
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource("counter.scs", source);
        var counter = script.CreateObject("Counter");

        var first = counter.CreateActionMethod<int>("Add");
        var second = counter.CreateActionMethod<int>("Add");

        Assert.Same(first, second);
    }

    [Fact]
    public void ScriptObject_CreateActionMethod_SupportsFiveParameters()
    {
        const string source = """
            public class Bag
            {
                public int Sum;
                public void Fill(int a, int b, int c, int d, int e) => Sum = a + b + c + d + e;
            }
            """;
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource("bag.scs", source);
        var bag = script.CreateObject("Bag");

        bag.CreateActionMethod<int, int, int, int, int>("Fill").Invoke(1, 2, 3, 4, 5);

        Assert.Equal(15, bag.Get<int>("Sum"));
    }

    [Fact]
    public void ScriptObject_CreateFuncMethod_ReturnsTypedResult()
    {
        const string source = "public class Calc { public int Add(int a, int b) => a + b; public string Name() => \"calc\"; }";
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource("inst-func.scs", source);
        var calc = script.CreateObject("Calc");

        Assert.Equal(9, calc.CreateFuncMethod<int, int, int>("Add").Invoke(4, 5));
        Assert.Equal("calc", calc.CreateFuncMethod<string>("Name").Invoke());
    }

    [Fact]
    public void ScriptObject_CreateFuncMethod_ResolvesOverloadByGenericTypes()
    {
        const string source = "public class Ops { public string Run(int x) => \"int\"; public string Run(string x) => \"string\"; }";
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource("inst-overload.scs", source);
        var ops = script.CreateObject("Ops");

        Assert.Equal("int", ops.CreateFuncMethod<int, string>("Run").Invoke(1));
        Assert.Equal("string", ops.CreateFuncMethod<string, string>("Run").Invoke("x"));
    }

    [Fact]
    public async Task ScriptObject_CreateAsyncActionMethod_AwaitsTask()
    {
        const string source = """
            public class Worker
            {
                private bool _done;
                public async Task Mark() { await Task.Yield(); _done = true; }
                public bool IsDone() => _done;
            }
            """;
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource("inst-async-action.scs", source);
        var worker = script.CreateObject("Worker");

        await worker.CreateAsyncActionMethod("Mark").InvokeAsync();

        Assert.True(worker.Invoke<bool>("IsDone"));
    }

    [Fact]
    public async Task ScriptObject_CreateAsyncFuncMethod_ReturnsTaskResult()
    {
        const string source = "public class Worker { public async Task<int> GetAsync(int x) { await Task.Yield(); return x + 1; } }";
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource("inst-async-func.scs", source);
        var worker = script.CreateObject("Worker");

        Assert.Equal(8, await worker.CreateAsyncFuncMethod<int, int>("GetAsync").InvokeAsync(7));
    }

    [Fact]
    public void ScriptObject_FuncAndAsyncProxiesAreCached()
    {
        const string source = "public class Calc { public void Log(int a) { } public int Add(int a) => a; public async Task<int> GetAsync(int x) => await Task.FromResult(x); }";
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource("inst-cache.scs", source);
        var calc = script.CreateObject("Calc");

        Assert.Same(calc.CreateFuncMethod<int, int>("Add"), calc.CreateFuncMethod<int, int>("Add"));
        Assert.Same(calc.CreateAsyncFuncMethod<int, int>("GetAsync"), calc.CreateAsyncFuncMethod<int, int>("GetAsync"));
        Assert.NotSame((object)calc.CreateActionMethod<int>("Log"), (object)calc.CreateFuncMethod<int, int>("Add"));
    }

    [Fact]
    public void ScriptObject_OverloadedNameKeepsProxyPerShape()
    {
        const string source = "public class Ops { public string Run(int x) => \"int\"; public string Run(string a, string b) => \"str\"; }";
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource("inst-overload-shape.scs", source);
        var ops = script.CreateObject("Ops");

        var single = ops.CreateFuncMethod<int, string>("Run");
        var pair = ops.CreateFuncMethod<string, string, string>("Run");

        Assert.NotSame((object)single, (object)pair);
        Assert.Equal("int", single.Invoke(1));
        Assert.Equal("str", pair.Invoke("a", "b"));
        Assert.Same(single, ops.CreateFuncMethod<int, string>("Run"));
        Assert.Same(pair, ops.CreateFuncMethod<string, string, string>("Run"));
    }

    [Fact]
    public void StaticAndInstanceUniqueNameCacheShareTheSameProxy()
    {
        const string source = """
            public static class MathOps { public static int Add(int a, int b) => a + b; }
            public class Counter { public int Add(int a, int b) => a + b; }
            """;
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource("unique-cache.scs", source);

        Assert.Equal(3, script.InvokeFunc<int, int, int>("MathOps", "Add", 1, 2));
        Assert.Same(
            script.CreateFuncMethod<int, int, int>("MathOps", "Add"),
            script.CreateFuncMethod<int, int, int>("MathOps", "Add"));

        var counter = script.CreateObject("Counter");
        var first = counter.CreateFuncMethod<int, int, int>("Add");
        Assert.Equal(7, counter.InvokeFunc<int, int, int>("Add", 3, 4));
        Assert.Same(first, counter.CreateFuncMethod<int, int, int>("Add"));
    }

    [Fact]
    public void DelegateProxy_ThrowsAfterDispose()
    {
        var engine = new ScriptEngine();
        var script = engine.LoadSource("one.scs", "public static class S { public static void Ping() { } }");
        var ping = script.CreateActionMethod("S.Ping");

        engine.Dispose();

        Assert.Throws<ObjectDisposedException>(() => ping.Invoke());
    }

    [Fact]
    public void DelegateProxy_ThrowsWhenMethodMissing()
    {
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource("empty.scs", "public static class Empty { }");

        Assert.Throws<ScriptInvocationException>(() => script.CreateActionMethod("Empty", "Missing"));
    }

    [Fact]
    public async Task ScriptObject_InvokeConvenienceMethods_CoverAllGenericCreateFamilies()
    {
        const string source = """
            public class Ops
            {
                private int _value;
                public void Set(int v) => _value = v;
                public void AddAll(int a, int b, int c, int d, int e) => _value += a + b + c + d + e;
                public int Get() => _value;
                public int Combine(int a, int b) => a * b;
                public async Task TouchAsync(int v) { await Task.Yield(); _value += v; }
                public async Task<int> GetAsync(int x) { await Task.Yield(); return _value + x; }
            }
            """;
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource("ops.scs", source);
        var ops = script.CreateObject("Ops");

        ops.InvokeAction("Set", 5);
        ops.InvokeAction("AddAll", 1, 2, 3, 4, 5);
        Assert.Equal(20, ops.InvokeFunc<int>("Get"));
        Assert.Equal(6, ops.InvokeFunc<int, int, int>("Combine", 2, 3));
        await ops.InvokeAsyncAction("TouchAsync", 10);
        Assert.Equal(31, await ops.InvokeAsyncFunc<int, int>("GetAsync", 1));
    }

    [Fact]
    public async Task ScriptObject_InvokeConvenienceMethods_SupportParameterlessCalls()
    {
        const string source = """
            public class Pulse
            {
                private int _count;
                public void Bump() => _count += 1;
                public int Value() => _count;
                public async Task BeatAsync() { await Task.Yield(); _count += 10; }
                public async Task<int> ReadAsync() { await Task.Yield(); return _count; }
            }
            """;
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource("pulse.scs", source);
        var pulse = script.CreateObject("Pulse");

        pulse.InvokeAction("Bump");
        Assert.Equal(1, pulse.InvokeFunc<int>("Value"));
        await pulse.InvokeAsyncAction("BeatAsync");
        Assert.Equal(11, await pulse.InvokeAsyncFunc<int>("ReadAsync"));
    }

    [Fact]
    public void ScriptObject_GetAndSet_UseCachedStrongTypedDelegates()
    {
        const string source = """
            public class Store
            {
                public int Count;
                public string Name { get; set; } = "init";
                private int _hidden;
                public int Hidden => _hidden;
                public void SetHidden(int v) => _hidden = v;
            }
            """;
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource("store.scs", source);
        var store = script.CreateObject("Store");

        store.Set("Count", 3);
        store.Set("Name", "hello");

        Assert.Equal(3, store.Get<int>("Count"));
        Assert.Equal("hello", store.Get<string>("Name"));
        Assert.Equal(3, store.Get<object>("Count"));
        Assert.Equal("hello", store.Get<object>("Name"));

        store.Set("Count", 7);
        Assert.Equal(7, store.Get<int>("Count"));

        store.InvokeAction("SetHidden", 5);
        Assert.Equal(5, store.Get<int>("Hidden"));

        Assert.Throws<ScriptInvocationException>(() => store.Get<int>("_hidden"));
        Assert.Throws<ScriptInvocationException>(() => store.Get<int>("Missing"));
        Assert.Throws<ScriptInvocationException>(() => store.Set("Hidden", 1));
        Assert.Throws<ScriptInvocationException>(() => store.Set("Missing", 1));
    }

    [Fact]
    public void ScriptObjectFuncHelper_SingleOverloadPopulatesBothLayers()
    {
        const string source = "public class Counter { private int _v; public void Add(int x) => _v += x; public int Value => _v; }";
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource("counter-open.scs", source);
        var first = script.CreateObject("Counter");
        var second = script.CreateObject("Counter");

        var type = first.InstanceType;
        var uniqueKey = new MemberKey("Add", MethodKind.Action);
        const string key = "Add:action:System.Int32";
        var method = type.GetMethod("Add")!;

        Assert.Null(ScriptObjectFuncHelper.GetAction<int>(type, uniqueKey));
        Assert.Null(ScriptObjectFuncHelper.GetAction<int>(type, key));

        var open = ScriptObjectFuncHelper.CreateAction<int>(type, uniqueKey, key, 1, method);

        Assert.NotNull(open);
        Assert.Same(open, ScriptObjectFuncHelper.GetAction<int>(type, uniqueKey));
        Assert.Same(open, ScriptObjectFuncHelper.GetAction<int>(type, key));
        Assert.Same(open, ScriptObjectFuncHelper.CreateAction<int>(type, uniqueKey, key, 1, method));

        open!.Invoke(first.Instance, 3);
        open.Invoke(second.Instance, 5);

        Assert.Equal(3, first.Get<int>("Value"));
        Assert.Equal(5, second.Get<int>("Value"));
    }

    [Fact]
    public void ScriptObjectFuncHelper_OverloadedMethodSkipsUniqueLayer()
    {
        const string source = "public class Counter { private int _v; public void Add(int x) => _v += x; public int Value => _v; }";
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource("counter-overload-open.scs", source);
        var counter = script.CreateObject("Counter");
        var type = counter.InstanceType;
        var uniqueKey = new MemberKey("Add", MethodKind.Action);
        const string key = "Add:action:System.Int32";

        var open = ScriptObjectFuncHelper.CreateAction<int>(type, uniqueKey, key, 2, type.GetMethod("Add")!);

        Assert.NotNull(open);
        Assert.Null(ScriptObjectFuncHelper.GetAction<int>(type, uniqueKey));
        Assert.Same(open, ScriptObjectFuncHelper.GetAction<int>(type, key));
    }

    [Fact]
    public void ScriptObjectFuncHelper_ValueTypeInstanceNeverCaches()
    {
        const string source = "public struct Counter { private int _v; public void Add(int x) => _v += x; public int Value => _v; }";
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource("counter-struct-open.scs", source);
        var counter = script.CreateObject("Counter");
        var type = counter.InstanceType;
        var uniqueKey = new MemberKey("Add", MethodKind.Action);
        const string key = "Add:action:System.Int32";

        Assert.Null(ScriptObjectFuncHelper.CreateAction<int>(type, uniqueKey, key, 1, type.GetMethod("Add")!));
        Assert.Null(ScriptObjectFuncHelper.GetAction<int>(type, uniqueKey));
        Assert.Null(ScriptObjectFuncHelper.GetAction<int>(type, key));
    }

    [Fact]
    public void ScriptObject_ActionMethodPopulatesTypeLevelCacheForOtherInstances()
    {
        const string source = "public class Counter { private int _v; public void Add(int x) => _v += x; public int Value => _v; }";
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource("counter-open-sharing.scs", source);
        var first = script.CreateObject("Counter");
        var second = script.CreateObject("Counter");

        first.CreateActionMethod<int>("Add").Invoke(3);
        second.CreateActionMethod<int>("Add").Invoke(5);

        Assert.NotNull(ScriptObjectFuncHelper.GetAction<int>(first.InstanceType, new MemberKey("Add", MethodKind.Action)));
        Assert.NotNull(ScriptObjectFuncHelper.GetAction<int>(first.InstanceType, "Add:action:System.Int32"));
        Assert.Equal(3, first.Get<int>("Value"));
        Assert.Equal(5, second.Get<int>("Value"));
    }

    [Fact]
    public void ScriptObject_ValueTypeInstanceFallsBackToClosedDelegate()
    {
        const string source = "public struct Counter { private int _v; public void Add(int x) => _v += x; public int Value => _v; }";
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource("counter-struct.scs", source);
        var counter = script.CreateObject("Counter");

        counter.InvokeAction<int>("Add", 5);
        counter.InvokeAction<int>("Add", 2);

        Assert.Equal(7, counter.Get<int>("Value"));
    }

    [Fact]
    public void ScriptObject_MemberAccessorsStayIndependentAcrossInstances()
    {
        const string source = """
            public class Store
            {
                public int Count { get; set; }
                public string Name { get; set; } = "init";
            }
            """;
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource("store-open.scs", source);
        var first = script.CreateObject("Store");
        var second = script.CreateObject("Store");

        first.Set("Count", 3);
        first.Set("Name", "first");
        second.Set("Count", 7);
        second.Set("Name", "second");

        Assert.Equal(3, first.Get<int>("Count"));
        Assert.Equal("first", first.Get<string>("Name"));
        Assert.Equal(7, second.Get<int>("Count"));
        Assert.Equal("second", second.Get<string>("Name"));
    }

    [Fact]
    public void ScriptObject_ValueTypePropertyFallsBackToClosedDelegate()
    {
        const string source = "public struct Box { public int V { get; set; } }";
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource("box-struct.scs", source);
        var box = script.CreateObject("Box");

        box.Set("V", 5);

        Assert.Equal(5, box.Get<int>("V"));
    }

    [Fact]
    public void StaticProxies_AreCachedPerScript()
    {
        const string source = "public static class S { private static int _v; public static void Set(int x) => _v = x; public static int Get() => _v; }";
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource("static-cache.scs", source);

        Assert.Same(script.CreateActionMethod<int>("S", "Set"), script.CreateActionMethod<int>("S", "Set"));
        Assert.Same(script.CreateActionMethod<int>("S.Set"), script.CreateActionMethod<int>("S.Set"));
        Assert.Same(script.CreateFuncMethod<int>("S.Get"), script.CreateFuncMethod<int>("S.Get"));
        Assert.NotSame((object)script.CreateActionMethod<int>("S", "Set"), (object)script.CreateFuncMethod<int>("S.Get"));
    }

    [Fact]
    public void StaticInvoke_CoverSyncFamilies()
    {
        const string source = """
            public static class S
            {
                private static int _v;
                public static void Set(int x) => _v = x;
                public static int Get() => _v;
                public static int Add(int a, int b) => a + b;
            }
            """;
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource("static-invoke.scs", source);

        script.InvokeAction<int>("S", "Set", 7);

        Assert.Equal(7, script.InvokeFunc<int>("S", "Get"));
        Assert.Equal(9, script.InvokeFunc<int, int, int>("S", "Add", 4, 5));
    }

    [Fact]
    public async Task StaticInvoke_CoverAsyncFamilies()
    {
        const string source = """
            public static class A
            {
                public static async Task Mark() { await Task.Yield(); }
                public static async Task<int> GetAsync(int x) { await Task.Yield(); return x + 1; }
            }
            """;
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource("static-async-invoke.scs", source);

        await script.InvokeAsyncAction("A", "Mark");

        Assert.Equal(4, await script.InvokeAsyncFunc<int, int>("A", "GetAsync", 3));
    }
}
