using System.Text;
using CSharpScript.Cli;

namespace CSharpScript.Tests.Cli;

public class CliRunnerTests
{
    [Fact]
    public void Parse_ConvertsArgumentsAndRejectsMissingOnes()
    {
        Assert.True(CliArgumentsParser.TryParse(["main.scs", "Add", "2", "true", "hello"], out var command, out _));
        Assert.Equal("main.scs", command.ScriptPath);
        Assert.Equal("Add", command.FunctionName);
        Assert.Equal([2, true, "hello"], command.Arguments);

        Assert.False(CliArgumentsParser.TryParse(["main.scs"], out _, out var error));
        Assert.Contains("缺少参数", error);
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
