using System.Globalization;
using CSharpScript.Exceptions;

namespace CSharpScript.Cli;

public static class CliRunner
{
    public const string Usage =
        """
        用法:
          CSharpScript.Cli <脚本.scs> <函数名> [参数...]   执行一次函数调用
          CSharpScript.Cli                                进入交互模式
          CSharpScript.Cli <脚本.scs>                     加载脚本后进入交互模式

        交互模式下输入 help 查看命令，exit 退出。
        """;

    public static async Task<int> RunAsync(string[] args, TextWriter output, TextWriter error, TextReader? input = null)
    {
        var invocation = CliArgumentsParser.Parse(args);

        switch (invocation.Mode)
        {
            case CliMode.Help:
                await error.WriteLineAsync(Usage);
                return 0;

            case CliMode.Interactive:
                using (var session = new InteractiveSession(output, error))
                {
                    return await session.RunAsync(input ?? Console.In, invocation.ScriptPath);
                }

            default:
                return await ExecuteAsync(invocation.Command!, output, error);
        }
    }

    private static async Task<int> ExecuteAsync(CliCommand command, TextWriter output, TextWriter error)
    {
        try
        {
            using var engine = new ScriptEngine();
            using var script = await engine.LoadFileAsync(command.ScriptPath);
            var result = script.Invoke(command.FunctionName, command.Arguments.Cast<object?>().ToArray());

            if (result is Task task)
            {
                await task;
                result = task.GetType().GetProperty("Result")?.GetValue(task);
            }

            if (result is not null)
            {
                await output.WriteLineAsync(Convert.ToString(result, CultureInfo.InvariantCulture));
            }

            return 0;
        }
        catch (Exception exception) when (exception is ScriptCompilationException or ScriptImportException or ScriptInvocationException)
        {
            await error.WriteLineAsync($"错误: {exception.Message}");
            return 1;
        }
    }
}
