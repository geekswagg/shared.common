using System;
using System.Formatting;
using BenchmarkDotNet.Attributes;

namespace Common.Benchmarks
{
    [MemoryDiagnoser]
    public class FormattingBenchmarks
    {
        private readonly DateTime _past = DateTime.UtcNow.AddHours(-5);

        [Benchmark] public string HumanizeData() => 5_400_000L.HumanizeData(2);
        [Benchmark] public string FormatBytes() => 1_234_567_890L.FormatBytes(2);
        [Benchmark] public string DecimalToMoney() => 12345.678m.ToMoney(Country.US);
        [Benchmark] public string ToMoment() => _past.ToMoment();
        [Benchmark] public string TimeSpanToMoment() => TimeSpan.FromMinutes(95).ToMoment();
    }
}
