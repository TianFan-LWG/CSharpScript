using CSharpScript.Exceptions;

namespace CSharpScript.Tests;

public class ProxyApiTests
{
    [Fact]
    public void SameNamedStaticMethodsAreDistinguishedByClassName()
    {
        const string source = """
            public static class Alpha { public static int Value() => 1; }
            public static class Beta { public static int Value() => 2; }
            """;
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource("duplicate.scs", source);

        Assert.Equal(1, script.Invoke<int>("Alpha", "Value"));
        Assert.Equal(2, script.Invoke<int>("Beta.Value"));

        var alpha = engine.CreateMethod(script, "Alpha", "Value");
        var beta = engine.CreateMethod(script, "Beta.Value");
        Assert.Equal(1, alpha.Invoke<int>());
        Assert.Equal(2, beta.Invoke<int>());
    }

    [Fact]
    public void SameNamedInstanceMethodsUseTheirOwnObjects()
    {
        const string source = """
            public class Left { private int _value; public int Bump() => ++_value; }
            public class Right { private int _value; public int Bump() => _value += 10; }
            """;
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource("duplicate.scs", source);
        var left = engine.CreateObject(script, "Left");
        var right = engine.CreateObject(script, "Right");

        Assert.Equal(1, left.Invoke<int>("Bump"));
        Assert.Equal(10, right.Invoke<int>("Bump"));
        Assert.Equal(2, script.Invoke<int>(left.Instance, "Bump"));
    }

    [Fact]
    public void OverloadsCanBeDisambiguatedByParameterTypes()
    {
        const string source = "public static class Ops { public static string Run(int x) => \"int\"; public static string Run(string x) => \"string\"; }";
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource("overload.scs", source);

        var byArgument = script.CreateMethod("Ops.Run", [typeof(int)]);
        Assert.Equal("int", byArgument.Invoke<string>(1));

        var byType = engine.CreateMethod(script, "Ops", "Run", [typeof(string)]);
        Assert.Equal("string", byType.Invoke<string>("x"));
        Assert.Equal("string", script.CreateMethod("Ops.Run", [typeof(string)]).Invoke<string>("x"));
    }

    [Fact]
    public void ProxyIsInvalidatedWithScript()
    {
        var engine = new ScriptEngine();
        var script = engine.LoadSource("one.scs", "public static class One { public static int Get() => 1; }");
        var method = script.CreateMethod("One.Get");

        engine.Dispose();

        Assert.Throws<ObjectDisposedException>(() => method.Invoke());
    }
}
