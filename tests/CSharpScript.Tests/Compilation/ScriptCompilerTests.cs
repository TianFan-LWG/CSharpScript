using System.Reflection;
using CSharpScript.Exceptions;
using CSharpScript.Importing;
using Microsoft.CodeAnalysis;

namespace CSharpScript.Tests.Compilation;

public class ScriptCompilerTests
{
    [Fact]
    public void Compile_LoadsAssemblyAndInvokesStaticMethod()
    {
        using var loaded = Compile(("main.scs", "public static class Calc { public static int Add(int a, int b) => a + b; }"));

        var calc = loaded.Assembly.GetType("Calc")!;
        var result = calc.GetMethod("Add")!.Invoke(null, [2, 3]);

        Assert.Equal(5, result);
        Assert.Equal("CompileTest", loaded.Name);
    }

    [Fact]
    public void Compile_SupportsGenericMethods()
    {
        using var loaded = Compile(("main.scs", "public static class Generic { public static T Echo<T>(T value) => value; }"));

        var method = loaded.Assembly.GetType("Generic")!.GetMethod("Echo")!.MakeGenericMethod(typeof(string));

        Assert.Equal("hello", method.Invoke(null, ["hello"]));
    }

    [Fact]
    public void Compile_SupportsDelegates()
    {
        const string source = "public static class Ops { public static int Apply(Func<int, int> f, int x) => f(x); }";

        using var loaded = Compile(("main.scs", source));
        var method = loaded.Assembly.GetType("Ops")!.GetMethod("Apply")!;

        var result = method.Invoke(null, [(Func<int, int>)(x => x * 3), 7]);

        Assert.Equal(21, result);
    }

    [Fact]
    public void Compile_SupportsEvents()
    {
        const string source = """
            public class Publisher
            {
                public event Action? Changed;
                public void Raise() => Changed?.Invoke();
            }
            """;

        using var loaded = Compile(("main.scs", source));
        var type = loaded.Assembly.GetType("Publisher")!;
        var instance = Activator.CreateInstance(type)!;
        var calls = 0;
        Action handler = () => calls++;
        type.GetEvent("Changed")!.AddEventHandler(instance, handler);

        type.GetMethod("Raise")!.Invoke(instance, null);

        Assert.Equal(1, calls);
    }

    [Fact]
    public async Task Compile_SupportsAsyncMethods()
    {
        const string source = "public static class AsyncLib { public static async Task<int> AddAsync(int x) { await Task.Yield(); return x + 1; } }";

        using var loaded = Compile(("main.scs", source));
        var method = loaded.Assembly.GetType("AsyncLib")!.GetMethod("AddAsync")!;

        var task = (Task<int>)method.Invoke(null, [41])!;

        Assert.Equal(42, await task);
    }

    [Fact]
    public void Compile_SupportsTopLevelStatements()
    {
        using var loaded = Compile(("main.scs", "var value = 1 + 1; System.Console.Write(value);"));

        Assert.NotNull(loaded.Assembly.GetType("Program"));
    }

    [Fact]
    public void Compile_ThrowsWithDiagnosticsOnError()
    {
        var exception = Assert.Throws<ScriptCompilationException>(
            () => Compile(("broken.scs", "class Bad { int X = \"oops\"; }")));

        Assert.NotEmpty(exception.Diagnostics);
        Assert.Contains("broken.scs", exception.Message);
    }

    [Fact]
    public void Compile_UsesExtraReferences()
    {
        var compiler = new CSharpScript.Compilation.ScriptCompiler(
            [MetadataReference.CreateFromFile(typeof(ScriptCompilerTests).Assembly.Location)]);
        var source = new ScriptSource("main.scs", "public static class Probe { public static string Name => typeof(CSharpScript.Tests.Compilation.ScriptCompilerTests).Name; }");

        using var loaded = compiler.Compile([source], "WithReferenceTest");

        var name = loaded.Assembly.GetType("Probe")!.GetProperty("Name")!.GetValue(null);
        Assert.Equal(nameof(ScriptCompilerTests), name);
    }

    [Fact]
    public void Compile_ThrowsOnEmptySources()
    {
        Assert.Throws<ArgumentException>(() => new CSharpScript.Compilation.ScriptCompiler().Compile([], "Empty"));
    }

    [Fact]
    public void Dispose_UnloadsContext()
    {
        var loaded = Compile(("main.scs", "class X { }"));

        loaded.Dispose();
        loaded.Dispose();

        Assert.NotNull(loaded.Assembly);
    }

    private static CSharpScript.Compilation.LoadedScriptAssembly Compile(params (string Name, string Text)[] sources)
    {
        return new CSharpScript.Compilation.ScriptCompiler().Compile(
            sources.Select(x => new ScriptSource(x.Name, x.Text)),
            "CompileTest");
    }
}
