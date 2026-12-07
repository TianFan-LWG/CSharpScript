# CSharpScript

[中文](README.md) | [English](README.en.md)

基于 .NET 10 的嵌入式 C# 脚本语言。脚本由 Roslyn 在宿主进程内编译并执行，直接复用 C# 类型系统、委托、异常与 GC，不引入独立虚拟机或额外运行时。

## 特性

- 直接使用 C# 语法与语言特性：泛型、委托、事件、async/await、记录、模式匹配等。
- 脚本与宿主之间传递的是普通 CLR 对象，无需类型转换层。
- 访问修饰符遵循标准 C# 语义：宿主可调用的成员显式声明 `public`；`private` 等非公开成员只在脚本内部可见。
- 新增 `import` 指令导入脚本文件；引用 C# 命名空间仍用 `using`。
- 提供显式静态/实例调用 API 和 `ScriptMethod` / `ScriptObject` 代理，方法归属明确，不会误匹配同名方法。
- 提供泛型委托代理：`CreateActionMethod` / `CreateFuncMethod` 等用 `typeof(T)` 定位重载、`CreateDelegate` 直接调用，绕开反射与装箱。
- 编译后的程序集由可卸载的 `AssemblyLoadContext` 加载。

## 目录结构

```text
src/CSharpScript/         核心库：预处理、导入解析、编译、宿主 API
src/CSharpScript.Cli/     命令行：一次性调用与交互模式
tests/CSharpScript.Tests/ xUnit 单元测试与集成测试
tests/CSharpScript.Benchmarks/ BenchmarkDotNet 基准测试（静态/实例调用开销）
samples/                  示例脚本
docs/设计文档.md           设计方案
docs/基准测试报告.md       基准测试数据
```

## 快速开始

### 编写脚本

`samples/basic/math.scs`：

```csharp
public static class MathLib
{
    public static int Twice(int value) => value * 2;
}
```

`samples/basic/main.scs`：

```csharp
import "math.scs";

public static class BasicSample
{
    public static int Add(int a, int b) => MathLib.Twice(a) + b;
}
```

`import` 路径相对于当前脚本文件解析，会递归加载、按完整路径去重，并检测循环导入。可通过 `ScriptEngineOptions.SearchPaths` 配置额外搜索目录。`using` 保持 C# 原义，只作用于所在文件。

编译器默认注入以下全局 using：`System`、`System.Collections.Generic`、`System.IO`、`System.Linq`、`System.Net.Http`、`System.Threading`、`System.Threading.Tasks`。

### 从 C# 调用静态方法

静态方法必须显式指定所属类，提供两种写法：

```csharp
using CSharpScript;

using var engine = new ScriptEngine();
using var script = await engine.LoadFileAsync("samples/basic/main.scs");

int result = script.Invoke<int>("BasicSample", "Add", 2, 3);   // 类名 + 方法名
int same = script.Invoke<int>("BasicSample.Add", 2, 3);        // 点分隔类名.方法名
```

也支持命名空间限定名，例如 `Invoke<int>("My.Space.Calc", "Add", 1, 2)`。异步脚本方法使用 `InvokeAsync<T>`：

```csharp
int value = await script.InvokeAsync<int>("AsyncLib.ComputeAsync", 42);
```

> 注意：若唯一参数是 `string`，C# 重载解析会优先匹配 `Invoke(类名, 方法名, 参数)`。此时建议使用 `ScriptMethod` 代理，或显式传入参数数组 `new object?[] { "x" }`。

### ScriptMethod：静态方法代理

`CreateMethod` 明确查找某个类的静态方法并返回代理，之后主程序直接调用 `Invoke`：

```csharp
var add = script.CreateMethod("BasicSample.Add");
// 或 engine.CreateMethod(script, "BasicSample", "Add")
int result = add.Invoke<int>(2, 3);

// 同名方法分属不同类时互不影响
var first = script.CreateMethod("Alpha", "Run");
var second = script.CreateMethod("Beta", "Run");
```

重载方法可按参数类型创建代理：

```csharp
var runInt = script.CreateMethod("Ops.Run", [typeof(int)]);
var runText = engine.CreateMethod(script, "Ops", "Run", [typeof(string)]);
```

### 泛型委托代理：无反射调用

`CreateActionMethod` / `CreateFuncMethod` / `CreateAsyncActionMethod` / `CreateAsyncFuncMethod` 用泛型参数直接指定签名：先按 `typeof(T)` 定位匹配的重载（实参类型须可赋值给形参），再用 `CreateDelegate` 绑定成强类型委托。调用时不走 `MethodInfo.Invoke`，没有参数装箱，也不会产生 `TargetInvocationException`。

```csharp
// void 方法：参数类型由泛型给出
var reset = script.CreateActionMethod<int>("Counter.Reset");
reset.Invoke(0);

// 有返回值的方法：最后一个泛型参数是返回类型
var add = script.CreateFuncMethod<int, int, int>("Calc.Add");
int sum = add.Invoke(2, 3);

// 异步方法
var load = script.CreateAsyncFuncMethod<string, int>("Loader.LoadAsync");
int value = await load.InvokeAsync("key");
```

每类代理都支持 0~10 个参数，并提供「类名 + 方法名」与「点分隔全名」两种重载。同名重载由泛型参数区分，不会猜测：

```csharp
var byInt = script.CreateFuncMethod<int, string>("Ops.Run");     // Run(int)
var byText = script.CreateFuncMethod<string, string>("Ops.Run"); // Run(string)
```

与 `ScriptMethod` 的选择建议：需要运行时动态参数（`object[]`）用 `ScriptMethod`；签名在编译期已知、追求低开销用泛型委托代理。两者都在调用前检查脚本是否已释放。

### 调用脚本类实例与 ScriptObject

实例方法不再自动创建实例。用 `CreateObject` 显式创建 `ScriptObject` 代理：

```csharp
using var script = await engine.LoadFileAsync("samples/instance/main.scs");

var counter = script.CreateObject("Counter", 10);   // 调用带参构造
counter.Invoke("Add", 5);
int value = counter.Get<int>("Value");              // 15
```

`ScriptObject` 同时封装公开成员读写，只有脚本中声明为 `public` 的字段、属性和方法可被宿主访问；`private` 成员与普通 C# 一样仅在脚本内部可见，访问会抛出 `ScriptInvocationException`：

```csharp
counter.Set("StepSize", 100);               // 写公开属性
int next = counter.Invoke<int>("Next");     // 115
// counter.Set("_value", 1);                // 私有字段不可访问，抛 ScriptInvocationException
```

`Get<T>` / `Set<T>` 首次访问时按成员与参数类型创建强类型委托并缓存：属性直接绑定原生 getter / setter 方法，字段（无可绑定的方法）用表达式树编译读写，类型转换场景回退到表达式委托。后续调用不再做反射查找，只付一次普通委托调用成本。

静态公开字段与属性用 `ScriptMemberHelper` 为 `CompiledScript` 提供的扩展成员 `GetStatic` / `SetStatic`，按「类型名 + 成员名」定位，同样只有 `public` 静态成员可访问：

```csharp
int version = script.GetStatic<int>("Config", "Version");
script.SetStatic("Config", "Version", 2);
script.SetStatic<int>("Config.Version", 3);        // 点分隔全名写法
```

缓存与实例成员同构：先在 `CompiledScript` 上查「类型名 + 成员名 + 方向」唯一层，再查含泛型形状的形状层，未命中才查按声明类型分桶的类型级缓存，最后才反射查找并构建 `Func<T>` / `Action<T>` 委托。静态成员没有实例参数，不需要值类型闭包回退，读写委托可跨对象共享；缓存随 `CompiledScript.Dispose` 清空。

实例方法同样可绑定为泛型委托代理，委托会绑定到该 `ScriptObject` 持有的实例，重复创建会命中缓存。代理家族必须与方法返回类型匹配——`CreateActionMethod` 只能绑定 `void` 方法，样本里的 `Counter.Add` 返回 `int`，因此用 `CreateFuncMethod`：

```csharp
var add = counter.CreateFuncMethod<int, int>("Add");   // 参数 int，返回 int
int added = add.Invoke(5);
```

代理缓存分对象级与类型级，各自两层。对象级按「方法名 + 家族」与「方法名 + 家族 + 全部泛型参数类型」缓存绑定到本对象的代理；类型级缓存的是不绑定实例的开放委托包装，同样先按「方法名 + 家族」命中，未命中再按泛型形状查找并构建。因此方法名不重载时，连同一类型的**新对象**首次调用也不会再做反射查找，只付一次字典查表。第二层形状键只在方法名存在重载时才会用到。

`ScriptObject` 还提供与 `Create*` 家族一一对应的便捷调用，覆盖 0~10 个参数。泛型参数顺序统一为「参数类型…，返回类型」，最后一个泛型参数是返回类型：

```csharp
int added = counter.InvokeFunc<int, int>("Add", 5);          // int Add(int)
counter.InvokeAction("Reset");                               // void Reset()
await counter.InvokeAsyncAction("TouchAsync", 1);            // Task TouchAsync(int)
int value = await counter.InvokeAsyncFunc<int>("ReadAsync"); // Task<int> ReadAsync()
```

后三行的方法名是签名示例（样本 `Counter` 只定义了 `Add` / `Next`），脚本中需存在对应签名的 `void` / `Task` / `Task<T>` 方法。

也可以把已有实例传给底层重载：

```csharp
script.Invoke(counter.Instance, "Add", 1);
```

只读属性或只读字段写入会抛出 `ScriptInvocationException`。不同 `ScriptObject` 持有独立实例，状态互不共享。

### 脚本读写主程序变量

#### 方式一：变量桥 `HostVars`

宿主在 `ScriptEngineOptions.HostVariables` 中放入初始值，脚本通过编译器自动注入的 `HostVars` 类按名称读写。

脚本 `host-vars.scs`：

```csharp
static class S
{
    public static int Read() => HostVars.Get<int>("seed");
    public static void Write() => HostVars.Set("result", 42);
}
```

主程序：

```csharp
var options = new ScriptEngineOptions();
options.HostVariables["seed"] = 10;
using var engine = new ScriptEngine(options);
using var script = engine.LoadFile("host-vars.scs");

int seed = script.Invoke<int>("S.Read");   // 10
script.Invoke("S.Write");
int result = engine.GetHostVariable<int>("result");   // 42
engine.SetHostVariable("seed", 100);       // 宿主后续更新，脚本再次读取得到 100
```

`HostVars.Get<T>(name)` / `HostVars.Set(name, value)` 与非泛型重载均可使用；读取不存在的变量抛出 `KeyNotFoundException`。变量存储按 `ScriptEngine` 实例隔离，引擎释放后自动清理。`HostVars` 是保留类型名，脚本中不要重复定义。

#### 方式二：传入宿主对象

脚本和宿主共享同一个 CLR 对象，脚本可直接修改其字段、属性和调用方法。需要把宿主程序集加入引用。以下示例假设 `HostState` 位于宿主程序的 `MyApp` 命名空间。

脚本 `host-object.scs`：

```csharp
static class S
{
    public static void Bump(MyApp.HostState state) => state.Increment();
}
```

主程序：

```csharp
var options = new ScriptEngineOptions();
options.ExtraAssemblies.Add(typeof(MyApp.HostState).Assembly);
options.HostVariables["state"] = new MyApp.HostState();

using var engine = new ScriptEngine(options);
using var script = engine.LoadFile("host-object.scs");
script.Invoke("S.Bump", options.HostVariables["state"]!);
```

这种方式不需要 `HostVars`，适合传递复杂对象；变量桥适合按名称共享少量值。

### 命令行调用

```bash
dotnet run --project src/CSharpScript.Cli -- samples/basic/main.scs BasicSample.Add 2 3
# 输出: 7

dotnet run --project src/CSharpScript.Cli -- samples/instance/main.scs InstanceSample.Run
# 输出: 15

dotnet run --project src/CSharpScript.Cli -- samples/host-variables/main.scs HostVarsSample.Run
# 输出: 7
```

参数会自动尝试转换为 `int`、`long`、`double`、`bool`，否则按字符串传入。命令格式为：

```text
CSharpScript.Cli <脚本.scs> <类名.方法名> [参数...]
CSharpScript.Cli <脚本.scs>      # 加载后进入交互模式，变量名 $<文件名>
CSharpScript.Cli                 # 直接进入交互模式
```

CLI 按点分隔全名调用静态方法，类名必须显式写出。

### 交互模式

不带参数、或只给脚本路径时进入 REPL。交互模式把加载的脚本、脚本对象、静态方法句柄放进临时变量表，之后按 `变量.成员 参数...` 调用：

```text
> load samples/instance/main.scs
已加载 samples/instance/main.scs → $main
> obj $counter $main Counter 10
已创建对象 Counter → $counter
> $counter.Add 5
=> 15
> func $run $main InstanceSample.Run
已创建方法 InstanceSample.Run → $run
> $run.Invoke
=> 15
> vars
$main : Script(CSharpScript.User.…)
$counter : Object(Counter)
$result : Int32
$run : Method(InstanceSample.Run)
> exit
```

| 命令 | 说明 |
| --- | --- |
| `load <脚本路径> [变量名]` | 加载脚本，默认变量名取文件名并加 `$` 前缀 |
| `obj <变量名> <脚本变量> <类型名> [参数...]` | 创建脚本类型实例，变量名必须显式写出 |
| `func <变量名> <脚本变量> <类名.方法名> [参数个数]` | 创建静态方法句柄，变量名必须显式写出 |
| `mov <目标> <来源>` | 赋值，目标与来源可为 `变量名` 或 `变量名.成员`，来源另可为数字、`true`/`false` 或双引号字符串 |
| `print <变量名[.成员]> [...]` | 输出变量或成员的值，可一次给多个 |
| `vars` / `rm <变量名>` | 列出 / 移除临时变量（`del` 与 `rm` 同义） |
| `help` / `exit` | 显示帮助 / 退出（`?` 与 `help`、`quit` 与 `exit` 同义） |

`obj` 与 `func` 的第一个参数就是新变量名，没有默认名字；变量名可带 `$` 前缀（默认名一律带），不带也能用，但必须是合法标识符且不能与命令同名。**点号是成员访问符，显式给出的变量名里不能出现点号**（`load a.b.scs x.y` 会被拒绝）；`load` 的默认名会把文件名里的非法字符替换成下划线，所以 `load a.b.scs` 得到的是 `$a_b`。

调用行按 `CompiledScript` → `ScriptMethod` → `ScriptObject` 的顺序分派：脚本可用 `$main.Invoke BasicSample.Add 2 3` 或省略 `Invoke` 写 `$main.BasicSample.Add 2 3`；方法句柄用 `$run.Invoke`；对象用 `$counter.Add 5` 或 `$counter.Invoke Add 5`。

实参规则很严格：**只有数字、`true`/`false` 和双引号字符串是字面量，其余一律当临时变量名解析**，所以 `$main.Invoke BasicSample.Add 1 2` 传的是两个整数，而 `k.Invoke Kit.Echo "hi"` 传字符串，写成 `k.Invoke Kit.Echo hi` 会报 `未找到临时变量: hi，字符串参数请用双引号包裹`。类型名、方法名、脚本路径、变量名这些名称位置不受此限制，不需要引号。

```text
> k.Invoke Kit.Sum 1 2
=> 3
> mov total $result
已赋值 total = Int32
> k.Invoke Kit.Sum total 10
=> 13
```

`mov` 是浅赋值：赋值脚本或对象变量时两个名字指向同一实例，`mov c $counter` 之后 `c.Add 5` 与 `$counter.Add 5` 改的是同一个对象。

`mov` 与 `print` 都支持成员访问，点号前是变量名、点号后是成员路径：`mov a b.Num` 把 `b` 的 `Num` 成员读出来赋给 `a`，`mov b.Num a` 把 `a` 的值写进 `b` 的 `Num` 成员。

```text
> obj $counter $main Counter 10
已创建对象 Counter → $counter
> mov $v $counter.Value
已赋值 $v = Int32
> print $v
$v = 10
> mov $counter.StepSize 5
已赋值 $counter.StepSize = Int32
> $counter.Next
=> 15
```

成员来源按变量类型分流：脚本对象走实例成员缓存（公开字段与属性）；脚本句柄走静态成员缓存，必须写全 `变量.类型名.成员名`；其他宿主对象（含调用结果）走反射，支持多级路径如 `$obj.Items.Count`。写入要求该变量已存在，只读成员（无 setter 的属性、`readonly` 字段）会直接报错。

`print` 输出变量的值，一次可以给多个：标量按调用结果同样的格式（字符串带引号），脚本 / 方法 / 对象给 `Script(…)` / `Method(…)` / `Object(…)` 摘要，`$error` 给异常类型加消息。变量名可以省掉 `$` 前缀，`print counter` 会去匹配 `$counter`。

```text
> $counter.Add 5
=> 15
> print result counter
$result = 15
$counter = Object(Counter)
```

每次调用成功后返回值写入内置变量 `$result`，失败时异常写入 `$error`，两者互斥：成功会清掉 `$error`，失败会清掉 `$result`。所以可以直接 `$counter.Add $result` 把上一次结果当参数传下去。

## 主要 API

| 类型 | 说明 |
| --- | --- |
| `ScriptEngine` | 加载脚本（`LoadFile` / `LoadFileAsync` / `LoadSource` / `LoadSourceAsync`）与管理程序集生命周期，实现 `IDisposable`；`GetHostVariable` / `SetHostVariable` 读写主程序变量 |
| `ScriptEngineOptions` | 配置 `SearchPaths`、`ExtraAssemblies`、`ExtraReferences` 与初始 `HostVariables` |
| `CompiledScript` | 脚本句柄，提供显式静态方法 `Invoke` / `InvokeAsync`、`CreateMethod`、`CreateObject`，以及实例成员 `GetMember` / `SetMember` 读写；`CreateActionMethod` 等泛型代理与静态成员 `GetStatic` / `SetStatic` 由 `ScriptFuncHelper` / `ScriptMemberHelper` 以扩展成员提供 |
| `ScriptMethod` | 静态方法代理，由 `CreateMethod` 创建，`Invoke(参数)` 调用（反射路径） |
| `ScriptActionMethod<T…>` / `ScriptFuncMethod<T…,TResult>` | 泛型委托代理，由 `CreateActionMethod` / `CreateFuncMethod` 创建，强类型 `Invoke(参数)` |
| `ScriptAsyncActionMethod<T…>` / `ScriptAsyncFuncMethod<T…,TResult>` | 异步泛型委托代理，由 `CreateAsyncActionMethod` / `CreateAsyncFuncMethod` 创建，`InvokeAsync(参数)` |
| `ScriptObject` | 实例对象代理，由 `CreateObject` 创建，提供 `Invoke` / `Get` / `Set`、`CreateActionMethod<T…>` 及其便捷调用 `InvokeAction` / `InvokeFunc` / `InvokeAsyncAction` / `InvokeAsyncFunc` |
| `HostVars`（脚本内自动注入） | 脚本按名称读写主程序变量：`Get<T>` / `Set` |
| `ScriptCompilationException` | 编译失败，携带 Roslyn 诊断列表 |
| `ScriptImportException` | 导入路径不存在或循环导入 |
| `ScriptInvocationException` | 类/方法/成员不存在、重载歧义或调用失败 |

方法查找只发生在明确指定的类或实例上，不会跨类搜索；同名方法通过类名区分，同类重载可通过参数类型区分。脚本内部抛出的异常会原样传递给宿主，不会被反射包装。

### 错误处理

编译、导入与调用三个阶段各有对应异常，都位于 `CSharpScript.Exceptions` 命名空间。编译失败的异常携带原始 Roslyn 诊断，可直接打印：

```csharp
using CSharpScript.Exceptions;

try
{
    using var script = engine.LoadFile("bad.scs");
    script.Invoke("S.Run");
}
catch (ScriptCompilationException ex)
{
    foreach (var diagnostic in ex.Diagnostics)
    {
        Console.WriteLine($"{diagnostic.Id}: {diagnostic.GetMessage()}");
    }
}
catch (ScriptImportException ex)
{
    Console.WriteLine($"导入失败: {ex.Message}");   // 路径不存在或循环导入
}
catch (ScriptInvocationException ex)
{
    Console.WriteLine($"调用失败: {ex.Message}");   // 类/方法/成员不存在、重载歧义、私有成员访问
}
```

脚本体内未捕获的异常以原始类型抛出，不会被包成 `TargetInvocationException`。

## 构建与测试

```bash
dotnet build CSharpScript.slnx -c Release
dotnet test CSharpScript.slnx -c Release
dotnet run -c Release --project tests/CSharpScript.Benchmarks   # 调用开销基准
```

项目使用 `global.json` 固定 SDK 10.0.201，目标框架为 `net10.0`。当前 Release 构建 0 警告 0 错误，160 个测试全部通过；基准测试数据见 [docs/基准测试报告.md](docs/基准测试报告.md)。

## 限制

- 脚本在进程内以完全信任运行，不提供沙箱或权限隔离，只应加载可信来源。
- 宿主只能访问脚本中声明为 `public` 的类型成员；未显式修饰的声明按 C# 默认可访问性处理（顶层类型 `internal`、类成员 `private`）。
- 首期不支持热重载、调试器集成、动态 NuGet 引用。
  - 这里的「动态 NuGet 引用」只指脚本自己在运行期按包名引入 NuGet 包：脚本没有 `#r "nuget:..."` 这类预处理器，也没有包解析器。主程序安装并引用的 NuGet 包可以直接给脚本使用，把程序集加入 `ScriptEngineOptions.ExtraAssemblies`（或在编译期用 `ExtraReferences` 指定 dll 路径）即可，脚本里正常 `using`：

    ```csharp
    // 主程序已引用 Newtonsoft.Json
    options.ExtraAssemblies.Add(typeof(Newtonsoft.Json.JsonConvert).Assembly);
    ```

    ```csharp
    // 脚本直接使用该包，无需额外声明
    public static class JsonLib
    {
        public static string Dump() => Newtonsoft.Json.JsonConvert.SerializeObject(new { id = 1 });
    }
    ```

    默认引用集取宿主进程的 `TRUSTED_PLATFORM_ASSEMBLIES`，已经随主程序加载的包引用通常不必再显式添加。
- 导入脚本建议只包含类型声明；顶层语句仅用于入口脚本，同一次编译中只能有一个脚本使用顶层语句。

详细设计见 [docs/设计文档.md](docs/设计文档.md)。

## 许可证

本项目基于 [MIT 许可证](LICENSE) 开源。
