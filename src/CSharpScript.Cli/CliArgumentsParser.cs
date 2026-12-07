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
    public static object ConvertArgument(string value) =>
        TryConvertLiteral(value, out var result) ? result : value;

    /// <summary>
    /// 只识别数字与布尔字面量，其余返回 false 并把原值放回 <paramref name="result"/>。
    /// 交互模式用它区分"字面量"与"临时变量名"。
    /// </summary>
    public static bool TryConvertLiteral(string value, out object result)
    {
        ArgumentNullException.ThrowIfNull(value);

        if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var integer))
        {
            result = integer;
            return true;
        }

        if (long.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var longValue))
        {
            result = longValue;
            return true;
        }

        if (double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var number))
        {
            result = number;
            return true;
        }

        if (bool.TryParse(value, out var boolean))
        {
            result = boolean;
            return true;
        }

        result = value;
        return false;
    }
}
