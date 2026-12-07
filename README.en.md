# CSharpScript

[中文](README.md) | [English](README.en.md)

An embedded C# scripting language built on .NET 10. Scripts are compiled and executed in-process by Roslyn, directly reusing the C# type system, delegates, exceptions and GC — no separate virtual machine or extra runtime.

## Features

- Uses C# syntax and language features directly: generics, delegates, events, async/await, records, pattern matching, and more.
- Values exchanged between scripts and the host are plain CLR objects; no type-conversion layer is needed.
- Access modifiers follow standard C# semantics: members that the host may call must be explicitly declared `public`; non-public members such as `private` are visible only inside the script.
- A new `import` directive imports script files; referencing C# namespaces still uses `using`.
- Explicit static/instance invocation APIs and `ScriptMethod` / `ScriptObject` proxies make method ownership unambiguous, so same-named methods are never mismatched.
- Generic delegate proxies: `CreateActionMethod` / `CreateFuncMethod` and friends locate overloads via `typeof(T)` and call through `CreateDelegate`, bypassing reflection and boxing.
- Compiled assemblies are loaded into an unloadable `AssemblyLoadContext`.

## Directory structure

```text
src/CSharpScript/         Core library: preprocessing, import resolution, compilation, host API
src/CSharpScript.Cli/     Command line: one-shot invocation and interactive mode
tests/CSharpScript.Tests/ xUnit unit and integration tests
tests/CSharpScript.Benchmarks/ BenchmarkDotNet benchmarks (static/instance invocation overhead)
samples/                  Sample scripts
docs/设计文档.md           Design document (Chinese)
docs/基准测试报告.md       Benchmark data (Chinese)
```

## Quick start

### Writing a script

`samples/basic/math.scs`:

```csharp
public static class MathLib
{
    public static int Twice(int value) => value * 2;
}
```

`samples/basic/main.scs`:

```csharp
import "math.scs";

public static class BasicSample
{
    public static int Add(int a, int b) => MathLib.Twice(a) + b;
}
```

`import` paths are resolved relative to the current script file; imports are loaded recursively, de-duplicated by full path, and circular imports are detected. Additional search directories can be configured through `ScriptEngineOptions.SearchPaths`. `using` keeps its C# meaning and applies only to the file it appears in.

The compiler injects the following global usings by default: `System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Net.Http`, `System.Threading`, `System.Threading.Tasks`.

### Calling static methods from C#

Static methods require the declaring class to be specified explicitly; two forms are supported:

```csharp
using CSharpScript;

using var engine = new ScriptEngine();
using var script = await engine.LoadFileAsync("samples/basic/main.scs");

int result = script.Invoke<int>("BasicSample", "Add", 2, 3);   // class name + method name
int same = script.Invoke<int>("BasicSample.Add", 2, 3);        // dot-separated class.method
```

Namespace-qualified names are supported as well, e.g. `Invoke<int>("My.Space.Calc", "Add", 1, 2)`. Asynchronous script methods use `InvokeAsync<T>`:

```csharp
int value = await script.InvokeAsync<int>("AsyncLib.ComputeAsync", 42);
```

> Note: when the only argument is a `string`, C# overload resolution prefers `Invoke(className, methodName, argument)`. In that case use a `ScriptMethod` proxy, or pass an explicit argument array `new object?[] { "x" }`.

### ScriptMethod: static method proxy

`CreateMethod` looks up a static method on a specific class and returns a proxy that the host then calls through `Invoke`:

```csharp
var add = script.CreateMethod("BasicSample.Add");
// or engine.CreateMethod(script, "BasicSample", "Add")
int result = add.Invoke<int>(2, 3);

// Same-named methods on different classes do not interfere with each other
var first = script.CreateMethod("Alpha", "Run");
var second = script.CreateMethod("Beta", "Run");
```

Overloaded methods can be proxied by parameter type:

```csharp
var runInt = script.CreateMethod("Ops.Run", [typeof(int)]);
var runText = engine.CreateMethod(script, "Ops", "Run", [typeof(string)]);
```

### Generic delegate proxies: reflection-free invocation

`CreateActionMethod` / `CreateFuncMethod` / `CreateAsyncActionMethod` / `CreateAsyncFuncMethod` take the signature directly as generic parameters: the matching overload is first located via `typeof(T)` (argument types must be assignable to parameter types), then bound into a strongly typed delegate with `CreateDelegate`. Calls do not go through `MethodInfo.Invoke`, so there is no argument boxing and no `TargetInvocationException`.

```csharp
// void method: parameter types come from the generic arguments
var reset = script.CreateActionMethod<int>("Counter.Reset");
reset.Invoke(0);

// method with a return value: the last generic parameter is the return type
var add = script.CreateFuncMethod<int, int, int>("Calc.Add");
int sum = add.Invoke(2, 3);

// asynchronous method
var load = script.CreateAsyncFuncMethod<string, int>("Loader.LoadAsync");
int value = await load.InvokeAsync("key");
```

Each proxy family supports 0 to 10 parameters and offers both "class name + method name" and "dot-separated full name" overloads. Overloads are distinguished by the generic arguments, never guessed:

```csharp
var byInt = script.CreateFuncMethod<int, string>("Ops.Run");     // Run(int)
var byText = script.CreateFuncMethod<string, string>("Ops.Run"); // Run(string)
```

Choosing between the two: use `ScriptMethod` when arguments are only known dynamically at runtime (`object[]`); use the generic delegate proxies when the signature is known at compile time and low overhead matters. Both check that the script has not been disposed before invoking.

### Calling script class instances and ScriptObject

Instances are not created automatically for instance methods. Use `CreateObject` to create a `ScriptObject` proxy explicitly:

```csharp
using var script = await engine.LoadFileAsync("samples/instance/main.scs");

var counter = script.CreateObject("Counter", 10);   // invoke the constructor with arguments
counter.Invoke("Add", 5);
int value = counter.Get<int>("Value");              // 15
```

`ScriptObject` also wraps reading and writing public members: only fields, properties and methods declared `public` in the script are reachable from the host; `private` members behave as in ordinary C# and are visible only inside the script — accessing them throws `ScriptInvocationException`:

```csharp
counter.Set("StepSize", 100);               // write a public property
int next = counter.Invoke<int>("Next");     // 115
// counter.Set("_value", 1);                // private field is inaccessible, throws ScriptInvocationException
```

On first access, `Get<T>` / `Set<T>` create and cache strongly typed delegates keyed by member and parameter types: properties bind directly to the native getter/setter method, fields (which have no bindable method) use expression-tree read/write, and type-conversion cases fall back to expression delegates. Subsequent calls perform no reflection lookup and pay only a normal delegate call.

Public static fields and properties use the `GetStatic` / `SetStatic` extension members that `ScriptMemberHelper` provides for `CompiledScript`, located by "type name + member name"; again only `public` static members are accessible:

```csharp
int version = script.GetStatic<int>("Config", "Version");
script.SetStatic("Config", "Version", 2);
script.SetStatic<int>("Config.Version", 3);        // dot-separated full name
```

Caching mirrors instance members: first a per-`CompiledScript` unique layer keyed by "type name + member name + direction", then a shape layer that includes the generic shape, then a type-level cache bucketed by declaring type, and only then a reflective lookup that builds the `Func<T>` / `Action<T>` delegate. Static members take no instance argument, so no value-type closure fallback is needed and the read/write delegates are shared across objects; the cache is cleared by `CompiledScript.Dispose`.

Instance methods can also be bound to generic delegate proxies; the delegate is bound to the instance held by that `ScriptObject`, and repeated creation hits the cache. The proxy family must match the method return type — `CreateActionMethod` only binds `void` methods, while the sample's `Counter.Add` returns `int` and therefore uses `CreateFuncMethod`:

```csharp
var add = counter.CreateFuncMethod<int, int>("Add");   // parameter int, returns int
int added = add.Invoke(5);
```

The proxy cache has object-level and type-level tiers, two layers each. The object level caches proxies bound to this object keyed by "method name + family" and by "method name + family + all generic argument types"; the type level caches open delegate wrappers that are not bound to an instance, first matched by "method name + family" and otherwise by generic shape. So for non-overloaded method names, even the first call on a **new object** of the same type performs no reflective lookup — only a dictionary lookup. The second shape-keyed layer is used only when the method name is overloaded.

`ScriptObject` also provides convenience calls mirroring the `Create*` family, covering 0 to 10 parameters. Generic parameters are always ordered "parameter types…, return type", with the return type last:

```csharp
int added = counter.InvokeFunc<int, int>("Add", 5);          // int Add(int)
counter.InvokeAction("Reset");                               // void Reset()
await counter.InvokeAsyncAction("TouchAsync", 1);            // Task TouchAsync(int)
int value = await counter.InvokeAsyncFunc<int>("ReadAsync"); // Task<int> ReadAsync()
```

The method names in the last three lines illustrate signatures (the sample `Counter` only defines `Add` / `Next`); the script must actually contain methods with the corresponding `void` / `Task` / `Task<T>` signatures.

An existing instance can also be passed to the lower-level overload:

```csharp
script.Invoke(counter.Instance, "Add", 1);
```

Writing to a read-only property or read-only field throws `ScriptInvocationException`. Different `ScriptObject` instances hold independent objects and do not share state.

### Sharing variables between script and host

#### Option 1: the variable bridge `HostVars`

The host puts initial values into `ScriptEngineOptions.HostVariables`, and the script reads and writes them by name through the automatically injected `HostVars` class.

Script `host-vars.scs`:

```csharp
static class S
{
    public static int Read() => HostVars.Get<int>("seed");
    public static void Write() => HostVars.Set("result", 42);
}
```

Host program:

```csharp
var options = new ScriptEngineOptions();
options.HostVariables["seed"] = 10;
using var engine = new ScriptEngine(options);
using var script = engine.LoadFile("host-vars.scs");

int seed = script.Invoke<int>("S.Read");   // 10
script.Invoke("S.Write");
int result = engine.GetHostVariable<int>("result");   // 42
engine.SetHostVariable("seed", 100);       // later host updates are visible to the script
```

Both `HostVars.Get<T>(name)` / `HostVars.Set(name, value)` and the non-generic overloads are available; reading a variable that does not exist throws `KeyNotFoundException`. Storage is isolated per `ScriptEngine` instance and cleaned up when the engine is disposed. `HostVars` is a reserved type name and must not be redefined in scripts.

#### Option 2: passing host objects

Scripts and the host share the same CLR object, so scripts can directly modify its fields and properties and call its methods. The host assembly must be added as a reference. The examples below assume `HostState` lives in the host program's `MyApp` namespace.

Script `host-object.scs`:

```csharp
static class S
{
    public static void Bump(MyApp.HostState state) => state.Increment();
}
```

Host program:

```csharp
var options = new ScriptEngineOptions();
options.ExtraAssemblies.Add(typeof(MyApp.HostState).Assembly);
options.HostVariables["state"] = new MyApp.HostState();

using var engine = new ScriptEngine(options);
using var script = engine.LoadFile("host-object.scs");
script.Invoke("S.Bump", options.HostVariables["state"]!);
```

This approach does not need `HostVars` and suits complex objects; the variable bridge suits sharing a few values by name.

### Command line

```bash
dotnet run --project src/CSharpScript.Cli -- samples/basic/main.scs BasicSample.Add 2 3
# output: 7

dotnet run --project src/CSharpScript.Cli -- samples/instance/main.scs InstanceSample.Run
# output: 15

dotnet run --project src/CSharpScript.Cli -- samples/host-variables/main.scs HostVarsSample.Run
# output: 7
```

Arguments are automatically converted to `int`, `long`, `double` or `bool` when possible, otherwise passed as strings. The command format is:

```text
CSharpScript.Cli <script.scs> <className.methodName> [args...]
CSharpScript.Cli <script.scs>      # load, then enter interactive mode with variable name $<fileName>
CSharpScript.Cli                   # enter interactive mode directly
```

The CLI invokes static methods by dot-separated full name, so the class name must be written out.

### Interactive mode

Run with no arguments, or with only a script path, to enter the REPL. Interactive mode puts loaded scripts, script objects and static method handles into a temporary variable table, after which you invoke them as `variable.member args...`:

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

| Command | Description |
| --- | --- |
| `load <script path> [variable name]` | Load a script; the default variable name is the file name with a `$` prefix |
| `obj <variable name> <script variable> <type name> [args...]` | Create an instance of a script type; the variable name is required |
| `func <variable name> <script variable> <className.methodName> [arg count]` | Create a static method handle; the variable name is required |
| `mov <target> <source>` | Assign; both sides may be `variableName` or `variableName.member`, and the source may also be a number, `true`/`false` or a double-quoted string |
| `print <variableName[.member]> [...]` | Print the value of one or more variables or members |
| `vars` / `rm <variable name>` | List / remove temporary variables (`del` is an alias of `rm`) |
| `help` / `exit` | Show help / quit (`?` is an alias of `help`, `quit` of `exit`) |

The first argument of `obj` and `func` is the new variable name — there is no default. Variable names may carry a `$` prefix (default names always do); omitting it also works, but the name must be a valid identifier and must not collide with a command name. **A dot means member access, so explicitly given variable names must not contain dots** (`load a.b.scs x.y` is rejected); the default name produced by `load` replaces invalid file-name characters with underscores, so `load a.b.scs` yields `$a_b`.

Invocation lines dispatch in the order `CompiledScript` → `ScriptMethod` → `ScriptObject`: for scripts use `$main.Invoke BasicSample.Add 2 3` or omit `Invoke` and write `$main.BasicSample.Add 2 3`; for method handles use `$run.Invoke`; for objects use `$counter.Add 5` or `$counter.Invoke Add 5`.

Argument rules are strict: **only numbers, `true`/`false` and double-quoted strings are literals; everything else is parsed as a temporary variable name**. So `$main.Invoke BasicSample.Add 1 2` passes two integers, while `k.Invoke Kit.Echo "hi"` passes a string; writing `k.Invoke Kit.Echo hi` fails with `未找到临时变量: hi，字符串参数请用双引号包裹`. Name positions — type names, method names, script paths, variable names — are exempt and need no quotes.

```text
> k.Invoke Kit.Sum 1 2
=> 3
> mov total $result
已赋值 total = Int32
> k.Invoke Kit.Sum total 10
=> 13
```

`mov` is a shallow assignment: assigning a script or object variable makes both names refer to the same instance, so after `mov c $counter`, `c.Add 5` and `$counter.Add 5` modify the same object.

`mov` and `print` both support member access, where the part before the dot is a variable name and the part after it is a member path: `mov a b.Num` reads `b`'s `Num` member and assigns it to `a`; `mov b.Num a` writes the value of `a` into `b`'s `Num` member.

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

Member sources are routed by variable type: script objects use the instance-member cache (public fields and properties); script handles use the static-member cache and must be written in full as `variable.typeName.memberName`; other host objects (including invocation results) use reflection and support multi-level paths such as `$obj.Items.Count`. Writing requires the variable to exist; read-only members (properties without a setter, `readonly` fields) fail immediately.

`print` outputs variable values, several at a time: scalars use the same format as invocation results (strings are quoted), while scripts / methods / objects print a `Script(…)` / `Method(…)` / `Object(…)` summary and `$error` prints the exception type plus message. The `$` prefix may be omitted, so `print counter` matches `$counter`.

```text
> $counter.Add 5
=> 15
> print result counter
$result = 15
$counter = Object(Counter)
```

After each successful call the return value is stored in the built-in variable `$result`; on failure the exception goes to `$error`. The two are mutually exclusive: success clears `$error`, failure clears `$result`. So you can pass the previous result straight through with `$counter.Add $result`.

## Main API

| Type | Description |
| --- | --- |
| `ScriptEngine` | Loads scripts (`LoadFile` / `LoadFileAsync` / `LoadSource` / `LoadSourceAsync`) and manages assembly lifetime; implements `IDisposable`; `GetHostVariable` / `SetHostVariable` read and write host variables |
| `ScriptEngineOptions` | Configures `SearchPaths`, `ExtraAssemblies`, `ExtraReferences` and the initial `HostVariables` |
| `CompiledScript` | Script handle: explicit static calls `Invoke` / `InvokeAsync`, plus `CreateMethod`, `CreateObject`, and instance member access via `GetMember` / `SetMember`; generic proxies such as `CreateActionMethod` and the static member accessors `GetStatic` / `SetStatic` are supplied as extension members by `ScriptFuncHelper` / `ScriptMemberHelper` |
| `ScriptMethod` | Static method proxy created by `CreateMethod`, invoked via `Invoke(args)` (reflection path) |
| `ScriptActionMethod<T…>` / `ScriptFuncMethod<T…,TResult>` | Generic delegate proxies created by `CreateActionMethod` / `CreateFuncMethod`, with strongly typed `Invoke(args)` |
| `ScriptAsyncActionMethod<T…>` / `ScriptAsyncFuncMethod<T…,TResult>` | Asynchronous generic delegate proxies created by `CreateAsyncActionMethod` / `CreateAsyncFuncMethod`, with `InvokeAsync(args)` |
| `ScriptObject` | Instance object proxy created by `CreateObject`, offering `Invoke` / `Get` / `Set`, `CreateActionMethod<T…>` and the convenience calls `InvokeAction` / `InvokeFunc` / `InvokeAsyncAction` / `InvokeAsyncFunc` |
| `HostVars` (injected into scripts) | Script-side named read/write access to host variables: `Get<T>` / `Set` |
| `ScriptCompilationException` | Compilation failure, carrying the Roslyn diagnostics |
| `ScriptImportException` | Import path does not exist or a circular import was detected |
| `ScriptInvocationException` | Missing class/method/member, ambiguous overload, or invocation failure |

Method lookup happens only on an explicitly specified class or instance and never searches across classes; same-named methods are distinguished by class name, and overloads within a class by parameter type. Exceptions thrown inside a script propagate to the host unchanged and are not wrapped by reflection.

### Error handling

Compilation, import and invocation each have a dedicated exception, all in the `CSharpScript.Exceptions` namespace. Compilation failures carry the original Roslyn diagnostics, which can be printed directly:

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
    Console.WriteLine($"导入失败: {ex.Message}");   // path missing or circular import
}
catch (ScriptInvocationException ex)
{
    Console.WriteLine($"调用失败: {ex.Message}");   // missing class/method/member, ambiguous overload, private member access
}
```

Exceptions left uncaught in a script body are thrown as their original types and are never wrapped into `TargetInvocationException`.

## Build and test

```bash
dotnet build CSharpScript.slnx -c Release
dotnet test CSharpScript.slnx -c Release
dotnet run -c Release --project tests/CSharpScript.Benchmarks   # invocation overhead benchmarks
```

The project pins SDK 10.0.201 via `global.json` and targets `net10.0`. The Release build currently reports 0 warnings and 0 errors, with all 160 tests passing; benchmark data is in [docs/基准测试报告.md](docs/基准测试报告.md).

## Limitations

- Scripts run in-process with full trust; there is no sandbox or permission isolation, so only load scripts from trusted sources.
- The host can only access type members declared `public` in the script; declarations without an explicit modifier follow C# default accessibility (top-level types are `internal`, class members are `private`).
- The first release does not support hot reload, debugger integration, or dynamic NuGet references.
  - "Dynamic NuGet references" means only that a script cannot pull in a NuGet package by name at runtime: scripts have no `#r "nuget:..."` preprocessor and no package resolver. NuGet packages installed and referenced by the host application can be used by scripts directly — add the assembly to `ScriptEngineOptions.ExtraAssemblies` (or point `ExtraReferences` at the dll path at compile time) and use it with a normal `using`:

    ```csharp
    // the host application already references Newtonsoft.Json
    options.ExtraAssemblies.Add(typeof(Newtonsoft.Json.JsonConvert).Assembly);
    ```

    ```csharp
    // the script uses the package as-is
    public static class JsonLib
    {
        public static string Dump() => Newtonsoft.Json.JsonConvert.SerializeObject(new { id = 1 });
    }
    ```

    The default reference set comes from the host process's `TRUSTED_PLATFORM_ASSEMBLIES`, so packages already loaded with the host usually need no explicit registration.
- Imported scripts should contain only type declarations; top-level statements are meant for entry scripts, and only one script in a compilation may use them.

See [docs/设计文档.md](docs/设计文档.md) for the detailed design (Chinese).

## License

Released under the [MIT License](LICENSE).
