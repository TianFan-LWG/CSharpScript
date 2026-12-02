# CSharpScript 基础层与领域模型演化分析报告

> 分析对象：`D:\Projects\DotNet\CSharpScript` 的 git 历史
> 分析日期：2026-12-02
> 依据：`git log --all --reverse`（15 个提交，全部发生在 2026-12-01）+ 关键提交逐文件 diff + 工作区未提交改动
> 结论先行：这个项目不是「慢慢长出来」的，而是**先写死设计方案、再按阶段逐层落地**，最后在宿主 API 层发生了一次决定性范式切换——从「按名字猜方法 + 自动建实例」改为「显式类名 + 代理对象」。当前工作区的 `StaticInvokeCore → CreateActionMethod` 改造，正是这次切换的第二次余震。

## 1. 演化时间线总览

| 阶段 | 提交 | 日期 | 内容 | 类型 |
| --- | --- | --- | --- | --- |
| 起点 | `8857175` chore: 初始化仓库与需求文档 | 2026-12-01 | `.gitignore`、`global.json`、需求文档 | 需求基线 |
| 设计 | `aba3e76` docs: 添加脚本语言设计方案 | 2026-12-01 | `docs/设计文档.md`：确定 Roslyn 编译、一次编译、import 语法、阶段划分 | 范式确立 |
| A | `14af30a` feat: 阶段1 源码预处理与项目骨架 | 2026-12-01 | `SourcePreprocessor`、`ImportStatement`、`PreprocessResult` + 单测 | 增量（基础层） |
| B | `e255adb` feat: 阶段2 导入解析 | 2026-12-01 | `ImportResolver`、`ScriptSource`、`ScriptImportException` + 单测 | 增量（基础层） |
| C | `9a3aa8a` feat: 阶段3 访问修饰符重写 | 2026-12-01 | `PublicSyntaxRewriter` + `TestCompilation` + 单测 | 增量（基础层） |
| D | `fd2f76c` feat: 阶段4 编译与程序集加载 | 2026-12-01 | `ScriptCompiler`、`LoadedScriptAssembly`、`ScriptLoadContext`、`ScriptCompilationException`；同步更新设计文档 | 增量（基础层闭环） |
| E | `f46e0d3` feat: 阶段5 宿主 API | 2026-12-01 | `CompiledScript`、`ScriptEngine`、`ScriptEngineOptions`、`ScriptInvocationException` | 增量（应用层） |
| F | `e92beae` feat: 阶段6 CLI 与示例 | 2026-12-01 | CLI 三件套、samples/basic、features、集成测试 | 增量（应用层） |
| 文档 | `d9f18b0` docs: 添加项目 README | 2026-12-01 | README 首次出现 | 文档沉淀 |
| 修复 | `edcae3a` fix: 修复重复解析同一脚本时返回空列表 | 2026-12-01 | `ImportResolver.cs` + 单测 | 缺陷修复（基础层） |
| 文档 | `d57c972` docs: 补充脚本类实例调用示例与测试 | 2026-12-01 | samples/instance、InstanceMethodTests | 文档+测试 |
| G | `b182251` feat: 支持主程序与脚本双向变量访问 | 2026-12-01 | `HostVariableStore`（新）、`ScriptCompiler`、`CompiledScript`、`ScriptEngine`、`ScriptEngineOptions`、samples/host-variables、HostVariableTests | **领域需求反向驱动基础层** |
| **H** | **`86f2dd9` refactor: 显式类名调用与 ScriptMethod/ScriptObject 代理** | 2026-12-01 | `CompiledScript.cs`（263 行变动）、`ScriptEngine.cs`、`ScriptMethod.cs`（新）、`ScriptObject.cs`（新）、5 个测试文件 | **决定性范式切换** |
| 文档 | `e3e5535` docs: 同步显式调用与代理 API 说明 | 2026-12-01 | README + 设计文档 | 文档追认 |
| 文档 | `07fe656` docs: 拆分宿主变量章节的脚本与示例代码 | 2026-12-01 | README | 文档整理 |
| I | `21effff` 使用顶级语句 | 2026-12-01 | `Cli/Program.cs`（7 行→4 行） | 语言特性升级 |
| J | `a14d891` 使用线程安全字典缓存 | 2026-12-01 | `CompiledScript.cs`：`Dictionary` + `lock` → `ConcurrentDictionary` | 并发强化 |
| 进行中 | 工作区未提交 | 2026-12-02 | `Extensions.cs`（24 个 `StaticInvokeCore` + 2 个 `CreateActionMethod`）、`ScriptActionMethod.cs`、`ScriptObjectActionMethod.cs`、`TypesHelper.cs`；修改 `CompiledScript.cs`、`ScriptObject.cs` | 第二次边界重划 |

### 时间线读法

15 个提交在 1 天内完成，且严格遵循设计文档第 6 节「每个阶段完成后运行 dotnet test，通过后单独提交 git」（`docs/设计文档.md:160-169`）。也就是说，**提交历史本身就是设计文档的执行日志**：A~F 六个阶段一一对应，没有跳跃。真正值得深挖的只有两个点——G（领域需求反向驱动基础层）和 H（决定性重构）。

## 2. 阶段 H 决定性重构深挖：`86f2dd9`

`git show 86f2dd9 --stat` 显示 9 个文件、398 行增加、173 行删除，其中 `CompiledScript.cs` 独占 263 行变动。这是全项目唯一一次「推翻既有调用范式」的提交。

### 2.1 旧范式（提交前）：按名字猜方法 + 自动建实例

`git show 86f2dd9^:src/CSharpScript/CompiledScript.cs` 中的入口是单参数的：

```csharp
public object? Invoke(string name, params object?[]? args)
{
    ThrowIfDisposed();
    ArgumentException.ThrowIfNullOrWhiteSpace(name);
    var arguments = args ?? [];
    var method = FindMethod(name, arguments.Length);
    var target = method.IsStatic ? null : GetInstance(method.DeclaringType!);  // 自动建实例
    return method.Invoke(target, arguments);
}
```

同时存在 `GetInstance(string typeName)` 和按委托类型缓存的 `GetFunction<TDelegate>` / `CreateDelegate<TDelegate>` 系列（`git show 86f2dd9 -- CompiledScript.cs` 的删除段，约 5 个 Func 重载）。旧范式的隐含假设是：**方法名足够唯一、实例可以按需自动创建**。

### 2.2 新范式（提交后）：显式类名 + 代理对象

```csharp
public object? Invoke(string typeName, string methodName, params object?[]? args)   // 两段式
public object? Invoke(string qualifiedName, params object?[]? args)                // 点分隔式
public object? Invoke(object instance, string methodName, params object?[]? args)  // 显式实例
public ScriptMethod CreateMethod(string typeName, string methodName, int? parameterCount = null)
public ScriptObject CreateObject(string typeName, params object?[]? args)
```

`_instances` 字段被删除，`GetInstance` 消失；新增 `ScriptMethod.cs`（25 行）和 `ScriptObject.cs`（29 行）两个代理类。

### 2.3 语义移动对照表

| 旧位置 | 新位置 | 职责变化 |
| --- | --- | --- |
| `CompiledScript.GetInstance(string typeName)` | `CompiledScript.CreateObject(typeName, args)` → `ScriptObject` | 「按类型缓存单例」→「每次显式创建、状态独立」 |
| `CompiledScript.GetFunction<TResult>(name)` 等 5 个重载 | `CompiledScript.CreateMethod(...)` → `ScriptMethod` | 「按签名名返回委托」→「先绑定 MethodInfo，再按调用点决定如何执行」 |
| `CompiledScript.FindMethod(name, argCount)` | `FindStaticMethod` / `FindInstanceMethod` / `FindMethod(...)` | 全局名字查找 → 限定在明确类型/实例内 |
| `CompiledScript.Invoke` 内的 try/catch | 下沉到 `InvokeCore(method, target, args)` | 调用逻辑与异常解包分离，代理可复用 |
| `InvokeAsync<T>` 内的 switch 分支 | 上提到 `AwaitResult<T>(object? result)` | 结果适配成为公共静态工具（`ScriptMethod`/`ScriptObject` 共用） |
| `tests/ProxyApiTests.cs`（新） | — | 新增「同名方法分属不同类」「重载按参数类型区分」「代理随脚本失效」三组契约测试 |

### 2.4 三条分层本质

1. **归属从「隐含」变成「显式」**：旧 API 靠全库唯一方法名，新 API 要求 `typeName.methodName` 或 `instance + methodName`。`ProxyApiTests.SameNamedStaticMethodsAreDistinguishedByClassName`（`8-24`）用 `Alpha.Value` / `Beta.Value` 把这条契约钉死。
2. **状态从「共享」变成「隔离」**：删掉 `_instances` 后，`ScriptObject_CallsInstanceMethodWithExplicitObjectOnly`（`InstanceMethodTests.cs:71-80`）验证不再有隐式实例；`SeparateObjectsHaveIndependentState`（`60-69`）验证显式对象各自独立。
3. **查找从「每次猜」变成「先绑定后调用」**：`ScriptMethod` 持有 `MethodInfo`，`TypeName`/`MethodName` 可回读（`ScriptMethod.cs:16-18`），代理一创建就锁定目标。

## 3. 阶段 G：领域需求反向驱动基础层

`b182251`（双向变量访问）是最典型的「新领域能力倒逼基础层改动」证据。它不只是加了 API，而是**同时改了编译器**：

- 新增 `HostVariableStore.cs`（按 `_bridgeId` 隔离的并发存储）；
- `ScriptCompiler` 增加 `_hostVariablesId` 字段与 `BuildHostBridge(id)`（`ScriptCompiler.cs:24,49-56,92-105`），把 `HostVars` 类作为生成树注入**每一次编译**；
- `ScriptEngine` 生成 `_bridgeId = Guid.NewGuid().ToString("N")`（`ScriptEngine.cs:14`），构造时 `HostVariableStore.Initialize`，释放时 `Remove`（`21,121`）；
- `CompiledScript` 增加 `CreateObject` 之外的成员读写 API（`GetMember`/`SetMember`），支撑 `ScriptObject.Get<T>`/`Set`；
- `ScriptEngineOptions.HostVariables` 成为新的配置入口（`ScriptEngineOptions.cs:14-15`）。

**抽象下沉的证据**：`HostVars` 是「脚本侧概念」，但它的实现被下沉到了 `ScriptCompiler`（生成代码）和 `HostVariableStore`（运行时存储）两层；宿主侧只暴露 `GetHostVariable<T>` / `SetHostVariable<T>`。这个方向（领域语义下沉为编译期注入 + 基础存储）让变量桥对调用代理完全透明——`ScriptMethod`/`ScriptObject` 不需要知道 `HostVars` 的存在。

## 4. 演化规律对比表

| 维度 | 演化前（阶段 E/F，或 H 之前） | 演化后（H 之后 + 工作区） | 证据 |
| --- | --- | --- | --- |
| 方法归属 | 单个 `name`，全局查找 | `typeName + methodName` / `instance + methodName` | `CompiledScript.cs:29-64` |
| 实例生命周期 | `GetInstance` 按类型缓存，可隐式创建 | `CreateObject` 显式创建，状态独立 | 删除 `_instances`；`InstanceMethodTests.cs:60-69` |
| 返回值处理 | `Invoke` 内 switch + `InvokeAsync` 内联 | `ConvertResult<T>` / `AwaitResult<T>` 静态工具，代理共用 | `CompiledScript.cs:159-176` |
| 可复用调用单元 | `GetFunction<TDelegate>` 返回裸委托 | `ScriptMethod` 代理（可回读类型/方法名） | `ScriptMethod.cs:5-25` |
| 异常解包位置 | 分散在 `Invoke` 与 `GetFunction` 回退闭包中 | 收敛到 `InvokeCore` 一处 | `CompiledScript.cs:145-157` |
| 方法查找缓存 | `Dictionary` + `lock _gate` | `ConcurrentDictionary`，锁只保留在编译入口 | `a14d891` diff |
| 变量共享 | 无 | `HostVars` 编译期注入 + 按引擎 ID 隔离的静态存储 | `ScriptCompiler.cs:92-105`、`HostVariableStore.cs:7-8` |
| 测试重心 | 功能是否可调用 | 归属是否明确、状态是否隔离、代理是否随脚本失效 | `ProxyApiTests.cs`（H 新增） |
| 宿主 API 形态 | 动态反射为主 | 静态/反射并存，正转向强类型委托代理 | `Extensions.cs:13-374` |

## 5. 驱动力量

1. **范式觉醒（设计驱动）**：`aba3e76` 先写死「一次 CSharpCompilation + 可卸载 ALC」，后续所有阶段都是执行，没有出现架构层面的反复。这是最省成本的一种演化——先把不可变决策定下来。
2. **歧义驱动（正确性压力）**：H 的直接触发点是「同名方法」与「实例状态」不再是理论问题（测试文件 `ProxyApiTests.cs` 新增 69 行），于是把隐含假设全部改成显式参数。
3. **领域需求反向驱动（变量桥）**：双向变量访问迫使编译器、宿主门面、配置对象、测试同时改动，把「脚本读宿主变量」从特例变成编译期基础设施。
4. **并发压力驱动（工程收敛）**：`a14d891` 把方法缓存换成 `ConcurrentDictionary`，并保留 `ScriptEngine` 编译入口的锁——区分了「读多写少缓存」与「稀缺资源创建」两种并发场景。

## 6. 当前工作区：第二次边界重划（未提交）

工作区改动显示了一条与 H 同构、但更激进的迁移：

```text
StaticInvokeCore（24 个 internal 重载，零调用者）
   ↓ 意图
CreateActionMethod（public 工厂）→ ScriptActionMethod / ScriptActionMethod<T>（强类型委托代理）
```

证据：

- `git grep StaticInvokeCore HEAD` 无结果——这 24 个方法在已提交历史中不存在，是工作区全新写入且**无任何调用点**（全库检索只命中 `Extensions.cs` 自身定义）。
- `CompiledScript.cs` 的三个成员被改为 `internal`（`FindStaticMethod`、`FindInstanceMethod`、`ThrowIfDisposed`），以便 `extension(CompiledScript self)` 访问。
- `ScriptObject.cs` 被加入 `_actions` 并发缓存与 `InvokeActionMethod`，试图给实例方法同样的代理能力，但处于未完成状态（两个同签名 `InvokeActionMethod`、引用了尚未定义的 `ScriptObjectActionMethod<T>`）。

因此，当前改造的**正确收尾方式**不是修补 `StaticInvokeCore`（它没有被任何东西依赖），而是完成 `CreateActionMethod` 一侧的代理类型与工厂，并撤销因它而放宽的可见性——除非新代理确实需要访问内部查找逻辑。
