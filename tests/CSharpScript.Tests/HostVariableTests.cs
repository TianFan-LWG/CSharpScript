using CSharpScript.Exceptions;

namespace CSharpScript.Tests;

public class HostVariableTests
{
    [Fact]
    public void Host_CanReadAndModifyScriptInstanceMembers()
    {
        using var engine = new ScriptEngine();
        using var script = engine.LoadFile(Path.Combine(RepoPaths.Root, "samples/instance/main.scs"));
        var counter = script.GetInstance("Counter");

        script.SetMember(counter, "_value", 10);
        script.SetMember(counter, "StepSize", 5);

        Assert.Equal(10, script.GetMember<int>(counter, "Value"));
        Assert.Equal(15, script.Invoke<int>("Next"));
        Assert.Equal(15, script.GetMember<int>(counter, "_value"));
    }

    [Fact]
    public void SetMember_ThrowsOnReadOnlyMember()
    {
        using var engine = new ScriptEngine();
        using var script = engine.LoadFile(Path.Combine(RepoPaths.Root, "samples/instance/main.scs"));
        var counter = script.GetInstance("Counter");

        Assert.Throws<ScriptInvocationException>(() => script.SetMember(counter, "Value", 1));
        Assert.Throws<ScriptInvocationException>(() => script.GetMember(counter, "Missing"));
    }

    [Fact]
    public void Script_CanReadHostVariable()
    {
        var options = new ScriptEngineOptions();
        options.HostVariables["seed"] = 10;
        using var engine = new ScriptEngine(options);
        using var script = engine.LoadSource(
            "read.scs",
            "static class Reader { public static int Read() => HostVars.Get<int>(\"seed\"); }");

        Assert.Equal(10, script.Invoke<int>("Read"));
    }

    [Fact]
    public void Script_CanWriteHostVariableReadBackByHost()
    {
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource(
            "write.scs",
            "static class Writer { public static void Write() => HostVars.Set(\"result\", 42); }");

        script.Invoke("Write");

        Assert.Equal(42, engine.GetHostVariable<int>("result"));
    }

    [Fact]
    public void Host_CanUpdateVariableSeenByScript()
    {
        var options = new ScriptEngineOptions();
        options.HostVariables["seed"] = 1;
        using var engine = new ScriptEngine(options);
        using var script = engine.LoadSource(
            "read.scs",
            "static class Reader { public static int Read() => HostVars.Get<int>(\"seed\"); }");

        Assert.Equal(1, script.Invoke<int>("Read"));
        engine.SetHostVariable("seed", 100);
        Assert.Equal(100, script.Invoke<int>("Read"));
    }

    [Fact]
    public void Script_CanModifyHostObjectStoredInVariable()
    {
        var state = new HostState { Value = 1 };
        var options = new ScriptEngineOptions();
        options.HostVariables["state"] = state;
        options.ExtraAssemblies.Add(typeof(HostState).Assembly);
        using var engine = new ScriptEngine(options);
        using var script = engine.LoadSource(
            "mutate.scs",
            "static class Mutator { public static int Bump() { var s = HostVars.Get<CSharpScript.Tests.HostState>(\"state\"); s.Increment(); s.Value += 1; return s.Value; } }");

        var result = script.Invoke<int>("Bump");

        Assert.Equal(3, result);
        Assert.Equal(3, state.Value);
    }

    [Fact]
    public void Script_CanModifyHostObjectPassedAsArgument()
    {
        var options = new ScriptEngineOptions();
        options.ExtraAssemblies.Add(typeof(HostState).Assembly);
        using var engine = new ScriptEngine(options);
        using var script = engine.LoadSource(
            "arg.scs",
            "static class Arg { public static int Bump(CSharpScript.Tests.HostState s) { s.Increment(); return s.Value; } }");
        var state = new HostState();

        var result = script.Invoke<int>("Bump", state);

        Assert.Equal(1, result);
        Assert.Equal(1, state.Value);
    }

    [Fact]
    public void EnginesHaveIsolatedHostVariables()
    {
        var firstOptions = new ScriptEngineOptions();
        firstOptions.HostVariables["seed"] = 1;
        var secondOptions = new ScriptEngineOptions();
        secondOptions.HostVariables["seed"] = 2;
        using var firstEngine = new ScriptEngine(firstOptions);
        using var secondEngine = new ScriptEngine(secondOptions);
        const string source = "static class Reader { public static int Read() => HostVars.Get<int>(\"seed\"); }";
        using var first = firstEngine.LoadSource("a.scs", source);
        using var second = secondEngine.LoadSource("b.scs", source);

        Assert.Equal(1, first.Invoke<int>("Read"));
        Assert.Equal(2, second.Invoke<int>("Read"));
    }

    [Fact]
    public void MissingHostVariableThrows()
    {
        using var engine = new ScriptEngine();
        using var script = engine.LoadSource(
            "missing.scs",
            "static class Reader { public static int Read() => HostVars.Get<int>(\"missing\"); }");

        Assert.Throws<KeyNotFoundException>(() => script.Invoke<int>("Read"));
    }
}
