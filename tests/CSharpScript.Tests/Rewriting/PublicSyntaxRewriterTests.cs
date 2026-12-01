using CSharpScript.Tests.Compilation;

namespace CSharpScript.Tests.Rewriting;

public class PublicSyntaxRewriterTests
{
    [Fact]
    public void Rewrite_ConvertsAllAccessModifiersToPublic()
    {
        const string source = """
            internal class Outer
            {
                private int _value;
                protected static void Run() { }
                internal string Name => "x";
                file class Hidden { }
                protected internal event Action Changed;
                private delegate void Handler();
            }
            """;

        var result = TestCompilation.Rewrite(source);

        Assert.Contains("public class Outer", result);
        Assert.Contains("public int _value", result);
        Assert.Contains("public static void Run", result);
        Assert.Contains("public string Name", result);
        Assert.Contains("public class Hidden", result);
        Assert.Contains("public event Action Changed", result);
        Assert.Contains("public delegate void Handler", result);
        Assert.DoesNotContain("private", result);
        Assert.DoesNotContain("protected", result);
        Assert.DoesNotContain("internal", result);
        Assert.DoesNotContain("file class", result);
    }

    [Fact]
    public void Rewrite_AddsPublicWhenNoModifierPresent()
    {
        var result = TestCompilation.Rewrite("class Foo { int Value => 1; void M() { } }");

        Assert.Contains("public class Foo", result);
        Assert.Contains("public int Value", result);
        Assert.Contains("public void M", result);
    }

    [Fact]
    public void Rewrite_PreservesNonAccessModifiers()
    {
        var result = TestCompilation.Rewrite(
            "public abstract partial class Foo { protected sealed override string Name => \"x\"; }");

        Assert.Contains("public abstract partial class Foo", result);
        Assert.Contains("public sealed override string Name", result);
    }

    [Fact]
    public void Rewrite_KeepsExplicitInterfaceImplementations()
    {
        const string source = "interface I { void M(); } class C : I { void I.M() { } }";

        var result = TestCompilation.Rewrite(source);

        Assert.Contains("void I.M()", result);
        Assert.DoesNotContain("public void I.M()", result);
    }

    [Fact]
    public void Rewrite_KeepsDestructorAndStaticConstructor()
    {
        const string source = "class C { static C() { } ~C() { } }";

        var result = TestCompilation.Rewrite(source);

        Assert.Contains("static C()", result);
        Assert.Contains("~C()", result);
        Assert.DoesNotContain("public static C()", result);
        Assert.DoesNotContain("public ~C()", result);
    }

    [Fact]
    public void Rewrite_DoesNotModifyTopLevelStatements()
    {
        const string source = "System.Console.WriteLine(1);";

        var result = TestCompilation.Rewrite(source);

        Assert.Equal(source, result.Trim());
    }

    [Fact]
    public void Rewrite_ProducesCompilableCode()
    {
        var errors = TestCompilation.Errors("class Foo { private int Add(int a, int b) => a + b; }");

        Assert.Empty(errors);
    }

    [Fact]
    public void Rewrite_HandlesNamespacesAndNestedTypes()
    {
        const string source = "namespace N { class A { private class B { private int X; } } }";

        var result = TestCompilation.Rewrite(source);

        Assert.Contains("namespace N", result);
        Assert.Contains("public class A", result);
        Assert.Contains("public class B", result);
        Assert.Contains("public int X", result);
    }
}
