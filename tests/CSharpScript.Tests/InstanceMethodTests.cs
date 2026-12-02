using System.Reflection;

namespace CSharpScript.Tests;

public class InstanceMethodTests
{
    [Fact]
    public void ScriptObject_KeepsStateAcrossCalls()
    {
        using var engine = new ScriptEngine();
        using var script = LoadCounter(engine);
        var counter = script.CreateObject("Counter");

        Assert.Equal(1, counter.Invoke<int>("Next"));
        Assert.Equal(2, counter.Invoke<int>("Next"));
        Assert.Equal(7, counter.Invoke<int>("Add", 5));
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
    public void ScriptObject_CanUseParameterizedConstructor()
    {
        using var engine = new ScriptEngine();
        using var script = LoadCounter(engine);
        var counter = script.CreateObject("Counter", 10);

        Assert.Equal(10, counter.Get<int>("Value"));
        counter.Invoke("Add", 5);

        Assert.Equal(15, counter.Get<int>("Value"));
    }

    [Fact]
    public void ScriptObject_CannotAccessPrivateMembers()
    {
        using var engine = new ScriptEngine();
        using var script = LoadCounter(engine);
        var counter = script.CreateObject("Counter", 10);

        Assert.Throws<Exceptions.ScriptInvocationException>(() => counter.Get("_value"));
        Assert.Throws<Exceptions.ScriptInvocationException>(() => counter.Set("_value", 1));
        Assert.Throws<Exceptions.ScriptInvocationException>(() => counter.Invoke("Advance", 1));
    }

    [Fact]
    public void ScriptObject_CanReadAndWriteMembers()
    {
        using var engine = new ScriptEngine();
        using var script = LoadCounter(engine);
        var counter = script.CreateObject("Counter");

        counter.Set("StepSize", 3);

        Assert.Equal(3, counter.Invoke<int>("Next"));
    }

    [Fact]
    public void SeparateObjectsHaveIndependentState()
    {
        using var engine = new ScriptEngine();
        using var script = LoadCounter(engine);
        var first = script.CreateObject("Counter");
        var second = script.CreateObject("Counter");

        Assert.Equal(1, first.Invoke<int>("Next"));
        Assert.Equal(1, second.Invoke<int>("Next"));
    }

    [Fact]
    public void ScriptObject_CallsInstanceMethodWithExplicitObjectOnly()
    {
        using var engine = new ScriptEngine();
        using var script = LoadCounter(engine);
        var counter = script.CreateObject("Counter");

        Assert.Throws<Exceptions.ScriptInvocationException>(() => script.Invoke<int>("Next"));
        Assert.Equal(1, script.Invoke<int>(counter.Instance, "Next"));
    }

    private static CompiledScript LoadCounter(ScriptEngine engine) =>
        engine.LoadFile(Path.Combine(RepoPaths.Root, "samples/instance/main.scs"));
}
