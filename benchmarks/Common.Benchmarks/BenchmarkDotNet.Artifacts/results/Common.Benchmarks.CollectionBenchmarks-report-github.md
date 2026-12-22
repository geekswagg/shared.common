```

BenchmarkDotNet v0.15.8, Linux Ubuntu 24.04.5 LTS (Noble Numbat)
Intel Xeon Processor 2.30GHz, 1 CPU, 4 logical and 4 physical cores
.NET SDK 10.0.116
  [Host] : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  Dry    : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

Job=Dry  IterationCount=1  LaunchCount=1  
RunStrategy=ColdStart  UnrollFactor=1  WarmupCount=1  

```
| Method           | Size  | Mean       | Error | Ratio | Allocated | Alloc Ratio |
|----------------- |------ |-----------:|------:|------:|----------:|------------:|
| **PlainForEach**     | **100**   |   **383.9 μs** |    **NA** |  **1.00** |         **-** |          **NA** |
| ForEachExtension | 100   |   539.7 μs |    NA |  1.41 |      88 B |          NA |
| RemoveWhere      | 100   | 3,299.5 μs |    NA |  8.59 |     112 B |          NA |
|                  |       |            |       |       |           |             |
| **PlainForEach**     | **10000** | **1,548.5 μs** |    **NA** |  **1.00** |         **-** |          **NA** |
| ForEachExtension | 10000 |   642.1 μs |    NA |  0.41 |      88 B |          NA |
| RemoveWhere      | 10000 | 5,078.3 μs |    NA |  3.28 |     112 B |          NA |
