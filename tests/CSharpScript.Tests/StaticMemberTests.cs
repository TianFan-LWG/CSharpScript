using CSharpScript.Exceptions;

namespace CSharpScript.Tests;

public class StaticMemberTests
{
    private const string Source = """
        public class Store
        {
            public static int Field = 1;
            public static readonly int Frozen = 2;
            public static int Property { get; set; } = 3;
            public static int GetOnly { get; } = 4;
            private static int Hidden = 5;
            public static int GetField() => Field;
        }

        public class Other
        {
            public static int Field = 100;
        }
        """;

    [Fact]
    public void GetStatic_ReadsPublicStaticField()
    {
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource("store.scs", Source);

        Assert.Equal(1, script.GetStatic<int>("Store", "Field"));
        Assert.Equal(1, script.GetStatic<object>("Store", "Field"));
    }

    [Fact]
    public void SetStatic_WritesPublicStaticField()
    {
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource("store.scs", Source);

        script.SetStatic("Store", "Field", 7);

        Assert.Equal(7, script.GetStatic<int>("Store", "Field"));
        Assert.Equal(7, script.Invoke<int>("Store", "GetField"));
    }

    [Fact]
    public void GetStaticAndSetStatic_UsePublicStaticProperty()
    {
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource("store.scs", Source);

        Assert.Equal(3, script.GetStatic<int>("Store", "Property"));

        script.SetStatic<int>("Store", "Property", 9);

        Assert.Equal(9, script.GetStatic<int>("Store", "Property"));
    }

    [Fact]
    public void GetStatic_ConvertsToRequestedType()
    {
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource("store.scs", Source);

        Assert.Equal(3L, script.GetStatic<long>("Store", "Property"));
        Assert.Equal(1L, script.GetStatic<long>("Store", "Field"));
    }

    [Fact]
    public void StaticMembers_AreIsolatedPerType()
    {
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource("store.scs", Source);

        script.SetStatic("Store", "Field", 7);
        script.SetStatic("Other", "Field", 200);

        Assert.Equal(7, script.GetStatic<int>("Store", "Field"));
        Assert.Equal(200, script.GetStatic<int>("Other", "Field"));
    }

    [Fact]
    public void QualifiedName_ResolvesTypeAndMember()
    {
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource("store.scs", Source);

        Assert.Equal(1, script.GetStatic<int>("Store.Field"));

        script.SetStatic("Store.Field", 11);

        Assert.Equal(11, script.GetStatic<int>("Store.Field"));
    }

    [Fact]
    public void SetStatic_ThrowsWhenPropertyHasNoSetter()
    {
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource("store.scs", Source);

        Assert.Equal(4, script.GetStatic<int>("Store", "GetOnly"));
        Assert.Throws<ScriptInvocationException>(() => script.SetStatic("Store", "GetOnly", 5));
    }

    [Fact]
    public void SetStatic_ThrowsOnReadOnlyField()
    {
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource("store.scs", Source);

        Assert.Equal(2, script.GetStatic<int>("Store", "Frozen"));
        Assert.Throws<ScriptInvocationException>(() => script.SetStatic("Store", "Frozen", 5));
    }

    [Fact]
    public void GetStatic_ThrowsOnNonPublicMember()
    {
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource("store.scs", Source);

        Assert.Throws<ScriptInvocationException>(() => script.GetStatic("Store", "Hidden"));
        Assert.Throws<ScriptInvocationException>(() => script.SetStatic("Store", "Hidden", 6));
    }

    [Fact]
    public void GetStatic_ThrowsWhenTypeOrMemberMissing()
    {
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource("store.scs", Source);

        var missingType = Assert.Throws<ScriptInvocationException>(() => script.GetStatic("Nope", "Field"));
        Assert.Contains("Nope", missingType.Message);

        var missingMember = Assert.Throws<ScriptInvocationException>(() => script.GetStatic("Store", "Nope"));
        Assert.Contains("Nope", missingMember.Message);
    }

    [Fact]
    public void StaticMemberAccess_IsInvalidatedWithScript()
    {
        var engine = new ScriptEngine();
        var script = engine.LoadSource("store.scs", Source);
        Assert.Equal(1, script.GetStatic<int>("Store", "Field"));

        script.Dispose();

        Assert.Throws<ObjectDisposedException>(() => script.GetStatic<int>("Store", "Field"));
        Assert.Throws<ObjectDisposedException>(() => script.SetStatic("Store", "Field", 2));
    }
}
