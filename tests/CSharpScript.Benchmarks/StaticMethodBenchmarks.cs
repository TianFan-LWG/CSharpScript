using System.Reflection;
using BenchmarkDotNet.Attributes;

namespace CSharpScript.Benchmarks;

/// <summary>
/// 静态方法代理的调用路径对比（同一组内比较，不与实例组跨组比较）：
/// 原生调用下限、反射调用、每次重建委托、缓存代理直接调用、便捷入口缓存命中。
/// </summary>
[MemoryDiagnoser]
[SimpleJob(warmupCount: 3, iterationCount: 5)]
public class StaticMethodBenchmarks
{
    private const string Source = """
        public static class MathOps
        {
            public static int Add(int a, int b) => a + b;
        }
        """;

    private ScriptEngine _engine = null!;
    private CompiledScript _script = null!;
    private ScriptFuncMethod<int, int, int> _proxy = null!;
    private MethodInfo _method = null!;
    private readonly int _a = 3;
    private readonly int _b = 4;

    [GlobalSetup]
    public void Setup()
    {
        _engine = new ScriptEngine();
        _script = _engine.LoadSource("static-bench.scs", Source);
        _proxy = _script.CreateFuncMethod<int, int, int>("MathOps", "Add");
        _method = _script.Assembly.GetType("MathOps")!.GetMethod("Add")!;

        if (_script.InvokeFunc<int, int, int>("MathOps", "Add", _a, _b) != _a + _b)
        {
            throw new InvalidOperationException("基准前置校验失败");
        }
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        _script.Dispose();
        _engine.Dispose();
    }

    /// <summary>原生静态方法调用，脚本层开销为零的参照下限。</summary>
    [Benchmark]
    public int Native_Direct() => NativeAdd(_a, _b);

    /// <summary>反射调用：FindStaticMethod 查表 + MethodInfo.Invoke + 参数装箱。</summary>
    [Benchmark(Baseline = true)]
    public object? Reflection_Invoke() => _script.Invoke("MathOps", "Add", _a, _b);

    /// <summary>改造前的做法：每次调用都 CreateDelegate 新建委托再调用。</summary>
    [Benchmark]
    public int Delegate_RebuildEachCall() =>
        ((Func<int, int, int>)_method.CreateDelegate(typeof(Func<int, int, int>)))(_a, _b);

    /// <summary>持有缓存代理后直接调用，只剩一次空检查与委托调用。</summary>
    [Benchmark]
    public int Proxy_Cached() => _proxy.Invoke(_a, _b);

    /// <summary>便捷入口 script.InvokeFunc：缓存键拼接 + 代理查表 + 委托调用。</summary>
    [Benchmark]
    public int Helper_CacheHit() => _script.InvokeFunc<int, int, int>("MathOps", "Add", _a, _b);

    private static int NativeAdd(int a, int b) => a + b;
}
