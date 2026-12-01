using System.Globalization;

namespace CSharpScript.Cli;

public sealed record CliCommand(string ScriptPath, string FunctionName, IReadOnlyList<object> Arguments);

public static class CliArgumentsParser
{
    public static bool TryParse(string[] args, out CliCommand command, out string error)
    {
        command = null!;
        error = string.Empty;

        if (args.Length == 1 && args[0] is "--help" or "-h")
        {
            error = "help";
            return false;
        }

        if (args.Length < 2)
        {
            error = "缺少参数：需要提供脚本文件与函数名";
            return false;
        }

        var arguments = new List<object>();
        foreach (var arg in args.Skip(2))
        {
            arguments.Add(ConvertArgument(arg));
        }

        command = new CliCommand(args[0], args[1], arguments);
        return true;
    }

    private static object ConvertArgument(string value)
    {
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
