# CSharpScript

基于 .NET 10 的嵌入式 C# 脚本语言。脚本由 Roslyn 在宿主进程内编译并执行，直接复用 C# 类型系统、委托、异常与 GC，不引入独立虚拟机或额外运行时。

## 特性

- 直接使用 C# 语法与语言特性：泛型、委托、事件、async/await、记录、模式匹配等。
- 脚本与宿主之间传递的是普通 CLR 对象，无需类型转换层。
- 脚本内所有声明自动公开，包括 `private` 成员，宿主可直接调用。
- 新增 `import` 指令导入脚本文件；引用 C# 命名空间仍用 `using`。
- 提供简洁宿主 API，可调用脚本函数、获取强类型委托。
- 编译后的程序集由可卸载的 `AssemblyLoadContext` 加载。

## 目录结构

```text
src/CSharpScript/         核心库：预处理、导入解析、重写、编译、宿主 API
src/CSharpScript.Cli/     命令行加载器
tests/CSharpScript.Tests/ xUnit 单元测试与集成测试
samples/                  示例脚本
docs/设计文档.md           设计方案
```

## 快速开始

### 编写脚本

`samples/basic/math.scs`：

```csharp
static class MathLib
{
    private static int Twice(int value) => value * 2;
}
```

`samples/basic/main.scs`：

```csharp
import "math.scs";

static class BasicSample
{
    public static int Add(int a, int b) => MathLib.Twice(a) + b;
}
```

`import` 路径相对于当前脚本文件解析，会递归加载、按完整路径去重，并检测循环导入。可通过 `ScriptEngineOptions.SearchPaths` 配置额外搜索目录。`using` 保持 C# 原义，只作用于所在文件。

编译器默认注入以下全局 using：`System`、`System.Collections.Generic`、`System.IO`、`System.Linq`、`System.Net.Http`、`System.Threading`、`System.Threading.Tasks`。

### 从 C# 调用

```csharp
using CSharpScript;

using var engine = new ScriptEngine();
using var script = await engine.LoadFileAsync("samples/basic/main.scs");

int result = script.Invoke<int>("Add", 2, 3);          // 7
Func<int, int, int> add = script.GetFunction<int, int, int>("Add");
int typedResult = add(2, 3);                          // 7
```

也可加载内存源码：

```csharp
using var script = await engine.LoadSourceAsync("inline.scs", "static class Lib { public static int Twice(int x) => x * 2; }");
Console.WriteLine(script.Invoke<int>("Twice", 21));
```

异步脚本函数使用 `InvokeAsync<T>`：

```csharp
int value = await script.InvokeAsync<int>("ComputeAsync", 42);
```

### 命令行调用

```bash
dotnet run --project src/CSharpScript.Cli -- samples/basic/main.scs Add 2 3
# 输出: 7
```

参数会自动尝试转换为 `int`、`long`、`double`、`bool`，否则按字符串传入。命令格式为：

```text
CSharpScript.Cli <脚本.scs> <函数名> [参数...]
```

## 主要 API

| 类型 | 说明 |
| --- | --- |
| `ScriptEngine` | 加载脚本与管理程序集生命周期，实现 `IDisposable` |
| `ScriptEngineOptions` | 配置搜索路径、附加程序集与 `MetadataReference` |
| `CompiledScript` | 脚本句柄，提供 `Invoke`、`InvokeAsync`、`GetFunction` |
| `ScriptCompilationException` | 编译失败，携带 Roslyn 诊断列表 |
| `ScriptImportException` | 导入路径不存在或循环导入 |
| `ScriptInvocationException` | 函数不存在或调用失败 |

脚本函数查找优先级为公开静态方法，其次公开实例方法（自动创建并缓存实例）。脚本内部抛出的异常会原样传递给宿主，不会被反射包装。

## 构建与测试

```bash
dotnet build CSharpScript.slnx -c Release
dotnet test CSharpScript.slnx -c Release
```

项目使用 `global.json` 固定 SDK 10.0.201，目标框架为 `net10.0`。当前 Release 构建 0 警告 0 错误，53 个测试全部通过。

## 限制

- 脚本在进程内以完全信任运行，不提供沙箱或权限隔离，只应加载可信来源。
- 首期不支持热重载、调试器集成、动态 NuGet 引用。
- 导入脚本建议只包含类型声明；顶层语句仅用于入口脚本，同一次编译中只能有一个脚本使用顶层语句。

详细设计见 [docs/设计文档.md](docs/设计文档.md)。
