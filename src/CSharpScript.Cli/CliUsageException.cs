namespace CSharpScript.Cli;

/// <summary>
/// 交互模式下的用法错误：命令参数不对、变量不存在等，只提示不退出。
/// </summary>
public sealed class CliUsageException(string message) : Exception(message);
