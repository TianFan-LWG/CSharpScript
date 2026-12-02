using CSharpScript.Exceptions;

namespace CSharpScript.Tests;

public class ScriptEngineTests
{
    [Fact]
    public async Task LoadFileAsync_ResolvesImportsAndInvokesFunction()
    {
        using var temp = new TempDirectory();
        temp.Write("lib.scs", "public static class Lib { public static int Twice(int x) => x * 2; }");
        var main = temp.Write("main.scs", "import \"lib.scs\";\npublic static class App { public static int Run(int x) => Lib.Twice(x) + 1; }");

        using var engine = new ScriptEngine();
        using var script = await engine.LoadFileAsync(main);

        Assert.Equal(7, script.Invoke<int>("App", "Run", 3));
        Assert.Equal(7, script.Invoke<int>("App.Run", 3));
    }

    [Fact]
    public async Task LoadSourceAsync_UsesBaseDirectoryForImports()
    {
        using var temp = new TempDirectory();
        temp.Write("lib.scs", "public static class Lib { public static int Value => 42; }");

        using var engine = new ScriptEngine();
        using var script = await engine.LoadSourceAsync(
            "memory.scs",
            "import \"lib.scs\";\npublic static class App { public static int Get() => Lib.Value; }",
            temp.Path);

        Assert.Equal(42, script.Invoke<int>("App.Get"));
    }

    [Fact]
    public void CreateObject_CallsInstanceMethodOnExplicitObject()
    {
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource("counter.scs", "public class Counter { private int _value; public int Next() => ++_value; }");
        var counter = script.CreateObject("Counter");

        Assert.Equal(1, counter.Invoke<int>("Next"));
        Assert.Equal(2, counter.Invoke<int>("Next"));
    }

    [Fact]
    public async Task InvokeAsync_AwaitsScriptTask()
    {
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource(
            "async.scs",
            "public static class AsyncLib { public static async Task<int> AddAsync(int x) { await Task.Yield(); return x + 1; } }");

        Assert.Equal(42, await script.InvokeAsync<int>("AsyncLib.AddAsync", 41));
    }

    [Fact]
    public void CreateMethod_ReturnsProxyForStaticMethod()
    {
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource("math.scs", "public static class MathLib { public static int Add(int a, int b) => a + b; }");

        var add = engine.CreateMethod(script, "MathLib.Add");

        Assert.Equal("MathLib", add.TypeName);
        Assert.Equal("Add", add.MethodName);
        Assert.Equal(9, add.Invoke<int>(4, 5));
    }

    [Fact]
    public void Invoke_RethrowsScriptException()
    {
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource("boom.scs", "public static class Boom { public static void Fail() => throw new InvalidOperationException(\"boom\"); }");

        var exception = Assert.Throws<InvalidOperationException>(() => script.Invoke("Boom.Fail"));

        Assert.Equal("boom", exception.Message);
    }

    [Fact]
    public void Invoke_ThrowsWhenFunctionMissing()
    {
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource("empty.scs", "public static class Empty { }");

        var exception = Assert.Throws<ScriptInvocationException>(() => script.Invoke<int>("Empty.Missing"));

        Assert.Contains("Missing", exception.Message);
    }

    [Fact]
    public void Invoke_ThrowsWhenQualifiedNameMissingSeparator()
    {
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource("one.scs", "public static class One { public static int Value => 1; }");

        Assert.Throws<ScriptInvocationException>(() => script.Invoke<int>("Value"));
    }

    [Fact]
    public void Dispose_InvalidatesScripts()
    {
        var engine = new ScriptEngine();
        var script = engine.LoadSource("one.scs", "public static class One { public static int Get() => 1; }");

        engine.Dispose();

        Assert.Throws<ObjectDisposedException>(() => script.Invoke<int>("One.Get"));
        Assert.Throws<ObjectDisposedException>(() => engine.LoadSource("two.scs", "public static class Two { }"));
    }

    [Fact]
    public void Invoke_IsThreadSafe()
    {
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource("sum.scs", "public static class Sum { public static int One(int x) => x + 1; }");

        Parallel.For(0, 200, i => Assert.Equal(i + 1, script.Invoke<int>("Sum.One", i)));
    }

    [Fact]
    public void Options_SearchPathsAndExtraAssembliesAreUsed()
    {
        using var temp = new TempDirectory();
        var library = temp.Write("shared/lib.scs", "public static class Lib { public static string Name => typeof(CSharpScript.Tests.ScriptEngineTests).Name; }");
        var entry = temp.Write("app/main.scs", "import \"lib.scs\";\npublic static class App { public static string Get() => Lib.Name; }");
        var options = new ScriptEngineOptions();
        options.SearchPaths.Add(Path.GetDirectoryName(library)!);
        options.ExtraAssemblies.Add(typeof(ScriptEngineTests).Assembly);

        using var engine = new ScriptEngine(options);
        using var script = engine.LoadFile(entry);

        Assert.Equal("ScriptEngineTests", script.Invoke<string>("App.Get"));
    }

    [Fact]
    public void LoadSource_ThrowsCompilationExceptionOnError()
    {
        using var engine = new ScriptEngine();

        var exception = Assert.Throws<ScriptCompilationException>(
            () => engine.LoadSource("bad.scs", "class Bad { int X = \"oops\"; }"));

        Assert.Contains("bad.scs", exception.Message);
    }
}
