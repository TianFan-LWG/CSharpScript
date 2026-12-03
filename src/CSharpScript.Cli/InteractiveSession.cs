using System.Globalization;
using System.Text;

namespace CSharpScript.Cli;

/// <summary>
/// 交互模式：逐行读取命令，把加载的脚本、脚本对象与方法句柄保存在临时变量表中，
/// 之后用 <c>变量.成员 参数...</c> 的形式调用。
/// 每次调用成功后返回值写入 <c>$result</c>，失败时异常写入 <c>$error</c>。
/// </summary>
public sealed class InteractiveSession : IDisposable
{
    public const string ResultVariable = "$result";
    public const string ErrorVariable = "$error";

    private const string Prompt = "> ";

    private static readonly HashSet<string> ReservedNames = new(StringComparer.Ordinal)
    {
        "load", "obj", "func", "vars", "rm", "del", "help", "exit", "quit"
    };

    private readonly ScriptEngine _engine = new();
    private readonly Dictionary<string, object?> _variables = new(StringComparer.Ordinal);
    private readonly TextWriter _output;
    private readonly TextWriter _error;

    public InteractiveSession(TextWriter output, TextWriter error)
    {
        _output = output ?? throw new ArgumentNullException(nameof(output));
        _error = error ?? throw new ArgumentNullException(nameof(error));
    }

    /// <summary>
    /// 运行交互循环。<paramref name="initialScript"/> 非空时先加载该脚本，
    /// 加载失败直接返回 1，不进入循环。
    /// </summary>
    public async Task<int> RunAsync(TextReader input, string? initialScript = null)
    {
        ArgumentNullException.ThrowIfNull(input);

        if (initialScript is not null)
        {
            try
            {
                LoadScript(initialScript, null);
            }
            catch (Exception exception)
            {
                await _error.WriteLineAsync($"错误: {exception.Message}");
                return 1;
            }
        }

        while (true)
        {
            await _output.WriteAsync(Prompt);
            await _output.FlushAsync();

            var line = await input.ReadLineAsync();
            if (line is null)
            {
                await _output.WriteLineAsync();
                return 0;
            }

            var trimmed = line.Trim();
            if (trimmed.Length == 0)
            {
                continue;
            }

            bool keepRunning;
            try
            {
                keepRunning = await ExecuteLineAsync(trimmed);
            }
            catch (Exception exception)
            {
                await _error.WriteLineAsync($"错误: {exception.Message}");
                continue;
            }

            if (!keepRunning)
            {
                return 0;
            }
        }
    }

    private async Task<bool> ExecuteLineAsync(string line)
    {
        var tokens = CommandLineTokenizer.Tokenize(line);
        if (tokens.Count == 0)
        {
            return true;
        }

        return tokens[0] switch
        {
            "exit" or "quit" => false,
            "help" or "?" => PrintHelp(),
            "load" => Load(tokens),
            "obj" => CreateObject(tokens),
            "func" => CreateMethod(tokens),
            "vars" => ListVariables(),
            "rm" or "del" => Remove(tokens),
            _ => await InvokeMemberAsync(tokens)
        };
    }

    private bool Load(IReadOnlyList<string> tokens)
    {
        if (tokens.Count is < 2 or > 3)
        {
            throw new CliUsageException("用法: load <脚本路径> [变量名]");
        }

        var name = LoadScript(tokens[1], tokens.Count == 3 ? tokens[2] : null);
        _output.WriteLine($"已加载 {tokens[1]} → {name}");
        return true;
    }

    private string LoadScript(string path, string? explicitName)
    {
        var script = _engine.LoadFile(path);
        return Assign(explicitName, DefaultScriptName(path), script);
    }

    private bool CreateObject(IReadOnlyList<string> tokens)
    {
        var (positional, explicitName) = SplitNameOption(tokens.Skip(1).ToList());
        if (positional.Count < 2)
        {
            throw new CliUsageException("用法: obj <脚本变量> <类型名> [参数...] [--as 变量名]");
        }

        var script = GetScript(positional[0]);
        var typeName = positional[1];
        var arguments = ResolveArguments(positional.Skip(2));
        var instance = script.CreateObject(typeName, arguments);
        var name = Assign(explicitName, DefaultVariableName(typeName), instance);

        _output.WriteLine($"已创建对象 {typeName} → {name}");
        return true;
    }

    private bool CreateMethod(IReadOnlyList<string> tokens)
    {
        var (positional, explicitName) = SplitNameOption(tokens.Skip(1).ToList());
        if (positional.Count is < 2 or > 3)
        {
            throw new CliUsageException("用法: func <脚本变量> <类型名.方法名> [参数个数] [--as 变量名]");
        }

        var script = GetScript(positional[0]);
        var qualifiedName = positional[1];
        var parameterCount = positional.Count == 3 ? ParseParameterCount(positional[2]) : (int?)null;
        var method = script.CreateMethod(qualifiedName, parameterCount);
        var name = Assign(explicitName, DefaultVariableName(qualifiedName), method);

        _output.WriteLine($"已创建方法 {qualifiedName} → {name}");
        return true;
    }

    private bool ListVariables()
    {
        if (_variables.Count == 0)
        {
            _output.WriteLine("（没有临时变量）");
            return true;
        }

        foreach (var (name, value) in _variables)
        {
            _output.WriteLine($"{name} : {Describe(value)}");
        }

        return true;
    }

    private bool Remove(IReadOnlyList<string> tokens)
    {
        if (tokens.Count != 2)
        {
            throw new CliUsageException("用法: rm <变量名>");
        }

        if (!_variables.Remove(tokens[1], out var value))
        {
            throw new CliUsageException($"未找到临时变量: {tokens[1]}");
        }

        if (value is IDisposable disposable)
        {
            disposable.Dispose();
        }

        _output.WriteLine($"已移除 {tokens[1]}");
        return true;
    }

    private bool PrintHelp()
    {
        _output.WriteLine(
            """
            交互模式命令：
              load <脚本路径> [变量名]                加载脚本，默认变量名取文件名
              obj <脚本变量> <类型名> [参数...]        创建脚本类型实例，默认变量名取类型名
              func <脚本变量> <类型名.方法名> [参数个数] 创建静态方法句柄，默认变量名取方法名
                  --as <变量名>                       上述命令可追加，显式指定变量名
              vars                                    列出临时变量
              rm <变量名>                             移除临时变量
              help | ?                                显示本帮助
              exit | quit                             退出

            调用：<变量>.<成员> [参数...]
              <脚本变量>.Invoke <类型名.方法名> [参数...]   调用脚本静态方法
              <脚本变量>.<类型名.方法名> [参数...]         同上，可省略 Invoke
              <方法变量>.Invoke [参数...]                  调用已创建的方法句柄
              <对象变量>.Invoke <方法名> [参数...]         调用对象方法
              <对象变量>.<方法名> [参数...]                同上，可省略 Invoke

            内置变量：$result 保存最近一次调用的返回值，$error 保存最近一次失败的异常，
                     两者互斥，成功调用会清掉 $error，失败调用会清掉 $result。
            参数按字面量解析：整数、浮点、true/false，其余按字符串；含空格用引号包裹。
            参数写 $变量名 时传入该变量保存的对象。
            """);
        return true;
    }

    private async Task<bool> InvokeMemberAsync(IReadOnlyList<string> tokens)
    {
        var separator = tokens[0].IndexOf('.');
        if (separator <= 0 || separator == tokens[0].Length - 1)
        {
            throw new CliUsageException($"无法识别的命令或调用: {tokens[0]}，输入 help 查看可用命令");
        }

        var variableName = tokens[0][..separator];
        var member = tokens[0][(separator + 1)..];

        if (!_variables.TryGetValue(variableName, out var target))
        {
            throw new CliUsageException($"未找到临时变量: {variableName}");
        }

        if (target is null)
        {
            throw new CliUsageException($"临时变量 {variableName} 的值为 null，无法调用成员");
        }

        var arguments = ResolveArguments(tokens.Skip(1));

        object? result;
        try
        {
            result = await AwaitAsync(InvokeTarget(target, variableName, member, arguments));
        }
        catch (Exception exception)
        {
            _variables[ErrorVariable] = exception;
            _variables.Remove(ResultVariable);
            throw;
        }

        Store(ResultVariable, result);
        _variables.Remove(ErrorVariable);
        await PrintResultAsync(result);
        return true;
    }

    /// <summary>
    /// 调用分发顺序固定为 CompiledScript → ScriptMethod → ScriptObject。
    /// <c>Invoke</c> 是统一动作名，其后的第一个参数是脚本方法名 / 对象方法名。
    /// </summary>
    private static object? InvokeTarget(object target, string variableName, string member, object?[] arguments)
    {
        var isInvoke = string.Equals(member, "Invoke", StringComparison.Ordinal);
        switch (target)
        {
            case CompiledScript script when isInvoke:
                if (arguments.Length == 0 || arguments[0] is not string scriptMethodName)
                {
                    throw new CliUsageException("用法: <脚本变量>.Invoke <类型名.方法名> [参数...]");
                }

                return script.Invoke(scriptMethodName, arguments[1..]);

            case CompiledScript script:
                if (!member.Contains('.'))
                {
                    throw new CliUsageException($"脚本调用需要完整方法名: {variableName}.Invoke <类型名.方法名> [参数...]");
                }

                return script.Invoke(member, arguments);

            case ScriptMethod method when isInvoke:
                return method.Invoke(arguments);

            case ScriptMethod:
                throw new CliUsageException($"方法变量只支持 .Invoke 调用: {variableName}.Invoke [参数...]");

            case ScriptObject instance when isInvoke:
                if (arguments.Length == 0 || arguments[0] is not string instanceMethodName)
                {
                    throw new CliUsageException("用法: <对象变量>.Invoke <方法名> [参数...]");
                }

                return instance.Invoke(instanceMethodName, arguments[1..]);

            case ScriptObject instance:
                return instance.Invoke(member, arguments);

            default:
                throw new CliUsageException($"临时变量 {variableName} 不支持成员调用");
        }
    }

    private static async Task<object?> AwaitAsync(object? result)
    {
        if (result is Task task)
        {
            await task.ConfigureAwait(false);
            return task.GetType().GetProperty("Result")?.GetValue(task);
        }

        if (result is ValueTask valueTask)
        {
            await valueTask.ConfigureAwait(false);
            return null;
        }

        return result;
    }

    private async Task PrintResultAsync(object? result) =>
        await _output.WriteLineAsync(result is null ? "=> null" : $"=> {FormatValue(result)}");

    private static string FormatValue(object value) => value switch
    {
        string text => $"\"{text}\"",
        IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture) ?? string.Empty,
        _ => value.ToString() ?? string.Empty
    };

    private static string Describe(object? value) => value switch
    {
        null => "null",
        CompiledScript script => $"Script({script.Assembly.GetName().Name})",
        ScriptMethod method => $"Method({method.TypeName}.{method.MethodName})",
        ScriptObject instance => $"Object({instance.InstanceType.FullName ?? instance.InstanceType.Name})",
        Exception exception => $"Exception({exception.GetType().Name})",
        _ => value.GetType().Name
    };

    private CompiledScript GetScript(string name)
    {
        if (!_variables.TryGetValue(name, out var value))
        {
            throw new CliUsageException($"未找到临时变量: {name}");
        }

        return value as CompiledScript
            ?? throw new CliUsageException($"临时变量 {name} 不是脚本，请先用 load 加载脚本");
    }

    private string Assign(string? explicitName, string defaultName, object value)
    {
        var name = explicitName ?? EnsureUnique(defaultName);
        ValidateName(name);
        Store(name, value);
        return name;
    }

    private void Store(string name, object? value)
    {
        if (_variables.TryGetValue(name, out var existing) &&
            !ReferenceEquals(existing, value) &&
            existing is IDisposable disposable)
        {
            disposable.Dispose();
        }

        _variables[name] = value;
    }

    private string EnsureUnique(string baseName)
    {
        if (!_variables.ContainsKey(baseName))
        {
            return baseName;
        }

        for (var index = 2; ; index++)
        {
            var candidate = $"{baseName}{index}";
            if (!_variables.ContainsKey(candidate))
            {
                return candidate;
            }
        }
    }

    private static void ValidateName(string name)
    {
        if (string.IsNullOrEmpty(name) ||
            (!char.IsLetter(name[0]) && name[0] != '_') ||
            name.Any(ch => !char.IsLetterOrDigit(ch) && ch != '_'))
        {
            throw new CliUsageException($"变量名无效: {name}");
        }

        if (ReservedNames.Contains(name))
        {
            throw new CliUsageException($"变量名不能与命令同名: {name}");
        }
    }

    private static (IReadOnlyList<string> Positional, string? Name) SplitNameOption(List<string> tokens)
    {
        var index = tokens.IndexOf("--as");
        if (index < 0)
        {
            return (tokens, null);
        }

        if (index + 1 >= tokens.Count)
        {
            throw new CliUsageException("--as 后缺少变量名");
        }

        var name = tokens[index + 1];
        tokens.RemoveRange(index, 2);
        return (tokens, name);
    }

    private static int ParseParameterCount(string value) =>
        int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var count) && count >= 0
            ? count
            : throw new CliUsageException($"参数个数无效: {value}");

    /// <summary>
    /// 参数按字面量解析；写成 <c>$变量名</c> 且变量存在时传入变量保存的对象。
    /// </summary>
    private object?[] ResolveArguments(IEnumerable<string> tokens) => tokens.Select(ResolveArgument).ToArray();

    private object? ResolveArgument(string token)
    {
        if (token.Length > 1 && token[0] == '$' && _variables.TryGetValue(token, out var value))
        {
            return value;
        }

        return CliArgumentsParser.ConvertArgument(token);
    }

    private static string DefaultScriptName(string path) =>
        SanitizeName(Path.GetFileNameWithoutExtension(path), "script");

    private static string DefaultVariableName(string qualifiedName)
    {
        var name = qualifiedName.Split('.')[^1];
        var tick = name.IndexOf('`', StringComparison.Ordinal);
        if (tick > 0)
        {
            name = name[..tick];
        }

        name = SanitizeName(name, "value");
        return string.Concat(char.ToLowerInvariant(name[0]), name[1..]);
    }

    private static string SanitizeName(string raw, string fallback)
    {
        var builder = new StringBuilder(raw.Length);
        foreach (var ch in raw)
        {
            builder.Append(char.IsLetterOrDigit(ch) || ch == '_' ? ch : '_');
        }

        var name = builder.ToString().Trim('_');
        if (name.Length == 0)
        {
            return fallback;
        }

        return char.IsDigit(name[0]) ? "_" + name : name;
    }

    public void Dispose()
    {
        foreach (var value in _variables.Values)
        {
            if (value is IDisposable disposable)
            {
                disposable.Dispose();
            }
        }

        _variables.Clear();
        _engine.Dispose();
    }
}
