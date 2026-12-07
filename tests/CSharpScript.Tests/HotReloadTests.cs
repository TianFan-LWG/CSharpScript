using System.Runtime.CompilerServices;
using CSharpScript.Exceptions;

namespace CSharpScript.Tests;

/// <summary>
/// 脚本热更场景：同名类型与方法在新版本中重新编译后，旧版本的代理、成员访问器与方法缓存
/// 都不能被新版本复用，旧 CompiledScript 也要保持自身行为直到 Dispose。
/// </summary>
public class HotReloadTests
{
    [Fact]
    public void ReloadFromFile_UsesNewSourceAndKeepsOldVersionAlive()
    {
        using var temp = new TempDirectory();
        var file = temp.Write("app.scs", "public static class App { public static int Version() => 1; }");

        using var engine = new ScriptEngine();
        using var first = engine.LoadFile(file);
        Assert.Equal(1, first.Invoke<int>("App.Version"));

        temp.Write("app.scs", "public static class App { public static int Version() => 2; }");
        using var second = engine.LoadFile(file);

        Assert.Equal(2, second.Invoke<int>("App.Version"));
        Assert.Equal(1, first.Invoke<int>("App.Version"));
        Assert.NotSame(first.Assembly, second.Assembly);
        Assert.NotSame(first.Assembly.GetType("App"), second.Assembly.GetType("App"));
    }

    [Fact]
    public void Reload_DoesNotReuseStaticProxyAcrossVersions()
    {
        using var engine = new ScriptEngine();
        using var first = engine.LoadSource("lib.scs", "public static class Lib { public static int Value() => 1; }");
        var firstProxy = first.CreateFuncMethod<int>("Lib.Value");

        Assert.Equal(1, firstProxy.Invoke());
        Assert.Same(firstProxy, first.CreateFuncMethod<int>("Lib.Value"));

        using var second = engine.LoadSource("lib.scs", "public static class Lib { public static int Value() => 2; }");
        var secondProxy = second.CreateFuncMethod<int>("Lib.Value");

        Assert.Equal(2, secondProxy.Invoke());
        Assert.NotSame(firstProxy, secondProxy);
        Assert.Equal(1, firstProxy.Invoke());
    }

    [Fact]
    public void Reload_DoesNotReuseInstanceProxyOrMemberAccessorAcrossVersions()
    {
        const string v1 = """
            public class Box
            {
                private int _value = 1;
                public int Next() => _value += 1;
                public int Value { get => _value; set => _value = value; }
            }
            """;
        const string v2 = """
            public class Box
            {
                private int _value = 100;
                public int Next() => _value += 100;
                public int Value { get => _value; set => _value = value; }
            }
            """;

        using var engine = new ScriptEngine();
        using var first = engine.LoadSource("box.scs", v1);
        var oldBox = first.CreateObject("Box");

        Assert.Equal(2, oldBox.Invoke<int>("Next"));
        Assert.Equal(2, oldBox.Get<int>("Value"));

        using var second = engine.LoadSource("box.scs", v2);
        var newBox = second.CreateObject("Box");

        Assert.Equal(200, newBox.Invoke<int>("Next"));
        Assert.Equal(300, newBox.InvokeFunc<int>("Next"));

        newBox.Set("Value", 1);
        Assert.Equal(101, newBox.InvokeFunc<int>("Next"));
        Assert.Equal(101, newBox.Get<int>("Value"));

        // 旧版本实例仍在旧程序集上执行，未被新版本的委托替换
        Assert.Equal(3, oldBox.Invoke<int>("Next"));
        Assert.Equal(3, oldBox.Get<int>("Value"));
    }

    [Fact]
    public void Reload_HandlesChangedMemberShapeAndType()
    {
        using var engine = new ScriptEngine();
        using var first = engine.LoadSource("shape.scs", "public class Shape { public int Value = 1; }");
        var oldShape = first.CreateObject("Shape");

        Assert.Equal(1, oldShape.Get<int>("Value"));
        oldShape.Set("Value", 5);
        Assert.Equal(5, oldShape.Get<int>("Value"));

        using var second = engine.LoadSource("shape.scs", "public class Shape { public string Value { get; set; } = \"v2\"; }");
        var newShape = second.CreateObject("Shape");

        Assert.Equal("v2", newShape.Get<string>("Value"));
        newShape.Set("Value", "changed");
        Assert.Equal("changed", newShape.Get<string>("Value"));

        Assert.Equal(5, oldShape.Get<int>("Value"));
    }

    [Fact]
    public void Reload_DropsMembersRemovedByNewVersion()
    {
        using var engine = new ScriptEngine();
        using var first = engine.LoadSource(
            "legacy.scs",
            "public class Legacy { public int Value = 5; public int Old() => 1; }");
        var oldObject = first.CreateObject("Legacy");

        Assert.Equal(1, oldObject.Invoke<int>("Old"));

        using var second = engine.LoadSource(
            "legacy.scs",
            "public class Legacy { public int New() => 2; }");
        var newObject = second.CreateObject("Legacy");

        Assert.Equal(2, newObject.Invoke<int>("New"));
        Assert.Throws<ScriptInvocationException>(() => newObject.Invoke("Old"));
        Assert.Throws<ScriptInvocationException>(() => newObject.Get("Value"));

        // 旧版本不受影响
        Assert.Equal(1, oldObject.Invoke<int>("Old"));
        Assert.Equal(5, oldObject.Get<int>("Value"));
    }

    [Fact]
    public void RepeatedReloads_KeepEachVersionIsolated()
    {
        using var engine = new ScriptEngine();
        var scripts = new List<CompiledScript>();
        try
        {
            for (var version = 1; version <= 5; version++)
            {
                var script = engine.LoadSource("counter.scs", $"public static class Version {{ public static int Current() => {version}; }}");
                scripts.Add(script);
                Assert.Equal(version, script.Invoke<int>("Version.Current"));
            }

            for (var index = 0; index < scripts.Count; index++)
            {
                Assert.Equal(index + 1, scripts[index].Invoke<int>("Version.Current"));
            }
        }
        finally
        {
            foreach (var script in scripts)
            {
                script.Dispose();
            }
        }
    }

    [Fact]
    public void Reload_DisposingOldVersionKeepsNewVersionUsable()
    {
        using var engine = new ScriptEngine();
        var first = engine.LoadSource("lib.scs", "public static class Lib { public static int Value() => 1; }");
        var firstProxy = first.CreateFuncMethod<int>("Lib.Value");

        using var second = engine.LoadSource("lib.scs", "public static class Lib { public static int Value() => 2; }");

        first.Dispose();

        Assert.Equal(2, second.Invoke<int>("Lib.Value"));
        Assert.Throws<ObjectDisposedException>(() => firstProxy.Invoke());
        Assert.Throws<ObjectDisposedException>(() => first.Invoke<int>("Lib.Value"));
    }

    [Fact]
    public void Reload_TurnsUniqueMethodIntoOverloadsWithoutStaleHit()
    {
        const string v1 = "public static class Ops { public static string Run(int x) => \"int:v1\"; }";
        const string v2 = """
            public static class Ops
            {
                public static string Run(int x) => "int:v2";
                public static string Run(string x) => "string:v2";
            }
            """;

        using var engine = new ScriptEngine();
        using var first = engine.LoadSource("ops.scs", v1);

        // 首次调用会写入"方法名唯一"的前置缓存
        Assert.Equal("int:v1", first.CreateFuncMethod<int, string>("Ops.Run").Invoke(7));

        using var second = engine.LoadSource("ops.scs", v2);

        // 新版本已出现重载，前置缓存不能把旧版本的唯一方法直接交出去
        Assert.Equal("int:v2", second.Invoke<string>("Ops.Run", 7));
        Assert.Equal("string:v2", second.Invoke<string>("Ops", "Run", "x"));
        Assert.Equal("int:v2", second.CreateFuncMethod<int, string>("Ops.Run").Invoke(7));
        Assert.Throws<ScriptInvocationException>(() => second.CreateMethod("Ops", "Run"));
    }

    [Fact]
    public void DisposedScriptAssembly_IsCollectibleAfterCachesAreFilled()
    {
        var weakAssembly = RunAndAbandonScript();

        for (var attempt = 0; attempt < 10 && weakAssembly.IsAlive; attempt++)
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
        }

        Assert.False(weakAssembly.IsAlive);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference RunAndAbandonScript()
    {
        var engine = new ScriptEngine();
        var script = engine.LoadSource("hot.scs", """
            public class Box
            {
                private int _value = 1;
                public int Next() => ++_value;
                public int Value { get => _value; set => _value = value; }
            }
            public static class Lib { public static int Add(int a, int b) => a + b; }
            """);

        var box = script.CreateObject("Box");
        box.Invoke<int>("Next");
        box.InvokeFunc<int>("Next");
        box.Set("Value", 3);
        _ = box.Get<int>("Value");
        _ = script.CreateFuncMethod<int, int, int>("Lib.Add").Invoke(1, 2);

        var weakAssembly = new WeakReference(script.Assembly);
        script.Dispose();
        engine.Dispose();
        return weakAssembly;
    }
}
