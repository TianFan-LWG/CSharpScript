# CSharpScript

[中文](https://github.com/TianFan-LWG/CSharpScript/blob/master/README.nuget.cn.md) | [English](https://github.com/TianFan-LWG/CSharpScript/blob/master/README.unget.en.md)

基于 .NET 10 的嵌入式 C# 脚本语言。脚本由 Roslyn 在宿主进程内编译并执行，直接复用 C# 类型系统、委托、异常与 GC，不引入独立虚拟机或额外运行时。

## 特性

- 直接使用 C# 语法与语言特性：泛型、委托、事件、async/await、记录、模式匹配等。
- 脚本与宿主之间传递的是普通 CLR 对象，无需类型转换层。
- 访问修饰符遵循标准 C# 语义：宿主可调用的成员显式声明 `public`；`private` 等非公开成员只在脚本内部可见。
- 新增 `import` 指令导入脚本文件；引用 C# 命名空间仍用 `using`。
- 提供显式静态/实例调用 API 和 `ScriptMethod` / `ScriptObject` 代理，方法归属明确，不会误匹配同名方法。
- 提供泛型委托代理：`CreateActionMethod` / `CreateFuncMethod` 等用 `typeof(T)` 定位重载、`CreateDelegate` 直接调用，绕开反射与装箱。
- 编译后的程序集由可卸载的 `AssemblyLoadContext` 加载。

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
