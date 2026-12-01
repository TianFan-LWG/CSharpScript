using System.Reflection;

namespace CSharpScript.Tests;

public class InstanceMethodTests
{
    [Fact]
    public void Invoke_ReusesCachedInstanceAcrossCalls()
    {
        using var engine = new ScriptEngine();
        using var script = LoadCounter(engine);

        Assert.Equal(1, script.Invoke<int>("Next"));
        Assert.Equal(2, script.Invoke<int>("Next"));
        Assert.Equal(7, script.Invoke<int>("Add", 5));
    }

    [Fact]
    public void Host_CanCreateScriptClassInstanceDirectly()
    {
        using var engine = new ScriptEngine();
        using var script = LoadCounter(engine);
        var type = script.Assembly.GetType("Counter")!;
        var counter = Activator.CreateInstance(type)!;

        type.GetMethod("Add")!.Invoke(counter, [3]);

        Assert.Equal(3, type.GetProperty("Value")!.GetValue(counter));
    }

    [Fact]
    public void Host_CanUseParameterizedConstructorAndRewrittenPrivateMembers()
    {
        using var engine = new ScriptEngine();
        using var script = LoadCounter(engine);
        var type = script.Assembly.GetType("Counter")!;
        var counter = Activator.CreateInstance(type, [10])!;

        var advance = type.GetMethod("Advance", BindingFlags.Public | BindingFlags.Instance);
        Assert.NotNull(advance);
        advance.Invoke(counter, [5]);

        Assert.Equal(15, type.GetProperty("Value")!.GetValue(counter));
    }

    [Fact]
    public void Host_CanAccessRewrittenPrivateField()
    {
        using var engine = new ScriptEngine();
        using var script = LoadCounter(engine);
        var type = script.Assembly.GetType("Counter")!;
        var counter = Activator.CreateInstance(type)!;
        var field = type.GetField("_value", BindingFlags.Public | BindingFlags.Instance);

        Assert.NotNull(field);
        field.SetValue(counter, 9);

        Assert.Equal(9, type.GetProperty("Value")!.GetValue(counter));
    }

    [Fact]
    public void GetFunction_BindsToInstanceMethod()
    {
        using var engine = new ScriptEngine();
        using var script = LoadCounter(engine);
        var add = script.GetFunction<int, int>("Add");

        Assert.Equal(7, add(7));
        Assert.Equal(8, script.Invoke<int>("Next"));
    }

    [Fact]
    public void SeparateScriptsHaveIndependentInstances()
    {
        using var engine = new ScriptEngine();
        using var first = LoadCounter(engine);
        using var second = LoadCounter(engine);

        Assert.Equal(1, first.Invoke<int>("Next"));
        Assert.Equal(1, second.Invoke<int>("Next"));
    }

    private static CompiledScript LoadCounter(ScriptEngine engine) =>
        engine.LoadFile(Path.Combine(RepoPaths.Root, "samples/instance/main.scs"));
}
