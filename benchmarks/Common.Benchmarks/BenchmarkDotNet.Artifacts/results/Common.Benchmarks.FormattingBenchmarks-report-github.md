```

BenchmarkDotNet v0.15.8, Linux Ubuntu 24.04.5 LTS (Noble Numbat)
Intel Xeon Processor 2.30GHz, 1 CPU, 4 logical and 4 physical cores
.NET SDK 10.0.116
  [Host] : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  Dry    : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

Job=Dry  IterationCount=1  LaunchCount=1  
RunStrategy=ColdStart  UnrollFactor=1  WarmupCount=1  

```
| Method           | Mean     | Error | Allocated |
|----------------- |---------:|------:|----------:|
| HumanizeData     | 4.707 ms |    NA |     800 B |
| FormatBytes      | 3.007 ms |    NA |     800 B |
| DecimalToMoney   | 1.832 ms |    NA |     408 B |
| ToMoment         | 3.634 ms |    NA |      64 B |
| TimeSpanToMoment | 1.928 ms |    NA |         - |
