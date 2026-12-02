# CSharpScript 第一性原理与设计巧思分析报告

> 分析对象：`D:\Projects\DotNet\CSharpScript`
> 分析日期：2026-12-02
> 方法：连续追问「为什么必须这样」直到不可再分的基本事实，再从基本事实重新推导设计为「必然」或「装饰」；所有巧思必须附代码证据与「为什么必然」。
> 结论先行：这个系统的全部设计可以被一句话推导出来——**一旦决定「脚本就是同一进程里的 C# 程序集」，那么编译管道、可卸载加载、显式方法归属、异常原样透传都不是技术偏好，而是唯一自洽解**；而当前工作区的 `StaticInvokeCore → CreateActionMethod`，正是在「显式归属」这条事实上继续把调用从反射收敛为**泛型强类型委托**。

## 1. 第一性原理回顾

### 根本问题

> 一个在宿主进程内**动态编译**的 C# 脚本，如何既拥有 C# 的全部表达能力，又能被宿主以**可预测、可释放、可诊断**的方式调用？

### 基本事实 ①（本体论）：脚本运行后的产物就是普通 CLR 类型，不存在「脚本值」这种独立存在

- **它推翻了什么表面答案**：推翻了「需要在宿主与脚本之间设计类型转换层 / 自定义值表示 / 独立虚拟机」这一常见脚本引擎方案。
- **推导**：既然编译产物是 CLR 类型，那么（a）直接复用 `CSharpCompilation` 而不是自研解释器，（b）宿主拿到的是 `object?` 强转即可，（c）泛型/委托/事件/async 自动可用。
- **代码证据**：`ScriptCompiler.Compile` 输出内存 PE 并交给 `CSharpCompilation.Create`（`ScriptCompiler.cs:77-89`）；`CompiledScript.ConvertResult<T>` 只做强转（`CompiledScript.cs:159-160`）；`docs/设计文档.md:9-10` 把「不引入新类型系统/新 GC/新 VM」列为核心目标。

### 基本事实 ②（认知论）：宿主调用者手里只有运行时才知道的字符串名字与 `object[]`，编译器无法在宿主侧替它做静态检查

- **它推翻了什么表面答案**：推翻了「按方法名全局搜索就能调对」的朴素设计——`Alpha.Value` 与 `Beta.Value` 同名时，搜索结果取决于反射顺序，宿主无法预测。
- **推导**：所以必须把「归属」变成调用者显式提供的信息（类名或实例），并且查找必须在明确范围内、重载必须可区分，否则宁可报错也不猜。**泛型是这条事实的进一步解药**：用 `typeof(T1), typeof(T2)` 替代 `object[]` 的运行时类型猜测，把「查哪个重载」从运行时推断前移到代理创建时的泛型绑定。
- **代码证据**：`CompiledScript.FindStaticMethod` 限定 `BindingFlags.Public | Static` 且带 `cachePrefix: static:{typeName}.{methodName}`（`197-199`）；`FindMethod` 在多个匹配且无法区分时抛异常并列出全部签名（`252-257`）；工作区 `Extensions.cs:371-372` 的 `CreateActionMethod<T>` 已用 `FindStaticMethod(typeName, methodName, 1, [typeof(T)])` 精确查找。

### 基本事实 ③（工程论）：脚本是被宿主生命周期管理的、会抛异常的可执行代码，且会随需求演化

- **它推翻了什么表面答案**：推翻了「加载一次常驻内存」「反射异常原样往上抛」「脚本文件随便改、调用方无需感知」这三种偷懒设计。
- **推导**：所以必须（a）程序集可卸载且卸载幂等，（b）`TargetInvocationException` 必须解包成脚本真正抛的异常，（c）脚本文件变化通过重新 Load 得到新脚本句柄，旧代理随之失效。
- **代码证据**：`ScriptLoadContext` 构造为 `isCollectible: true`（`ScriptLoadContext.cs:8`）；`LoadedScriptAssembly.Dispose` 用 `Interlocked.Exchange` 卸载一次（`29-33`）；`CompiledScript.InvokeCore` 用 `ExceptionDispatchInfo.Capture(...).Throw()` 解包（`152-155`）；`ProxyApiTests.ProxyIsInvalidatedWithScript`（`58-68`）验证代理随引擎释放失效。

## 2. 代码巧思全景

### 2.1 预处理层

#### 巧思 1：`AppendBlanks`——删除 import 但保留行列坐标

- 位置：`Preprocessing/SourcePreprocessor.cs:343-349`
- 代码证据：

```csharp
private static void AppendBlanks(string source, int start, int end, StringBuilder buffer)
{
    for (var i = start; i < end; i++)
    {
        buffer.Append(source[i] is '\r' or '\n' ? source[i] : ' ');
    }
}
```

- 做什么：把 `import "x.scs";` 的每个非换行字符替换为空格，而不是直接删掉整段文本。
- 为什么必然：服务于事实③「可诊断」。编译错误必须定位到**用户写的那个脚本文件的真实行列**；若删除字符，后续所有行号左移，Roslyn 诊断就指向错误位置。`ScriptEngineTests.LoadSource_ThrowsCompilationExceptionOnError`（`139-148`）断言错误消息含 `bad.scs`，这条链依赖坐标保真。

#### 巧思 2：词法状态机而非正则替换 import

- 位置：`Preprocessing/SourcePreprocessor.cs:17-107`
- 代码证据：主循环显式跳过 `//`、`/* */`、`@"`、普通字符串（含 `"""` 原始字符串识别，`45-59`）、字符字面量（`61-67`），只在「标识符起点」判断 `import`（`69-85`）。
- 做什么：保证 `var s = "import \"fake.scs\";";` 中的文本不被误判为导入指令。
- 为什么必然：服务于事实①「脚本就是 C#」。任何正则方案都会破坏 C# 字符串/注释的词法完整性；要在真实代码位置识别 import，就必须实现轻量词法状态机。这是复用 C# 语法所必须付出的最小代价。

#### 巧思 3：按规范化完整路径去重，而不是按文件文本

- 位置：`Importing/ImportResolver.cs:8-12,42-51,77-82`
- 代码证据：`PathComparer` 在 Windows 用 `OrdinalIgnoreCase`，其他平台用 `Ordinal`；`_cache` 以 `Path.GetFullPath` 为键；输出追加前检查 `output.All(x => !PathComparer.Equals(x.Path, canonical))`。
- 做什么：同一个文件被多条路径导入时只进入编译一次，且不同大小写写法在 Windows 上视为同一文件。
- 为什么必然：服务于事实①「一次编译」。按文本去重会让两个内容相同但路径不同的文件导致类型重复定义；按原字符串去重会让 `./lib.scs` 与 `lib.scs` 重复编译。

### 2.2 导入层

#### 巧思 4：环检测输出完整链路，而不是只说「检测到环」

- 位置：`Importing/ImportResolver.cs:85-95`
- 代码证据：

```csharp
var chain = string.Join(" -> ", stack.Skip(index).Append(canonical).Select(Path.GetFileName));
throw new ScriptImportException($"检测到循环导入: {chain}");
```

- 做什么：从栈中环的起点截断，拼出 `a.scs -> b.scs -> a.scs`。
- 为什么必然：服务于事实③「可诊断」。环是依赖图的属性，单点信息无法定位是谁引入了谁；只有在 DFS 栈上取片段才能给出可行动的修复线索。

#### 巧思 5：拓扑序输出——依赖先于入口

- 位置：`Importing/ImportResolver.cs:64-83`
- 代码证据：`VisitSource` 先 `foreach (import) VisitFile(...)`，最后才把自身 `source` 加入 `output`。
- 做什么：输出的 `ScriptSource[]` 中，被导入文件排在导入者之前。
- 为什么必然：服务于事实①「一次编译」。稳定的拓扑序让诊断顺序可重现，也让「入口脚本的顶层语句」明确落在最后（单一顶层语句约束才成立）。

### 2.3 编译层

#### 巧思 6：生成代码注入 HostVars，把桥 ID 烧进 IL

- 位置：`Compilation/ScriptCompiler.cs:49-56,92-105`
- 代码证据：`BuildHostBridge(_hostVariablesId)` 生成 `static class HostVars`，其中 `private const string Id = "{{id}}";`，并生成 `Get<T>`/`Set<T>` 转发到 `global::CSharpScript.HostVariableStore`。
- 做什么：每个 `ScriptEngine` 实例拥有唯一 `_bridgeId`（`ScriptEngine.cs:14`），脚本编译时就绑定到对应的变量存储。
- 为什么必然：服务于事实②+③。变量必须以「脚本里看起来像普通静态类」的形式出现（事实①：不引入新语法），又必须按引擎隔离（事实③：多引擎并存不串扰）。生成代码是同时满足两者的最小手段。

#### 巧思 7：顶层语句自动切换 OutputKind

- 位置：`Compilation/ScriptCompiler.cs:66-75`
- 代码证据：`trees.Any(... node is GlobalStatementSyntax)` → `ConsoleApplication`，否则 `DynamicallyLinkedLibrary`。
- 做什么：同一套编译管道既支持纯类型库脚本，也支持带顶层语句的入口脚本。
- 为什么必然：服务于事实①。C# 顶层语句要求 `OutputKind.ConsoleApplication`，而库脚本要求 DLL；这是 C# 编译器自身的约束。

#### 巧思 8：编译失败时只取 Error 级诊断并整体抛出

- 位置：`Compilation/ScriptCompiler.cs:83-87`
- 做什么：聚合全部错误，不让警告污染异常。
- 为什么必然：服务于事实③「可诊断」。逐个抛会让用户陷入「修一个报一个」的循环；一次性给出全部诊断，配合巧思 1 的行列保真，才能形成有效反馈。

### 2.4 加载与生命周期层

#### 巧思 9：collectible ALC + 幂等卸载

- 位置：`Compilation/ScriptLoadContext.cs:8`、`Compilation/LoadedScriptAssembly.cs:29-33`
- 代码证据：`base(name, isCollectible: true)`；`var context = Interlocked.Exchange(ref _context, null); context?.Unload();`
- 为什么必然：服务于事实③。脚本会反复加载/替换，不可卸载的 ALC 会导致程序集泄漏且无法回收类型；幂等是 `IDisposable` 契约的基本要求。

#### 巧思 10：编译加锁与缓存无锁分开处理

- 位置：`ScriptEngine.cs:10,127-138`；`CompiledScript.cs:12,220,259`；提交 `a14d891` 的 diff
- 做什么：稀缺资源创建（编译）串行化，高频只读查找（缓存）无锁化。
- 为什么必然：服务于事实②③。Roslyn 编译与 ALC 创建不该并发；而 `Invoke` 可能上百并发（`ScriptEngineTests.Invoke_IsThreadSafe` 用 `Parallel.For(0, 200)`），共用一个锁会把所有调用串行化。两种并发语义不同，不能用同一种机制。

### 2.5 宿主 API 层

#### 巧思 11：`InvokeCore` 单点解包异常

- 位置：`CompiledScript.cs:145-157`
- 代码证据：

```csharp
try { return method.Invoke(target, args ?? []); }
catch (TargetInvocationException exception) when (exception.InnerException is not null)
{
    ExceptionDispatchInfo.Capture(exception.InnerException).Throw();
    throw;
}
```

- 为什么必然：服务于事实③。宿主不该看到 `TargetInvocationException`；用 `ExceptionDispatchInfo` 而非 `throw inner` 是为了保留原始堆栈。

#### 巧思 12：重载歧义时「列出全部签名」而不是随便挑一个

- 位置：`CompiledScript.cs:239-257`
- 做什么：在可判定时按实参类型消歧（`ProxyApiTests.OverloadsCanBeDisambiguatedByParameterTypes`，`44-56`），不可判定时明确报错。
- 为什么必然：服务于事实②。调用者只有 `object[]`；「猜一个最像的」会在 `int`/`long` 重载场景静默选错。**泛型工厂正是这条原则的进阶**：直接把 `typeof(T)` 传给查找器，无需猜测。

#### 巧思 13：代理随脚本一起失效

- 位置：`ScriptMethod.cs:20`、`ProxyApiTests.cs:58-68`
- 做什么：代理 `Invoke` 每次都经 `_script.InvokeCore`，首行 `ThrowIfDisposed()`。
- 为什么必然：服务于事实③。代理持有的引用可能仍被 GC 根保持；若不在调用点检查，就会对已卸载上下文中的类型执行反射调用。把生命周期判断放在唯一出口，是防止悬空代理的最省事做法。

### 2.6 进行中的泛型代理层

#### 巧思 14：`StaticInvokeCore` 是「不该存在的中间形态」

- 位置：`Extensions.cs:13-365`
- 代码证据：24 个 `internal` 重载，统一模式为 `ThrowIfDisposed` + `try { action(args); } catch (TargetInvocationException...) { ExceptionDispatchInfo... }`；全库检索显示**零调用点**，且 `git grep StaticInvokeCore HEAD` 无结果（已提交历史中不存在）。
- 为什么必然（反向）：服务于事实②③的**反面教材**——生命周期检查和异常解包必须在唯一出口（`InvokeCore`），这种分散复制的辅助层必然被淘汰。用户的新思路是正解：**用泛型参数做精确查找（`typeof(T)` → `FindStaticMethod(..., [typeof(T)])`），用 `CreateDelegate` 生成强类型委托直接调用**——委托调用不产生 `TargetInvocationException`，24 个 catch 块全部失去存在理由；同时 `typeof(T)` 前移了重载决议，避免 `object[]` 运行期猜测。

## 3. 巧思 → 基本事实映射表

| 巧思 | 服务于事实 | 防住的不可靠性 / 支撑的可演化性 |
| --- | --- | --- |
| 1. AppendBlanks 保行列 | ③ 可诊断 | 编译错误定位漂移 |
| 2. 词法状态机识别 import | ① 脚本即 C# | 字符串/注释中的文本被误当指令 |
| 3. 完整路径去重 | ① 一次编译 | 类型重复定义、同文件重复编译 |
| 4. 环链输出 | ③ 可诊断 | 循环依赖无法定位引入者 |
| 5. 依赖先于入口 | ① 一次编译 | 诊断顺序不稳定、顶层语句归属混乱 |
| 6. 生成 HostVars + 桥 ID | ①②③ | 变量桥污染语法 / 多引擎串扰 |
| 7. OutputKind 自动切换 | ① 脚本即 C# | 顶层语句无法编译 |
| 8. 聚合 Error 诊断 | ③ 可诊断 | 逐条报错的修复循环 |
| 9. collectible ALC + 幂等卸载 | ③ 生命周期 | 程序集泄漏、重复 Unload |
| 10. 编译加锁 / 缓存无锁 | ②③ | 并发编译冲突 / 调用被串行化 |
| 11. InvokeCore 单点解包 | ③ 异常语义 | 反射包装泄漏、堆栈丢失 |
| 12. 歧义列签名 | ② 显式归属 | 静默选错重载 |
| 13. 代理随脚本失效 | ③ 生命周期 | 已卸载上下文上的悬空调用 |
| 14. 淘汰 StaticInvokeCore，转泛型委托代理 | ②③ | 守护逻辑 24 份复制、运行时类型猜测 |

## 4. 代价与边界（诚实列出）

1. **完全信任、无沙箱**：脚本在进程内以最高权限运行，`README.md:230` 明确「只应加载可信来源」。这是复用 CLR 类型系统的必然代价——引入权限边界就必须换进程，事实①的优势随之消失。
2. **强类型代理的签名爆炸**：要把 24 种调用形态变成强类型委托，就需要为每种签名建代理类（或工厂）。这是「用编译期类型换掉运行时反射」的必然账单；`CreateDelegate` 比 `MethodInfo.Invoke` 快，但代码体积换来的是可维护性风险。
3. **泛型查找的类型精确性是把双刃剑**：`typeof(T)` 精确匹配要求调用者写对参数类型；若脚本参数是 `long` 而宿主传 `int`，泛型工厂不会像 `object[]` 路径那样做 `IsAssignableFrom` 放宽，必须显式使用正确类型——这正是「拒绝猜测」的代价。
4. **通用缓存键的理论碰撞面**：`FindMethod` 的键用 `Type.FullName` 字符串拼接（`CompiledScript.cs:215-218`），跨程序集同名类型可能碰撞；实践中由含类型全名的 `cachePrefix` 大幅缓解，但不是严密的 `Type` 标识。
5. **生成代码是字符串拼接**：`BuildHostBridge` 用内插原始字符串（`ScriptCompiler.cs:92-105`），ID 通过字符串替换进入 C# 源码；当前 ID 是 `Guid.ToString("N")` 所以安全，但若允许任意 ID 就必须转义——这是一处隐性契约。

## 5. 综合结论

CSharpScript 的所有巧思不是炫技，而是把「动态编译的 C# 就是普通 CLR 程序集」这一根本事实，从**表示**（零转换层）、**查找**（显式归属 + 歧义报错）、**生命周期**（可卸载 ALC + 代理失效）、**异常**（单点解包）、**演化**（生成桥接 + 一次编译）五个维度都推到了自洽解。当前工作区的改造应当沿着同一条线收尾：删掉零调用者的 `StaticInvokeCore`，把调用收口到「泛型精确查找 + `CreateDelegate` 强类型委托」的代理工厂上——这不是风格偏好，而是基本事实②和③的共同要求。
