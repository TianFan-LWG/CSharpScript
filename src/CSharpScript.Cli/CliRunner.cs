using System.Globalization;
using CSharpScript.Exceptions;

namespace CSharpScript.Cli;

public static class CliRunner
{
    public const string Usage = "用法: CSharpScript.Cli <脚本.scs> <函数名> [参数...]";

    public static async Task<int> RunAsync(string[] args, TextWriter output, TextWriter error)
    {
        if (!CliArgumentsParser.TryParse(args, out var command, out var message))
        {
            await error.WriteLineAsync(message == "help" ? Usage : $"错误: {message}\n{Usage}");
            return message == "help" ? 0 : 2;
        }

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
