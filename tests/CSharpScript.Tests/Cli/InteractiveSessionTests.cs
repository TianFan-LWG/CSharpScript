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
    public async Task ObjectCommand_NamesVariableFromFirstArgumentAndInvokesWithArguments()
    {
        var (_, output, error) = await RunAsync(
            $"""
             load "{InstanceScript}" inst
             obj $counter inst Counter 10
             $counter.Add 5
             exit
             """);

        Assert.Contains("已创建对象 Counter → $counter", output);
        Assert.Contains("=> 15", output);
        Assert.Empty(error);
    }

    [Fact]
    public async Task FuncCommand_CreatesMethodHandleAndInvokeRunsIt()
    {
        var (_, output, _) = await RunAsync(
            $"""
             load "{InstanceScript}" inst
             func $run inst InstanceSample.Run
             $run.Invoke
             exit
             """);

        Assert.Contains("已创建方法 InstanceSample.Run → $run", output);
        Assert.Contains("=> 15", output);
    }

    [Fact]
    public async Task ObjectAndFuncCommands_RequireExplicitVariableName()
    {
        var (_, _, error) = await RunAsync(
            $"""
             load "{InstanceScript}" inst
             obj inst Counter
             func inst InstanceSample.Run
             vars
             exit
             """);

        Assert.Contains("用法: obj <变量名> <脚本变量> <类型名>", error);
        Assert.Contains("用法: func <变量名> <脚本变量> <类型名.方法名>", error);
    }

    [Fact]
    public async Task ObjectCommand_RejectsInvalidVariableName()
    {
        var (_, _, error) = await RunAsync(
            $"""
             load "{InstanceScript}" inst
             obj 1bad inst Counter
             obj load inst Counter
             exit
             """);

        Assert.Contains("变量名无效: 1bad", error);
        Assert.Contains("变量名不能与命令同名: load", error);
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
             obj $counter inst Counter 10
             $counter.Add 5
             $counter.Add $result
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
            $main.Invoke BasicSample.Add 1 2
            exit
            """,
            BasicScript);

        Assert.Equal(0, code);
        Assert.Contains("=> 4", output);
    }

    [Fact]
    public async Task Load_UsesDollarPrefixedFileNameAsDefaultName()
    {
        var (_, output, _) = await RunAsync(
            $"""
             load "{BasicScript}"
             vars
             exit
             """);

        Assert.Contains("→ $main", output);
        Assert.Contains("$main : Script(", output);
    }

    [Fact]
    public async Task Load_DeduplicatesRepeatedDefaultName()
    {
        var (_, output, _) = await RunAsync(
            $"""
             load "{BasicScript}"
             load "{BasicScript}"
             vars
             exit
             """);

        Assert.Contains("→ $main2", output);
        Assert.Contains("$main : Script(", output);
        Assert.Contains("$main2 : Script(", output);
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
             obj $counter inst Counter
             rm $counter
             $counter.Add 1
             exit
             """);

        Assert.Contains("已移除 $counter", output);
        Assert.Contains("未找到临时变量: $counter", error);
    }

    [Fact]
    public async Task Vars_WithNoVariables_PrintsHint()
    {
        var (_, output, _) = await RunAsync("vars\nexit\n");

        Assert.Contains("没有临时变量", output);
    }

    [Fact]
    public void Tokenizer_RecordsQuotesAndGroupsWhitespace()
    {
        var tokens = CommandLineTokenizer.Tokenize("""load "a b.scs" main""");

        Assert.Equal(["load", "a b.scs", "main"], tokens.Select(token => token.Text));
        Assert.Equal(CommandTokenQuote.None, tokens[0].Quote);
        Assert.Equal(CommandTokenQuote.Double, tokens[1].Quote);
        Assert.True(tokens[1].IsStringLiteral);
    }

    [Fact]
    public void Tokenizer_SingleQuoteOnlyGroups()
    {
        var tokens = CommandLineTokenizer.Tokenize("echo 'a b'");

        Assert.Equal("a b", tokens[1].Text);
        Assert.False(tokens[1].IsStringLiteral);
    }

    private static string WriteKit(TempDirectory temp) => temp.Write(
        "kit.scs",
        """
        public static class Kit
        {
            public static int Sum(int a, int b) => a + b;

            public static string Echo(string text) => text;

            public static string Kind(object value) => value is null ? "null" : value.GetType().Name;
        }
        """);

    [Fact]
    public async Task StringArgument_RequiresDoubleQuotes()
    {
        using var temp = new TempDirectory();
        var kit = WriteKit(temp);
        var (_, output, error) = await RunAsync(
            $"""
             load "{kit}" k
             k.Invoke Kit.Echo "hello world"
             k.Invoke Kit.Echo hello
             exit
             """);

        Assert.Contains("=> \"hello world\"", output);
        Assert.Contains("未找到临时变量: hello", error);
    }

    [Fact]
    public async Task LiteralArguments_AreNumbersAndBooleansOnly()
    {
        using var temp = new TempDirectory();
        var kit = WriteKit(temp);
        var (_, output, _) = await RunAsync(
            $"""
             load "{kit}" k
             k.Invoke Kit.Kind 123
             k.Invoke Kit.Kind "123"
             k.Invoke Kit.Kind true
             k.Invoke Kit.Kind 1.5
             exit
             """);

        Assert.Contains("=> \"Int32\"", output);
        Assert.Contains("=> \"String\"", output);
        Assert.Contains("=> \"Boolean\"", output);
        Assert.Contains("=> \"Double\"", output);
    }

    [Fact]
    public async Task MoveCommand_AssignsVariableAndPassesItAsArgument()
    {
        using var temp = new TempDirectory();
        var kit = WriteKit(temp);
        var (_, output, error) = await RunAsync(
            $"""
             load "{kit}" k
             k.Invoke Kit.Sum 1 2
             mov total $result
             k.Invoke Kit.Kind total
             mov copy total
             k.Invoke Kit.Sum copy 10
             vars
             exit
             """);

        Assert.Contains("已赋值 total = Int32", output);
        Assert.Contains("=> \"Int32\"", output);
        Assert.Contains("=> 13", output);
        Assert.Contains("total : Int32", output);
        Assert.Contains("copy : Int32", output);
        Assert.Empty(error);
    }

    [Fact]
    public async Task MoveCommand_StoresQuotedString()
    {
        using var temp = new TempDirectory();
        var kit = WriteKit(temp);
        var (_, output, _) = await RunAsync(
            $"""
             load "{kit}" k
             mov greeting "hi there"
             k.Invoke Kit.Echo greeting
             exit
             """);

        Assert.Contains("已赋值 greeting = String", output);
        Assert.Contains("=> \"hi there\"", output);
    }

    [Fact]
    public async Task MoveCommand_AliasesScriptObject()
    {
        var (_, output, _) = await RunAsync(
            $"""
             load "{InstanceScript}" inst
             obj $counter inst Counter 10
             mov c $counter
             c.Add 5
             $counter.Add $result
             exit
             """);

        Assert.Contains("已赋值 c = Object(Counter)", output);
        Assert.Contains("=> 15", output);
        Assert.Contains("=> 30", output);
    }

    [Fact]
    public async Task MoveCommand_AcceptsDollarPrefixedTarget()
    {
        using var temp = new TempDirectory();
        var kit = WriteKit(temp);
        var (_, output, error) = await RunAsync(
            $"""
             load "{kit}" k
             k.Invoke Kit.Sum 1 2
             mov $total $result
             k.Invoke Kit.Sum $total 10
             exit
             """);

        Assert.Contains("已赋值 $total = Int32", output);
        Assert.Contains("=> 13", output);
        Assert.Empty(error);
    }

    [Fact]
    public async Task MoveCommand_RejectsInvalidTargetName()
    {
        var (_, _, error) = await RunAsync("mov 1bad 1\nexit\n");

        Assert.Contains("变量名无效", error);
    }

    [Fact]
    public async Task Print_OutputsScalarStringAndHandleValues()
    {
        var (_, output, error) = await RunAsync(
            $"""
             load "{InstanceScript}"
             obj $counter $main Counter 10
             func $run $main InstanceSample.Run
             $counter.Add 5
             mov $greeting "hi there"
             print $result
             print $greeting
             print $counter
             print $main
             exit
             """);

        Assert.Contains("$result = 15", output);
        Assert.Contains("$greeting = \"hi there\"", output);
        Assert.Contains("$counter = Object(", output);
        Assert.Contains("$main = Script(", output);
        Assert.Empty(error);
    }

    [Fact]
    public async Task Print_ResolvesNameWithoutDollarPrefix()
    {
        var (_, output, _) = await RunAsync(
            $"""
             load "{InstanceScript}"
             obj $counter $main Counter 10
             $counter.Add 5
             print counter result
             exit
             """);

        Assert.Contains("$counter = Object(", output);
        Assert.Contains("$result = 15", output);
    }

    [Fact]
    public async Task Print_PrintsExceptionMessageForErrorVariable()
    {
        var (_, output, _) = await RunAsync(
            $"""
             load "{BasicScript}"
             $main.Invoke BasicSample.Missing
             print error
             exit
             """);

        Assert.Contains("$error = ScriptInvocationException: ", output);
    }

    [Fact]
    public async Task Print_UnknownVariableReportsErrorWithoutPartialOutput()
    {
        var (_, output, error) = await RunAsync(
            $"""
             load "{BasicScript}"
             print $main nosuch
             exit
             """);

        Assert.Contains("未找到临时变量: nosuch", error);
        Assert.DoesNotContain("$main = Script(", output);
    }

    [Fact]
    public async Task Print_WithoutArgumentReportsUsage()
    {
        var (_, _, error) = await RunAsync("print\nexit\n");

        Assert.Contains("用法: print <变量名> [变量名...]", error);
    }
}
