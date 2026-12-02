# CSharpScript 架构实现分析报告

> 分析对象：`D:\Projects\DotNet\CSharpScript`（基于 .NET 10 的嵌入式 C# 脚本引擎）
> 分析日期：2026-12-02
> 代码基线：`HEAD a14d891` + 工作区未提交改动（Extensions.cs、ScriptActionMethod.cs、ScriptObjectActionMethod.cs、TypesHelper.cs 为新增未跟踪文件；CompiledScript.cs、ScriptObject.cs 有修改）
> 结论先行：这是一个**以 Roslyn 源码级编译为内核、以「一次编译 + 可卸载程序集 + 反射调用」为骨架、用代理对象（ScriptMethod/ScriptObject）收口宿主边界**的四层小系统。分层清晰、依赖单向，但宿主 API 层正处于从「通用反射包装」向「强类型委托代理」迁移的半途——Extensions.cs 中 24 个 `StaticInvokeCore` 重载零调用者，正是这次迁移留下的化石。

## 1. 仓库总览与职责分配

```text
CSharpScript.slnx
├── src/CSharpScript/
│   ├── Preprocessing/   源码预处理：剥离 import，保留行列
│   ├── Importing/       依赖图解析：去重、搜索路径、环检测
│   ├── Rewriting/       Roslyn 语法重写：访问修饰符全公开
│   ├── Compilation/     Roslyn 编译 + 可卸载 AssemblyLoadContext
│   ├── Exceptions/      三类领域异常
│   ├── CompiledScript.cs / ScriptEngine.cs   宿主 API 门面
│   ├── ScriptMethod.cs / ScriptObject.cs     调用代理
│   ├── HostVariableStore.cs                  按引擎隔离的变量桥存储
│   └── Extensions.cs / ScriptActionMethod.cs / ScriptObjectActionMethod.cs / TypesHelper.cs
│                                             进行中的强类型代理改造（未提交）
├── src/CSharpScript.Cli/  命令行加载器（顶层语句入口）
├── tests/CSharpScript.Tests/  xUnit 单测 + 端到端集成测试
├── samples/                  basic / instance / host-variables / features 示例
└── docs/设计文档.md、需求文档.md、README.md
```

依赖方向（源码级引用，按编译单元）：

```text
Cli → 核心库（ScriptEngine / CompiledScript / 异常）
宿主 API 层 → 编译层 → 导入层 → 预处理层 → Roslyn
Extensions / ScriptActionMethod → 宿主 API 层（CompiledScript 内部成员）
```

**分层成立的证据**：`SourcePreprocessor`、`ImportResolver`、`PublicSyntaxRewriter`、`ScriptCompiler`、`LoadedScriptAssembly` 中没有任何 `ScriptEngine`/`CompiledScript`/`ScriptMethod` 等宿主 API 类型（已逐文件检索），即底层不含调用者语义；反过来 `ScriptEngine` 只依赖 `ImportResolver` + `ScriptCompiler` + `HostVariableStore`，不反向引用 CLI。唯一需要留意的是工作区里的 `Extensions.cs` 通过 C# 14 `extension(CompiledScript self)` 访问了 `CompiledScript` 的 `internal` 成员（`FindStaticMethod`、`ThrowIfDisposed`），这是**同一程序集内的横向耦合**，不破坏跨层方向，但把三个原本 `private` 的成员提升为 `internal`（`CompiledScript.cs:197,201,286`），扩大了可变面。

### 各层文件职责表

| 层 | 文件 | 职责 | 关键点（代码证据） |
| --- | --- | --- | --- |
| 预处理层 | `Preprocessing/SourcePreprocessor.cs` | 词法状态机扫描源码，识别并移除 `import "x.scs";` | 跳过行注释/块注释/普通字符串/逐字字符串/原始字符串/字符（`21-67`）；用 `AppendBlanks` 以空格替换导入语句，保留换行（`343-349`），使 Roslyn 诊断行号不漂移 |
| 预处理层 | `Preprocessing/ImportStatement.cs`、`PreprocessResult.cs` | 导入记录（含行列）与预处理结果 | 极小值对象 |
| 导入层 | `Importing/ImportResolver.cs` | 递归解析依赖图，去重、搜索路径、环检测 | `_cache` 按 `PathComparer` 去重（`8-12`）；`EnsureNoCycle` 报出完整链路（`85-95`）；输出顺序为「依赖先于入口」（`VisitSource` 先递归 import 再加自身，`64-83`） |
| 导入层 | `Importing/ScriptSource.cs` | 规范化路径 + 处理后源码 | — |
| 重写层 | `Rewriting/PublicSyntaxRewriter.cs` | 把所有声明改为 `public` | `MakePublic` 排除全局语句、显式接口实现、静态构造（`17-34`）；保留 trivia 防止格式破坏（`52-69`） |
| 编译层 | `Compilation/ScriptCompiler.cs` | 组装 SyntaxTree 并一次 Emit | 注入全局 using 与 `HostVars` 桥接树（`44-56`）；有顶层语句则 `ConsoleApplication`，否则 DLL（`66-75`）；诊断失败抛 `ScriptCompilationException`（`83-87`） |
| 编译层 | `Compilation/LoadedScriptAssembly.cs`、`ScriptLoadContext.cs` | 内存程序集加载与卸载 | `AssemblyLoadContext(name, isCollectible: true)`（`ScriptLoadContext.cs:8`）；`Dispose` 用 `Interlocked.Exchange` 保证只 Unload 一次（`LoadedScriptAssembly.cs:29-33`） |
| 异常层 | `Exceptions/*.cs` | 编译/导入/调用三类领域异常 | CLI 只捕获这三类（`CliRunner.cs:37-41`） |
| 宿主 API | `ScriptEngine.cs` | 门面：加载脚本、管理生命周期、变量读写、代理工厂 | `_gate` 串行化编译与释放（`10,107-137`）；`_bridgeId` 为每次引擎实例生成独立桥 ID（`14`） |
| 宿主 API | `CompiledScript.cs` | 脚本句柄：显式调用、查找、成员读写 | `FindMethod` 统一静态/实例查找（`205-261`）；`InvokeCore` 解包 `TargetInvocationException`（`145-157`）；`ConcurrentDictionary` 缓存 MethodInfo（`12,220`） |
| 宿主 API | `ScriptMethod.cs`、`ScriptObject.cs` | 静态/实例代理 | `ScriptMethod.Invoke` 直接走 `InvokeCore`（`20`）；`ScriptObject` 封装实例 + 成员读写（`18-31`） |
| 宿主 API | `HostVariableStore.cs` | 按 `_bridgeId` 隔离的全局并发存储 | 静态 `ConcurrentDictionary<string, ConcurrentDictionary<...>>`（`7-8`）；引擎 Dispose 时 `Remove`（`ScriptEngine.cs:121`） |
| 进行中 | `Extensions.cs` | ① 24 个 `StaticInvokeCore` 重载（零调用者）② 2 个 `CreateActionMethod` 工厂 | `extension(CompiledScript self)` 语法（`11`）；`#region StaticInvokeCore` 见 `13-365`；`#region CreateMethod` 见 `367-374` |
| 进行中 | `ScriptActionMethod.cs`、`ScriptObjectActionMethod.cs`、`TypesHelper.cs` | 强类型委托代理雏形 | `ScriptActionMethod<T>` 当前用开放泛型 `typeof(Action<>)` 创建委托（`ScriptActionMethod.cs:34`），存在缺陷，见第 6 节 |
| 应用层 | `Cli/Program.cs`、`CliArgumentsParser.cs`、`CliRunner.cs` | 命令行解析与调用 | 顶层语句入口；参数自动转 `int/long/double/bool`（`CliArgumentsParser.cs`）；收到的结果若为 `Task` 则等待并取 `Result`（`CliRunner.cs:24-28`） |

## 2. 结合机制：四层是怎么连起来的

### 2.1 声明与组合：import 语句是唯一「声明」，编译是一次「组合」

- **声明在哪**：脚本里的 `import "path.scs";`（字符串字面量），由 `SourcePreprocessor.TryParseImport`（`109-191`）识别，记录为 `ImportStatement(path, line, column)`。
- **解析在哪**：`ImportResolver.VisitSource`（`64-83`）按当前文件目录 → `SearchPaths` 顺序定位文件；`ResolveImportPath`（`97-122`）负责候选路径。
- **绑定在哪**：`ScriptCompiler.Compile`（`32-90`）把去重后的所有 `ScriptSource` 作为独立 `SyntaxTree` 放入**同一次** `CSharpCompilation`，因此 import 的文件之间可以直接互相引用类型——不是运行时拼接，而是编译期合一。

设计文档明确解释了为什么不用 `CSharpScript.Run`：`docs/设计文档.md:35-37` 指出提交链方式对多文件类型互引和复用笨重。这是「一次编译」范式的直接来源。

### 2.2 注入式桥接：HostVars 让脚本读写宿主变量

`ScriptCompiler.BuildHostBridge`（`92-105`）用内插字符串生成 `static class HostVars`，其中把 `_bridgeId` 写成常量：

```csharp
private const string Id = "{{id}}";
public static T Get<T>(string name) => global::CSharpScript.HostVariableStore.Get<T>(Id, name);
public static void Set<T>(string name, T value) => global::CSharpScript.HostVariableStore.Set<T>(Id, name, value);
```

宿主侧 `ScriptEngine` 用**同一个** `_bridgeId` 初始化并读写该存储（`ScriptEngine.cs:14,21,29-43`）。绑定发生在编译期（把 ID 烧进脚本 IL），解绑发生在 `ScriptEngine.Dispose`（`HostVariableStore.Remove`）。这是一种「生成代码 + 静态全局表」的桥，避免把宿主对象引用直接塞进脚本树。

### 2.3 调用代理：从「名字查方法」到「持有方法」

`CompiledScript` 同时提供两种入口：

```csharp
// ① 即时查找 + 反射调用
public object? Invoke(string typeName, string methodName, params object?[]? args)   // CompiledScript.cs:29
// ② 先绑定成代理，再反复调用
public ScriptMethod CreateMethod(string qualifiedName, int? parameterCount = null) // CompiledScript.cs:72
```

`ScriptMethod` 持有 `MethodInfo`，`Invoke` 仍走 `_script.InvokeCore`（`ScriptMethod.cs:20`），好处是**归属明确**：同名方法分属不同类时不会误匹配（`ProxyApiTests.cs:8-24` 验证）。工作区正在写的 `CreateActionMethod`（`Extensions.cs:369-372`）则更进一步——把 `MethodInfo` 变成 `Action`/`Action<T>` 强类型委托，调用时不再经过反射。

## 3. 一次完整数据流：从文件到返回值

以 `engine.LoadFileAsync("main.scs")` 后 `script.Invoke<int>("App", "Run", 3)` 为例：

```text
输入：脚本文件 + 宿主参数
  → ① 入口校验与串行化       ScriptEngine.LoadFile（45-50）/ Compile（127-138，lock _gate）
  → ② 依赖图展开与去重       ImportResolver.ResolveFile → VisitFile → VisitSource（19-83）
  → ③ 词法级 import 剥离     SourcePreprocessor.Preprocess（7-107），空格替代保行号
  → ④ 语法级访问公开化       PublicSyntaxRewriter.MakePublic（15-72）
  → ⑤ 编译与注入             ScriptCompiler.Compile（32-90）：全局 using + HostVars + 脚本树 → Emit
  → ⑥ 可卸载加载             LoadedScriptAssembly.Load（20-27）：独立 collectible ALC
  → ⑦ 方法解析（带缓存）     CompiledScript.FindStaticMethod → FindMethod（197-261）
  → ⑧ 反射调用与异常解包     CompiledScript.InvokeCore（145-157）
  → ⑨ 结果转换               ConvertResult<T> / AwaitResult<T>（159-176）
  → 输出：CLR 原生对象（无自定义值表示）
```

关键性质：第 ②~⑥ 步只发生一次（每次 Load），第 ⑦~⑨ 步每次调用都发生，但第 ⑦ 步有 `ConcurrentDictionary` 缓存（`CompiledScript.cs:220,259`）。`ScriptEngineTests.Invoke_IsThreadSafe`（`115-121`）用 `Parallel.For(0, 200, ...)` 验证并发调用安全。

## 4. 校验与守护体系

| 层 | 守护什么 | 代码证据 | 失败表现 |
| --- | --- | --- | --- |
| ① 预处理 | 导入语句必须合法（字符串字面量 + 分号），不误伤字符串中的 `import` | `SourcePreprocessor.TryParseImport`（`109-191`） | 不匹配则保留原文，交给 Roslyn 报错 |
| ② 导入解析 | 文件存在、路径可解析、无循环导入 | `ImportResolver.ResolveImportPath`（`97-122`）、`EnsureNoCycle`（`85-95`） | `ScriptImportException`，消息含完整环链 |
| ③ 编译 | 类型/语法/引用正确 | `ScriptCompiler.Compile` 检查 `result.Success`（`83-87`） | `ScriptCompilationException` 携带全部错误诊断 |
| ④ 方法查找 | 名字存在、参数个数匹配、重载可区分 | `CompiledScript.FindMethod`（`205-261`） | `ScriptInvocationException`，重载歧义时列出所有签名 |
| ⑤ 生命周期 | 脚本/引擎释放后禁止继续调用 | `CompiledScript.ThrowIfDisposed`（`286`）、`ScriptEngine.ThrowIfDisposed`（`125`） | `ObjectDisposedException`；`ProxyApiTests.cs:58-68` 验证代理同样失效 |
| ⑥ 异常语义 | 脚本抛出的异常不被反射包装 | `CompiledScript.InvokeCore` 的 `ExceptionDispatchInfo.Capture(...).Throw()`（`152-155`） | 宿主直接收到 `InvalidOperationException`（`ScriptEngineTests.cs:72-80`） |
| ⑦ 成员写入 | 只读字段/无 setter 属性不可写 | `CompiledScript.FindMember`（`266-284`） | `ScriptInvocationException` 指明成员名与原因 |

注意「存储通用、语义由调用者解释」在宿主 API 层的体现：`HostVariableStore` 只做 `object?` 存取（`HostVariableStore.cs:19-36`），类型解释交给 `Get<T>` 的调用点；`CompiledScript.ConvertResult<T>` 同理（`159-160`）。这保持了桥层无业务语义。

## 5. 架构评估

### 优势（均有代码依据）

1. **零类型转换层**：脚本与宿主交换的是 CLR 对象，`Invoke<T>` 只做强转（`CompiledScript.cs:159-160`）。设计文档 `docs/设计文档.md:9-10` 把这条列为核心目标，代码中没有自定义值包装类。
2. **依赖方向单向、底层无业务污染**：`Preprocessing`/`Importing`/`Compilation` 三层不含任何宿主 API 类型；`ScriptCompiler` 只认识 `ScriptSource` 与 Roslyn 类型（`ScriptCompiler.cs:1-8`）。因此每层可独立单测（`SourcePreprocessorTests`、`ImportResolverTests`、`ScriptCompilerTests` 分别对应）。
3. **生命周期可控**：`ScriptLoadContext` 可卸载（`ScriptLoadContext.cs:8`），`LoadedScriptAssembly.Dispose` 幂等（`29-33`），`ScriptEngine.Dispose` 统一释放脚本与变量存储（`ScriptEngine.cs:105-123`）。这是「脚本在宿主进程内运行」得以成立的前提。
4. **错误信息可解释**：环检测输出 `a.scs -> b.scs -> a.scs`（`ImportResolver.cs:93`），编译错误带文件名行列，重载歧义列出全部签名（`CompiledScript.cs:253-256`）。

### 代价（均有代码依据）

1. **方法查找的键可能碰撞**：缓存键由 `cachePrefix + parameterCount + argumentTypes.FullName` 组成（`CompiledScript.cs:215-218`），**不含方法名**在 `cachePrefix` 以外的部分——`cachePrefix` 实际含 `typeName.methodName`（`198-199`），所以同类不同方法不冲突；但 `argumentTypes` 用 `Type.FullName` 拼接（`217`），不同程序集中同名全限类型理论上可碰撞。这是通用字符串键的固有代价。
2. **重载过滤是「尽力而为」**：`FindMethod` 只在 `matches.Length > 1` 且传入 `argumentTypes` 时用 `IsAssignableFrom` 过滤（`239-250`），若过滤后仍不唯一就抛异常。例如 `Run(int)` 与 `Run(long)` 传 `int` 时两个都兼容，仍会报歧义——这是「不猜调用者意图」换来的确定性。
3. **桥接暴露为静态可变全局表**：`HostVariableStore.Stores` 是进程级静态字典（`HostVariableStore.cs:7`），`Initialize` 可被任意调用方以任意 ID 写入（`10-17`）。ID 隔离降低了串扰风险，但它不是真正的封装边界。
4. **工作区改造暴露横向耦合**：`Extensions.cs` 为访问 `FindStaticMethod`/`FindInstanceMethod`/`ThrowIfDisposed`，迫使 `CompiledScript` 三个成员从 `private` 改为 `internal`（diff `CompiledScript.cs:197,201,286`）。扩展到更多代理类型时，这类「为扩展而放宽可见性」会持续累积。
5. **进行中的代理层有缺陷**：`ScriptActionMethod<T>` 用开放泛型 `typeof(Action<>)` 调 `CreateDelegate`（`ScriptActionMethod.cs:34`），`ScriptObjectActionMethod` 用 `methodInfo.ReflectedType != typeof(void)` 判断返回类型（`ScriptObjectActionMethod.cs:13`），`ScriptObject` 有两个完全同签名的 `InvokeActionMethod`（`ScriptObject.cs:46,63`）。这些是转换未完成的中间态，不是设计结论。

## 6. 结论

CSharpScript 的架构可以概括为：**把「脚本语言」问题彻底还原成「编译 + 加载 + 调用」的 CLR 问题**，四层各自只解决一个不可再分的环节（文本→依赖、依赖→语法树、语法树→程序集、程序集→宿主对象）。当前唯一的架构张力在宿主 API 层：既有 `ScriptMethod`（反射调用，动态但慢）又新增 `ScriptActionMethod`（委托调用，快但需为每种签名建类），而 `StaticInvokeCore` 是两者之间被遗弃的中间形态。把这 24 个零调用者的 internal 重载清理掉、用统一的代理工厂收口，正是这条演化线的下一步。
