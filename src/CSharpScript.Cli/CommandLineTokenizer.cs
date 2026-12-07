using System.Text;

namespace CSharpScript.Cli;

public enum CommandTokenQuote
{
    /// <summary>未被引号包裹。</summary>
    None,

    /// <summary>被单引号包裹，只用于分组，不表示字符串字面量。</summary>
    Single,

    /// <summary>被双引号包裹，表示字符串字面量。</summary>
    Double
}

public readonly record struct CommandToken(string Text, CommandTokenQuote Quote)
{
    public bool IsStringLiteral => Quote == CommandTokenQuote.Double;
}

/// <summary>
/// 把交互模式下的一行输入切成参数，支持单双引号包裹含空格的内容。
/// 引号种类会被记录下来，供调用参数区分字符串字面量与变量名。
/// </summary>
public static class CommandLineTokenizer
{
    public static IReadOnlyList<CommandToken> Tokenize(string line)
    {
        ArgumentNullException.ThrowIfNull(line);

        var tokens = new List<CommandToken>();
        var buffer = new StringBuilder();
        var hasToken = false;
        var quote = '\0';
        var quoteKind = CommandTokenQuote.None;

        foreach (var ch in line)
        {
            if (quote != '\0')
            {
                if (ch == quote)
                {
                    quote = '\0';
                }
                else
                {
                    buffer.Append(ch);
                }

                continue;
            }

            if (ch is '"' or '\'')
            {
                if (!hasToken)
                {
                    quoteKind = ch == '"' ? CommandTokenQuote.Double : CommandTokenQuote.Single;
                }

                quote = ch;
                hasToken = true;
                continue;
            }

            if (char.IsWhiteSpace(ch))
            {
                if (hasToken)
                {
                    tokens.Add(new CommandToken(buffer.ToString(), quoteKind));
                    buffer.Clear();
                    hasToken = false;
                    quoteKind = CommandTokenQuote.None;
                }

                continue;
            }

            buffer.Append(ch);
            hasToken = true;
        }

        if (hasToken)
        {
            tokens.Add(new CommandToken(buffer.ToString(), quoteKind));
        }

        return tokens;
    }
}
