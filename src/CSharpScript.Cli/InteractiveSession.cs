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
        "load", "obj", "func", "mov", "print", "vars", "rm", "del", "help", "exit", "quit"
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

        return tokens[0].Text switch
        {
            "exit" or "quit" => false,
            "help" or "?" => PrintHelp(),
            "load" => Load(tokens),
            "obj" => CreateObject(tokens),
            "func" => CreateMethod(tokens),
            "mov" => Move(tokens),
            "print" => Print(tokens),
            "vars" => ListVariables(),
            "rm" or "del" => Remove(tokens),
            _ => await InvokeMemberAsync(tokens)
        };
    }

    private bool Load(IReadOnlyList<CommandToken> tokens)
    {
        if (tokens.Count is < 2 or > 3)
        {
            throw new CliUsageException("用法: load <脚本路径> [变量名]");
        }

        var path = tokens[1].Text;
        var name = LoadScript(path, tokens.Count == 3 ? tokens[2].Text : null);
        _output.WriteLine($"已加载 {path} → {name}");
        return true;
    }

    private string LoadScript(string path, string? explicitName)
    {
        var name = explicitName ?? EnsureUnique(DefaultScriptName(path));
        ValidateName(name);

        var script = _engine.LoadFile(path);
        Store(name, script);
        return name;
    }

    private bool CreateObject(IReadOnlyList<CommandToken> tokens)
    {
        if (tokens.Count < 4)
        {
            throw new CliUsageException("用法: obj <变量名> <脚本变量> <类型名> [参数...]");
        }

        var name = tokens[1].Text;
        ValidateName(name);

        var script = GetScript(tokens[2].Text);
        var typeName = tokens[3].Text;
        var instance = script.CreateObject(typeName, ResolveArguments(tokens.Skip(4)));
        Store(name, instance);

        _output.WriteLine($"已创建对象 {typeName} → {name}");
        return true;
    }

    private bool CreateMethod(IReadOnlyList<CommandToken> tokens)
    {
        if (tokens.Count is < 4 or > 5)
        {
            throw new CliUsageException("用法: func <变量名> <脚本变量> <类型名.方法名> [参数个数]");
        }

        var name = tokens[1].Text;
        ValidateName(name);

        var script = GetScript(tokens[2].Text);
        var qualifiedName = tokens[3].Text;
        var parameterCount = tokens.Count == 5 ? ParseParameterCount(tokens[4].Text) : (int?)null;
        var method = script.CreateMethod(qualifiedName, parameterCount);
        Store(name, method);

        _output.WriteLine($"已创建方法 {qualifiedName} → {name}");
        return true;
    }

    /// <summary>
    /// <c>mov</c> 的目标与来源都支持成员访问：点号前是变量名，点号后是成员路径。
    /// 目标写成 <c>变量.成员</c> 时是写入（变量必须已存在），写成 <c>变量</c> 时是整体赋值。
    /// </summary>
    private bool Move(IReadOnlyList<CommandToken> tokens)
    {
        if (tokens.Count != 3)
        {
            throw new CliUsageException(
                "用法: mov <目标> <来源>，目标与来源可为 变量名 或 变量名.成员；来源另可为数字、true/false 或双引号字符串");
        }

        var target = tokens[1].Text;
        var reference = ParseVariableRef(target);
        var value = ResolveArgument(tokens[2]);
        Assign(reference, value);

        _output.WriteLine($"已赋值 {target} = {Describe(value)}");
        return true;
    }

    private void Assign(VariableRef target, object? value)
    {
        if (!target.HasMember)
        {
            ValidateName(target.Name);
            Store(target.Name, value);
            return;
        }

        // 成员赋值是改已有变量内部的状态，不新建变量。
        if (!Exists(target.Name))
        {
            throw new CliUsageException($"成员赋值要求变量已存在: {target.Name}");
        }

        WriteMember(GetVariable(target.Name), target.Name, target.MemberPath!, value);
    }

    /// <summary>
    /// 输出变量值，可一次给多个变量。变量名省略 <c>$</c> 时按带前缀的名字再找一次；
    /// 支持 <c>变量.成员</c> 读取成员值。
    /// </summary>
    private bool Print(IReadOnlyList<CommandToken> tokens)
    {
        if (tokens.Count < 2)
        {
            throw new CliUsageException("用法: print <变量名[.成员]> [变量名[.成员]...]");
        }

        // 先把名字全部解析完再输出，避免中途报错时只吐了一半。
        var references = tokens.Skip(1).Select(token =>
        {
            var reference = ParseVariableRef(token.Text);
            return reference with { Name = ResolveVariableName(reference.Name) };
        }).ToArray();

        foreach (var reference in references)
        {
            var label = reference.HasMember
                ? $"{reference.Name}.{reference.MemberPath}"
                : reference.Name;
            _output.WriteLine($"{label} = {FormatPrintable(ReadVariable(reference))}");
        }

        return true;
    }

    private string ResolveVariableName(string name)
    {
        if (_variables.ContainsKey(name))
        {
            return name;
        }

        var prefixed = "$" + name;
        return _variables.ContainsKey(prefixed)
            ? prefixed
            : throw new CliUsageException($"未找到临时变量: {name}");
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

    private bool Remove(IReadOnlyList<CommandToken> tokens)
    {
        if (tokens.Count != 2)
        {
            throw new CliUsageException("用法: rm <变量名>");
        }

        var name = tokens[1].Text;
        if (!_variables.Remove(name, out var value))
        {
            throw new CliUsageException($"未找到临时变量: {name}");
        }

        if (value is IDisposable disposable &&
            !_variables.Values.Any(other => ReferenceEquals(other, value)))
        {
            disposable.Dispose();
        }

        _output.WriteLine($"已移除 {name}");
        return true;
    }

    private bool PrintHelp()
    {
        _output.WriteLine(
            """
            交互模式命令：
              load <脚本路径> [变量名]                    加载脚本，默认变量名取文件名并加 $ 前缀
              obj <变量名> <脚本变量> <类型名> [参数...]   创建脚本类型实例，变量名必须显式给出
              func <变量名> <脚本变量> <类型名.方法名> [参数个数]
                                                          创建静态方法句柄，变量名必须显式给出
              mov <目标> <来源>                           把来源赋给目标，目标与来源可为 变量名 或 变量名.成员
                                                          来源另可为数字、true/false 或双引号字符串
              print <变量名[.成员]> [变量名[.成员]...]    输出变量或成员的值
              vars                                        列出临时变量
              rm <变量名>                                 移除临时变量
              help | ?                                    显示本帮助
              exit | quit                                 退出

            调用：<变量>.<成员> [参数...]
              <脚本变量>.Invoke <类型名.方法名> [参数...]   调用脚本静态方法
              <脚本变量>.<类型名.方法名> [参数...]         同上，可省略 Invoke
              <方法变量>.Invoke [参数...]                  调用已创建的方法句柄
              <对象变量>.Invoke <方法名> [参数...]         调用对象方法
              <对象变量>.<方法名> [参数...]                同上，可省略 Invoke

            变量名：可带 $ 前缀（默认变量名都带），其余必须是合法标识符且不能与命令同名；
                    点号是成员访问符，变量名里不允许出现点号。

            成员访问：<变量>.<成员>
              对象变量：读写脚本对象的公开字段与属性，如 mov a $counter.Value
              脚本变量：读写静态成员，须写成 <脚本变量>.<类型名>.<成员名>
              其他变量：读写宿主对象（含调用结果）的公开字段与属性，支持多级如 $a.X.Y

            内置变量：$result 保存最近一次调用的返回值，$error 保存最近一次失败的异常，
                     两者互斥，成功调用会清掉 $error，失败调用会清掉 $result。

            参数规则：类型名、方法名、脚本路径、变量名直接写，无需引号；
                     实参中数字与 true/false 按字面量，双引号包裹按字符串，
                     其余一律当变量引用解析（$变量名 与 变量.成员 写法同样可用）。
            """);
        return true;
    }

    private async Task<bool> InvokeMemberAsync(IReadOnlyList<CommandToken> tokens)
    {
        var call = tokens[0].Text;
        var separator = call.IndexOf('.');
        if (separator <= 0 || separator == call.Length - 1)
        {
            throw new CliUsageException($"无法识别的命令或调用: {call}，输入 help 查看可用命令");
        }

        var variableName = call[..separator];
        var member = call[(separator + 1)..];

        if (!_variables.TryGetValue(variableName, out var target))
        {
            throw new CliUsageException($"未找到临时变量: {variableName}");
        }

        if (target is null)
        {
            throw new CliUsageException($"临时变量 {variableName} 的值为 null，无法调用成员");
        }

        object? result;
        try
        {
            result = await AwaitAsync(InvokeTarget(target, variableName, member, tokens));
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
    private object? InvokeTarget(object target, string variableName, string member, IReadOnlyList<CommandToken> tokens)
    {
        var isInvoke = string.Equals(member, "Invoke", StringComparison.Ordinal);
        switch (target)
        {
            case CompiledScript script when isInvoke:
                if (tokens.Count < 2)
                {
                    throw new CliUsageException("用法: <脚本变量>.Invoke <类型名.方法名> [参数...]");
                }

                return script.Invoke(tokens[1].Text, ResolveArguments(tokens.Skip(2)));

            case CompiledScript script:
                if (!member.Contains('.'))
                {
                    throw new CliUsageException($"脚本调用需要完整方法名: {variableName}.Invoke <类型名.方法名> [参数...]");
                }

                return script.Invoke(member, ResolveArguments(tokens.Skip(1)));

            case ScriptMethod method when isInvoke:
                return method.Invoke(ResolveArguments(tokens.Skip(1)));

            case ScriptMethod:
                throw new CliUsageException($"方法变量只支持 .Invoke 调用: {variableName}.Invoke [参数...]");

            case ScriptObject instance when isInvoke:
                if (tokens.Count < 2)
                {
                    throw new CliUsageException("用法: <对象变量>.Invoke <方法名> [参数...]");
                }

                return instance.Invoke(tokens[1].Text, ResolveArguments(tokens.Skip(2)));

            case ScriptObject instance:
                return instance.Invoke(member, ResolveArguments(tokens.Skip(1)));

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

    /// <summary>
    /// <c>print</c> 的取值展示：脚本 / 方法 / 对象给类型摘要，异常给类型加消息，其余按调用结果的格式输出。
    /// </summary>
    private static string FormatPrintable(object? value) => value switch
    {
        null => "null",
        CompiledScript or ScriptMethod or ScriptObject => Describe(value),
        Exception exception => $"{exception.GetType().Name}: {exception.Message}",
        _ => FormatValue(value)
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

    /// <summary>
    /// 变量名允许 <c>$</c> 前缀（默认变量名统一用该形式），其后的部分必须是合法标识符且不能与命令同名；
    /// 点号是成员访问符，不能出现在变量名里。
    /// </summary>
    private static void ValidateName(string name)
    {
        if (name.Contains('.'))
        {
            throw new CliUsageException($"变量名不能包含点号: {name}，点号用于访问成员（如 mov a b.Num）");
        }

        var bare = name.Length > 1 && name[0] == '$' ? name[1..] : name;

        if (string.IsNullOrEmpty(bare) ||
            (!char.IsLetter(bare[0]) && bare[0] != '_') ||
            bare.Any(ch => !char.IsLetterOrDigit(ch) && ch != '_'))
        {
            throw new CliUsageException($"变量名无效: {name}");
        }

        if (ReservedNames.Contains(bare))
        {
            throw new CliUsageException($"变量名不能与命令同名: {name}");
        }
    }

    private static int ParseParameterCount(string value) =>
        int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var count) && count >= 0
            ? count
            : throw new CliUsageException($"参数个数无效: {value}");

    private object?[] ResolveArguments(IEnumerable<CommandToken> tokens) => tokens.Select(ResolveArgument).ToArray();

    /// <summary>
    /// 实参解析：双引号包裹一律按字符串；数字与 true/false 按字面量；
    /// 其余（含 <c>$变量名</c>、<c>变量.成员</c> 写法）一律当变量引用，不存在则报错。
    /// </summary>
    private object? ResolveArgument(CommandToken token)
    {
        if (token.IsStringLiteral)
        {
            return token.Text;
        }

        if (CliArgumentsParser.TryConvertLiteral(token.Text, out var literal))
        {
            return literal;
        }

        var reference = ParseVariableRef(token.Text);
        if (!Exists(reference.Name))
        {
            throw new CliUsageException(reference.HasMember
                ? $"未找到临时变量: {reference.Name}"
                : $"未找到临时变量: {reference.Name}，字符串参数请用双引号包裹");
        }

        return ReadVariable(reference);
    }

    private bool Exists(string name) =>
        _variables.ContainsKey(name) || _variables.ContainsKey("$" + name);

    /// <summary>
    /// 变量引用：点号前是变量名，点号后是成员路径（成员路径自身可再含点号，
    /// 例如脚本变量的 <c>类型名.成员名</c>）。
    /// </summary>
    private readonly record struct VariableRef(string Name, string? MemberPath)
    {
        public bool HasMember => MemberPath is not null;
    }

    private static VariableRef ParseVariableRef(string text)
    {
        var separator = text.IndexOf('.');
        if (separator < 0)
        {
            return new VariableRef(text, null);
        }

        if (separator == 0 || separator == text.Length - 1)
        {
            throw new CliUsageException($"变量引用无效: {text}，应为 变量名.成员名");
        }

        return new VariableRef(text[..separator], text[(separator + 1)..]);
    }

    /// <summary>按名字取变量：先精确匹配，再尝试补 <c>$</c> 前缀。</summary>
    private object? GetVariable(string name)
    {
        if (_variables.TryGetValue(name, out var value))
        {
            return value;
        }

        if (_variables.TryGetValue("$" + name, out value))
        {
            return value;
        }

        throw new CliUsageException($"未找到临时变量: {name}");
    }

    private object? ReadVariable(VariableRef reference)
    {
        var value = GetVariable(reference.Name);
        return reference.HasMember
            ? ReadMember(value, reference.Name, reference.MemberPath!)
            : value;
    }

    /// <summary>
    /// 成员读取：脚本对象走实例成员缓存，脚本句柄走静态成员缓存
    /// （成员路径须为 <c>类型名.成员名</c>），其余宿主 .NET 对象走逐级反射。
    /// </summary>
    private static object? ReadMember(object? target, string variableName, string memberPath)
    {
        if (target is null)
        {
            throw new CliUsageException($"临时变量 {variableName} 的值为 null，无法访问成员 {memberPath}");
        }

        return target switch
        {
            ScriptObject instance => instance.Get(memberPath),
            CompiledScript script => ReadStaticMember(script, variableName, memberPath),
            _ => MemberPathAccessor.Read(target, memberPath)
        };
    }

    private static void WriteMember(object? target, string variableName, string memberPath, object? value)
    {
        if (target is null)
        {
            throw new CliUsageException($"临时变量 {variableName} 的值为 null，无法访问成员 {memberPath}");
        }

        switch (target)
        {
            case ScriptObject instance:
                instance.Set(memberPath, value);
                break;

            case CompiledScript script:
                WriteStaticMember(script, variableName, memberPath, value);
                break;

            default:
                MemberPathAccessor.Write(target, memberPath, value);
                break;
        }
    }

    private static object? ReadStaticMember(CompiledScript script, string variableName, string memberPath)
    {
        RequireStaticMemberPath(variableName, memberPath);
        return script.GetStatic(memberPath);
    }

    private static void WriteStaticMember(CompiledScript script, string variableName, string memberPath, object? value)
    {
        RequireStaticMemberPath(variableName, memberPath);
        script.SetStatic(memberPath, value);
    }

    private static void RequireStaticMemberPath(string variableName, string memberPath)
    {
        if (!memberPath.Contains('.'))
        {
            throw new CliUsageException(
                $"脚本变量 {variableName} 只能访问静态成员，请写成 {variableName}.类型名.{memberPath}");
        }
    }

    /// <summary>
    /// 脚本变量默认名：文件名去掉非法字符后加 <c>$</c> 前缀。
    /// </summary>
    private static string DefaultScriptName(string path) =>
        "$" + SanitizeName(Path.GetFileNameWithoutExtension(path), "script");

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
