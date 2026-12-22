```

BenchmarkDotNet v0.15.8, Linux Ubuntu 24.04.5 LTS (Noble Numbat)
Intel Xeon Processor 2.30GHz, 1 CPU, 4 logical and 4 physical cores
.NET SDK 10.0.116
  [Host] : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  Dry    : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

Job=Dry  IterationCount=1  LaunchCount=1  
RunStrategy=ColdStart  UnrollFactor=1  WarmupCount=1  

```
| Method          | Mean        | Error | Allocated |
|---------------- |------------:|------:|----------:|
| Truncate        |    522.2 μs |    NA |     176 B |
| Shorten         |    795.3 μs |    NA |     176 B |
| WordCount       |    742.8 μs |    NA |     712 B |
| GenerateUrlSlug | 29,425.4 μs |    NA |    1760 B |
| IsEmailValid    | 18,541.4 μs |    NA |     928 B |
| IsValidJson     | 23,940.1 μs |    NA |    5424 B |
| ContainsAnyOf   |    542.4 μs |    NA |     136 B |
| ToBase64String  |  2,061.8 μs |    NA |     384 B |
