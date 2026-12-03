using System.Globalization;

namespace CSharpScript.Cli;

public enum CliMode
{
    /// <summary>执行一次函数调用后退出。</summary>
    Execute,

    /// <summary>进入交互模式，可选先加载一个脚本。</summary>
    Interactive,

    /// <summary>打印用法。</summary>
    Help
}

public sealed record CliCommand(string ScriptPath, string FunctionName, IReadOnlyList<object> Arguments);

public sealed record CliInvocation(CliMode Mode, CliCommand? Command = null, string? ScriptPath = null);

public static class CliArgumentsParser
{
    public static CliInvocation Parse(string[] args)
    {
        ArgumentNullException.ThrowIfNull(args);

        if (args.Length == 0)
        {
            return new CliInvocation(CliMode.Interactive);
        }

        if (args.Length == 1)
        {
            return args[0] is "--help" or "-h"
                ? new CliInvocation(CliMode.Help)
                : new CliInvocation(CliMode.Interactive, ScriptPath: args[0]);
        }

        var arguments = args.Skip(2).Select(ConvertArgument).ToArray();
        return new CliInvocation(CliMode.Execute, new CliCommand(args[0], args[1], arguments));
    }

    /// <summary>
    /// 把命令行字面量转成最贴近的类型：整数、长整数、浮点、布尔，其余按字符串。
    /// </summary>
    public static object ConvertArgument(string value)
    {
        ArgumentNullException.ThrowIfNull(value);

        if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var integer))
        {
            return integer;
        }

        if (long.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var longValue))
        {
            return longValue;
        }

        if (double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var number))
        {
            return number;
        }

        if (bool.TryParse(value, out var boolean))
        {
            return boolean;
        }

        return value;
    }
}
