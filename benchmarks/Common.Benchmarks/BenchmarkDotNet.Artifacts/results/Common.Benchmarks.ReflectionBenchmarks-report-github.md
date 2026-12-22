```

BenchmarkDotNet v0.15.8, Linux Ubuntu 24.04.5 LTS (Noble Numbat)
Intel Xeon Processor 2.30GHz, 1 CPU, 4 logical and 4 physical cores
.NET SDK 10.0.116
  [Host] : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  Dry    : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

Job=Dry  IterationCount=1  LaunchCount=1  
RunStrategy=ColdStart  UnrollFactor=1  WarmupCount=1  

```
| Method                | Mean       | Error | Ratio | Allocated | Alloc Ratio |
|---------------------- |-----------:|------:|------:|----------:|------------:|
| PlainReflectionGet    |   619.0 μs |    NA |  1.00 |   1.19 KB |        1.00 |
| GetPropertyValue      | 4,607.1 μs |    NA |  7.44 |   1.51 KB |        1.27 |
| GetPropertyValueTyped | 4,813.5 μs |    NA |  7.78 |   1.51 KB |        1.27 |
| SetPropertyValue      | 7,350.4 μs |    NA | 11.87 |   2.67 KB |        2.25 |
