using System.Text;

namespace CSharpScript.Cli;

/// <summary>
/// 把交互模式下的一行输入切成参数，支持单双引号包裹含空格的内容。
/// </summary>
public static class CommandLineTokenizer
{
    public static IReadOnlyList<string> Tokenize(string line)
    {
        ArgumentNullException.ThrowIfNull(line);

        var tokens = new List<string>();
        var buffer = new StringBuilder();
        var hasToken = false;
        var quote = '\0';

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
                quote = ch;
                hasToken = true;
                continue;
            }

            if (char.IsWhiteSpace(ch))
            {
                if (hasToken)
                {
                    tokens.Add(buffer.ToString());
                    buffer.Clear();
                    hasToken = false;
                }

                continue;
            }

            buffer.Append(ch);
            hasToken = true;
        }

        if (hasToken)
        {
            tokens.Add(buffer.ToString());
        }

        return tokens;
    }
}
