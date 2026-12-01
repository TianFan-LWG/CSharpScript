using System.Text;

namespace CSharpScript.Preprocessing;

public static class SourcePreprocessor
{
    public static PreprocessResult Preprocess(string source)
    {
        ArgumentNullException.ThrowIfNull(source);

        var imports = new List<ImportStatement>();
        var buffer = new StringBuilder(source.Length);
        var line = 1;
        var column = 1;
        var i = 0;

        while (i < source.Length)
        {
            var c = source[i];

            if (c == '/' && i + 1 < source.Length && source[i + 1] == '/')
            {
                var end = FindLineEnd(source, i + 2);
                Copy(source, i, end, buffer, ref line, ref column);
                i = end;
                continue;
            }

            if (c == '/' && i + 1 < source.Length && source[i + 1] == '*')
            {
                var end = FindBlockCommentEnd(source, i + 2);
                Copy(source, i, end, buffer, ref line, ref column);
                i = end;
                continue;
            }

            if (c == '@' && i + 1 < source.Length && source[i + 1] == '"')
            {
                var end = FindVerbatimStringEnd(source, i + 2);
                Copy(source, i, end, buffer, ref line, ref column);
                i = end;
                continue;
            }

            if (c == '"')
            {
                var quotes = 1;
                while (i + quotes < source.Length && source[i + quotes] == '"')
                {
                    quotes++;
                }

                var end = quotes >= 3
                    ? FindRawStringEnd(source, i + quotes, quotes)
                    : FindStringEnd(source, i + 1);
                Copy(source, i, end, buffer, ref line, ref column);
                i = end;
                continue;
            }

            if (c == '\'')
            {
                var end = FindCharEnd(source, i + 1);
                Copy(source, i, end, buffer, ref line, ref column);
                i = end;
                continue;
            }

            if (IsIdentifierStart(c))
            {
                var end = i + 1;
                while (end < source.Length && IsIdentifierPart(source[end]))
                {
                    end++;
                }

                if (source.AsSpan(i, end - i).SequenceEqual("import") &&
                    TryParseImport(source, end, out var path, out var importEnd))
                {
                    imports.Add(new ImportStatement(path, line, column));
                    AppendBlanks(source, i, importEnd, buffer);
                    Advance(source, i, importEnd, ref line, ref column);
                    i = importEnd;
                    continue;
                }

                Copy(source, i, end, buffer, ref line, ref column);
                i = end;
                continue;
            }

            buffer.Append(c);
            if (c == '\n')
            {
                line++;
                column = 1;
            }
            else
            {
                column++;
            }

            i++;
        }

        return new PreprocessResult(buffer.ToString(), imports);
    }

    private static bool TryParseImport(string source, int start, out string path, out int end)
    {
        path = string.Empty;
        end = start;

        var i = SkipWhitespace(source, start);
        var verbatim = i + 1 < source.Length && source[i] == '@' && source[i + 1] == '"';
        if (i >= source.Length || (!verbatim && source[i] != '"'))
        {
            return false;
        }

        var value = new StringBuilder();
        var position = verbatim ? i + 2 : i + 1;
        var closed = false;

        while (position < source.Length)
        {
            var c = source[position];
            if (verbatim)
            {
                if (c == '"')
                {
                    if (position + 1 < source.Length && source[position + 1] == '"')
                    {
                        value.Append('"');
                        position += 2;
                        continue;
                    }

                    closed = true;
                    position++;
                    break;
                }

                value.Append(c);
                position++;
                continue;
            }

            if (c == '\\')
            {
                if (position + 1 >= source.Length)
                {
                    return false;
                }

                value.Append(Unescape(source[position + 1]));
                position += 2;
                continue;
            }

            if (c == '"')
            {
                closed = true;
                position++;
                break;
            }

            if (c is '\r' or '\n')
            {
                return false;
            }

            value.Append(c);
            position++;
        }

        if (!closed || value.Length == 0)
        {
            return false;
        }

        var semicolon = SkipWhitespace(source, position);
        if (semicolon >= source.Length || source[semicolon] != ';')
        {
            return false;
        }

        path = value.ToString();
        end = semicolon + 1;
        return true;
    }

    private static int SkipWhitespace(string source, int i)
    {
        while (i < source.Length && char.IsWhiteSpace(source[i]))
        {
            i++;
        }

        return i;
    }

    private static char Unescape(char c) => c switch
    {
        'n' => '\n',
        'r' => '\r',
        't' => '\t',
        '0' => '\0',
        _ => c
    };

    private static int FindLineEnd(string source, int i)
    {
        while (i < source.Length && source[i] != '\n' && source[i] != '\r')
        {
            i++;
        }

        return i;
    }

    private static int FindBlockCommentEnd(string source, int i)
    {
        while (i + 1 < source.Length)
        {
            if (source[i] == '*' && source[i + 1] == '/')
            {
                return i + 2;
            }

            i++;
        }

        return source.Length;
    }

    private static int FindStringEnd(string source, int i)
    {
        while (i < source.Length)
        {
            if (source[i] == '\\')
            {
                i += 2;
                continue;
            }

            if (source[i] == '"')
            {
                return i + 1;
            }

            if (source[i] is '\r' or '\n')
            {
                return i;
            }

            i++;
        }

        return source.Length;
    }

    private static int FindCharEnd(string source, int i)
    {
        while (i < source.Length)
        {
            if (source[i] == '\\')
            {
                i += 2;
                continue;
            }

            if (source[i] == '\'')
            {
                return i + 1;
            }

            if (source[i] is '\r' or '\n')
            {
                return i;
            }

            i++;
        }

        return source.Length;
    }

    private static int FindVerbatimStringEnd(string source, int i)
    {
        while (i < source.Length)
        {
            if (source[i] == '"')
            {
                if (i + 1 < source.Length && source[i + 1] == '"')
                {
                    i += 2;
                    continue;
                }

                return i + 1;
            }

            i++;
        }

        return source.Length;
    }

    private static int FindRawStringEnd(string source, int i, int quotes)
    {
        while (i + quotes <= source.Length)
        {
            if (source[i] == '"')
            {
                var count = 0;
                while (i + count < source.Length && source[i + count] == '"')
                {
                    count++;
                }

                if (count == quotes)
                {
                    return i + quotes;
                }

                i += count;
                continue;
            }

            i++;
        }

        return source.Length;
    }

    private static void Copy(string source, int start, int end, StringBuilder buffer, ref int line, ref int column)
    {
        buffer.Append(source, start, end - start);
        Advance(source, start, end, ref line, ref column);
    }

    private static void AppendBlanks(string source, int start, int end, StringBuilder buffer)
    {
        for (var i = start; i < end; i++)
        {
            buffer.Append(source[i] is '\r' or '\n' ? source[i] : ' ');
        }
    }

    private static void Advance(string source, int start, int end, ref int line, ref int column)
    {
        for (var i = start; i < end; i++)
        {
            if (source[i] == '\n')
            {
                line++;
                column = 1;
            }
            else
            {
                column++;
            }
        }
    }

    private static bool IsIdentifierStart(char c) => char.IsLetter(c) || c == '_' || c == '@';

    private static bool IsIdentifierPart(char c) => char.IsLetterOrDigit(c) || c == '_';
}
