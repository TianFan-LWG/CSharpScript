using BenchmarkDotNet.Attributes;

namespace CSharpScript.Benchmarks;

/// <summary>
/// 实例方法代理的调用路径对比（同一组内比较，不与静态组跨组比较）：
/// 原生调用下限、反射调用、缓存代理直接调用、便捷入口缓存命中、新建对象后的首次调用。
/// </summary>
[MemoryDiagnoser]
[SimpleJob(warmupCount: 3, iterationCount: 5)]
public class InstanceMethodBenchmarks
{
    private const string Source = """
        public class Counter
        {
            private int _value;
            public int Add(int a, int b) => _value + a + b;
            public void Accumulate(int x) => _value += x;
        }
        """;

    private ScriptEngine _engine = null!;
    private CompiledScript _script = null!;
    private ScriptObject _object = null!;
    private ScriptObjectFuncMethod<int, int, int> _proxy = null!;
    private readonly NativeCounter _native = new();
    private readonly int _a = 3;
    private readonly int _b = 4;

    [GlobalSetup]
    public void Setup()
    {
        _engine = new ScriptEngine();
        _script = _engine.LoadSource("instance-bench.scs", Source);
        _object = _script.CreateObject("Counter");
        _proxy = _object.CreateFuncMethod<int, int, int>("Add");

        if (_object.InvokeFunc<int, int, int>("Add", _a, _b) != _a + _b)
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

    /// <summary>原生实例方法调用，脚本层开销为零的参照下限。</summary>
    [Benchmark]
    public int Native_Direct() => _native.Add(_a, _b);

    /// <summary>反射调用：FindInstanceMethod 查表 + MethodInfo.Invoke + 参数装箱。</summary>
    [Benchmark(Baseline = true)]
    public object? Reflection_Invoke() => _script.Invoke(_object.Instance, "Add", _a, _b);

    /// <summary>持有缓存代理后直接调用：校验脚本未释放 + 开放委托 + 实例转换。</summary>
    [Benchmark]
    public int Proxy_Cached() => _proxy.Invoke(_a, _b);

    /// <summary>便捷入口 scriptObject.InvokeFunc：对象级缓存 + 类型级双层缓存 + 开放委托。</summary>
    [Benchmark]
    public int Helper_CacheHit() => _object.InvokeFunc<int, int, int>("Add", _a, _b);

    /// <summary>新建对象后的首次调用：对象级缓存为空，直接命中类型级缓存。</summary>
    [Benchmark]
    public int FirstCall_NewObject() => _script.CreateObject("Counter").InvokeFunc<int, int, int>("Add", _a, _b);

    /// <summary>只创建对象不调用：用作 FirstCall_NewObject 的差值基线，隔离对象创建本身的成本。</summary>
    [Benchmark]
    public object CreateObject_Only() => _script.CreateObject("Counter");

    private sealed class NativeCounter
    {
        private int _value = 0;

        public int Add(int a, int b) => _value + a + b;
    }
}
