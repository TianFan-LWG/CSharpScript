using CSharpScript.Cli;

namespace CSharpScript.Tests.Cli;

public class InteractiveSessionTests
{
    private static readonly string BasicScript = Path.Combine(RepoPaths.Root, "samples/basic/main.scs");
    private static readonly string InstanceScript = Path.Combine(RepoPaths.Root, "samples/instance/main.scs");

    private static async Task<(int Code, string Output, string Error)> RunAsync(string input, string? initialScript = null)
    {
        using var output = new StringWriter();
        using var error = new StringWriter();
        using var reader = new StringReader(input);
        using var session = new InteractiveSession(output, error);

        var code = await session.RunAsync(reader, initialScript);
        return (code, output.ToString(), error.ToString());
    }

    [Fact]
    public async Task Load_ThenInvokeWithQualifiedName_PrintsResult()
    {
        var (code, output, error) = await RunAsync(
            $"""
             load "{BasicScript}" basic
             basic.Invoke BasicSample.Add 2 3
             exit
             """);

        Assert.Equal(0, code);
        Assert.Contains("已加载", output);
        Assert.Contains("=> 7", output);
        Assert.Empty(error);
    }

    [Fact]
    public async Task Invoke_CanOmitInvokeKeyword()
    {
        var (_, output, _) = await RunAsync(
            $"""
             load "{BasicScript}" basic
             basic.BasicSample.Add 10 5
             exit
             """);

        Assert.Contains("=> 25", output);
    }

    [Fact]
    public async Task ObjectCommand_CreatesInstanceWithDefaultNameAndInvokesWithArguments()
    {
        var (_, output, error) = await RunAsync(
            $"""
             load "{InstanceScript}" inst
             obj inst Counter 10
             counter.Add 5
             exit
             """);

        Assert.Contains("已创建对象 Counter → counter", output);
        Assert.Contains("=> 15", output);
        Assert.Empty(error);
    }

    [Fact]
    public async Task FuncCommand_CreatesMethodHandleAndInvokeRunsIt()
    {
        var (_, output, _) = await RunAsync(
            $"""
             load "{InstanceScript}" inst
             func inst InstanceSample.Run
             run.Invoke
             exit
             """);

        Assert.Contains("已创建方法 InstanceSample.Run → run", output);
        Assert.Contains("=> 15", output);
    }

    [Fact]
    public async Task Invoke_StoresReturnValueInResultAndFailureInError()
    {
        var (_, output, error) = await RunAsync(
            $"""
             load "{BasicScript}" main
             main.Invoke BasicSample.Add 1 2
             vars
             main.Invoke BasicSample.Missing
             vars
             exit
             """);

        Assert.Contains("=> 4", output);
        Assert.Contains("$result : Int32", output);
        Assert.Contains("$error : Exception(ScriptInvocationException)", output);
        Assert.Contains("未找到公开方法", error);
    }

    [Fact]
    public async Task ResultVariable_CanBePassedAsArgument()
    {
        var (_, output, _) = await RunAsync(
            $"""
             load "{InstanceScript}" inst
             obj inst Counter 10
             counter.Add 5
             counter.Add $result
             exit
             """);

        Assert.Contains("=> 15", output);
        Assert.Contains("=> 30", output);
    }

    [Fact]
    public async Task InvalidCommands_ReportErrorsAndKeepSessionAlive()
    {
        var (code, output, error) = await RunAsync(
            $"""
             nosuch.Invoke A
             load "{BasicScript}" main
             main.Invoke BasicSample.Add 1 1
             exit
             """);

        Assert.Equal(0, code);
        Assert.Contains("未找到临时变量: nosuch", error);
        Assert.Contains("=> 3", output);
    }

    [Fact]
    public async Task Exit_StopsProcessingFollowingLines()
    {
        var (code, output, _) = await RunAsync(
            $"""
             load "{BasicScript}" main
             exit
             load "{BasicScript}" never
             """);

        Assert.Equal(0, code);
        Assert.DoesNotContain("never", output);
    }

    [Fact]
    public async Task InitialScript_IsLoadedBeforeReadingInput()
    {
        var (code, output, _) = await RunAsync(
            """
            main.Invoke BasicSample.Add 1 2
            exit
            """,
            BasicScript);

        Assert.Equal(0, code);
        Assert.Contains("=> 4", output);
    }

    [Fact]
    public async Task InitialScript_WhenMissing_ReturnsOne()
    {
        using var temp = new TempDirectory();
        var missing = Path.Combine(temp.Path, "missing.scs");

        var (code, _, error) = await RunAsync("exit\n", missing);

        Assert.Equal(1, code);
        Assert.Contains("错误", error);
    }

    [Fact]
    public async Task Remove_DropsVariableAndLaterCallsFail()
    {
        var (_, output, error) = await RunAsync(
            $"""
             load "{InstanceScript}" inst
             obj inst Counter
             rm counter
             counter.Add 1
             exit
             """);

        Assert.Contains("已移除 counter", output);
        Assert.Contains("未找到临时变量: counter", error);
    }

    [Fact]
    public async Task Vars_WithNoVariables_PrintsHint()
    {
        var (_, output, _) = await RunAsync("vars\nexit\n");

        Assert.Contains("没有临时变量", output);
    }

    [Fact]
    public void Tokenizer_HandlesQuotesAndWhitespace()
    {
        var tokens = CommandLineTokenizer.Tokenize("""load "a b.scs" main""");

        Assert.Equal(["load", "a b.scs", "main"], tokens);
    }
}
