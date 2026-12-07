using System.Text;
using CSharpScript.Cli;

namespace CSharpScript.Tests.Cli;

public class CliRunnerTests
{
    [Fact]
    public void Parse_SeparatesExecuteInteractiveAndHelp()
    {
        var execute = CliArgumentsParser.Parse(["main.scs", "Add", "2", "true", "hello"]);
        Assert.Equal(CliMode.Execute, execute.Mode);
        Assert.Equal("main.scs", execute.Command!.ScriptPath);
        Assert.Equal("Add", execute.Command.FunctionName);
        Assert.Equal([2, true, "hello"], execute.Command.Arguments);

        var interactive = CliArgumentsParser.Parse([]);
        Assert.Equal(CliMode.Interactive, interactive.Mode);
        Assert.Null(interactive.ScriptPath);

        var withScript = CliArgumentsParser.Parse(["main.scs"]);
        Assert.Equal(CliMode.Interactive, withScript.Mode);
        Assert.Equal("main.scs", withScript.ScriptPath);

        Assert.Equal(CliMode.Help, CliArgumentsParser.Parse(["--help"]).Mode);
        Assert.Equal(CliMode.Help, CliArgumentsParser.Parse(["-h"]).Mode);
    }

    [Fact]
    public async Task Run_WithScriptOnly_EntersInteractiveMode()
    {
        using var output = new StringWriter();
        using var error = new StringWriter();
        using var input = new StringReader("$main.Invoke BasicSample.Add 1 2\nexit\n");
        var script = Path.Combine(RepoPaths.Root, "samples/basic/main.scs");

        var code = await CliRunner.RunAsync([script], output, error, input);

        Assert.Equal(0, code);
        Assert.Contains("=> 4", output.ToString());
        Assert.Empty(error.ToString());
    }

    [Fact]
    public async Task Run_WithNoArguments_EntersInteractiveMode()
    {
        using var output = new StringWriter();
        using var error = new StringWriter();
        using var input = new StringReader("help\nexit\n");

        var code = await CliRunner.RunAsync([], output, error, input);

        Assert.Equal(0, code);
        Assert.Contains("交互模式命令", output.ToString());
    }

    [Fact]
    public async Task Run_HelpPrintsUsageAndReturnsZero()
    {
        var output = new StringWriter();
        var error = new StringWriter();

        var code = await CliRunner.RunAsync(["--help"], output, error);

        Assert.Equal(0, code);
        Assert.Contains("用法", error.ToString());
    }

    [Fact]
    public async Task Run_InvokesBasicSampleWithImport()
    {
        using var output = new StringWriter();
        using var error = new StringWriter();
        var script = Path.Combine(RepoPaths.Root, "samples/basic/main.scs");

        var code = await CliRunner.RunAsync([script, "BasicSample.Add", "2", "3"], output, error);

        Assert.Equal(0, code);
        Assert.Equal("7", output.ToString().Trim());
        Assert.Empty(error.ToString());
    }

    [Theory]
    [InlineData("Features.Generic", "7")]
    [InlineData("Features.Delegate", "42")]
    [InlineData("Features.Event", "1")]
    [InlineData("Features.Async", "42")]
    public async Task Run_InvokesFeatureSamples(string function, string expected)
    {
        using var output = new StringWriter();
        using var error = new StringWriter();
        var script = Path.Combine(RepoPaths.Root, "samples/features/main.scs");

        var code = await CliRunner.RunAsync([script, function], output, error);

        Assert.Equal(0, code);
        Assert.Equal(expected, output.ToString().Trim());
    }

    [Fact]
    public async Task Run_InvokesSampleThatCreatesScriptClassInstance()
    {
        using var output = new StringWriter();
        using var error = new StringWriter();
        var script = Path.Combine(RepoPaths.Root, "samples/instance/main.scs");

        var code = await CliRunner.RunAsync([script, "InstanceSample.Run"], output, error);

        Assert.Equal(0, code);
        Assert.Equal("15", output.ToString().Trim());
    }

    [Fact]
    public async Task Run_InvokesSampleUsingHostVariableBridge()
    {
        using var output = new StringWriter();
        using var error = new StringWriter();
        var script = Path.Combine(RepoPaths.Root, "samples/host-variables/main.scs");

        var code = await CliRunner.RunAsync([script, "HostVarsSample.Run"], output, error);

        Assert.Equal(0, code);
        Assert.Equal("7", output.ToString().Trim());
    }

    [Fact]
    public async Task Run_ReportsCompilationErrorsAndReturnsOne()
    {
        using var temp = new TempDirectory();
        var script = temp.Write("broken.scs", "class Bad { int X = \"oops\"; }");
        using var output = new StringWriter();
        using var error = new StringWriter();

        var code = await CliRunner.RunAsync([script, "Add", "1", "2"], output, error);

        Assert.Equal(1, code);
        Assert.Contains("脚本编译失败", error.ToString());
    }

    [Fact]
    public async Task Run_ReportsInvocationErrorsAndReturnsOne()
    {
        using var output = new StringWriter();
        using var error = new StringWriter();
        var script = Path.Combine(RepoPaths.Root, "samples/basic/main.scs");

        var code = await CliRunner.RunAsync([script, "BasicSample.Missing"], output, error);

        Assert.Equal(1, code);
        Assert.Contains("未找到公开方法", error.ToString());
    }
}
