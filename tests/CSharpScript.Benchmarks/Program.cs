using BenchmarkDotNet.Running;
using CSharpScript.Benchmarks;

BenchmarkRunner.Run([typeof(StaticMethodBenchmarks), typeof(InstanceMethodBenchmarks)], args: args);
