using System.Reflection.Extensions;
using BenchmarkDotNet.Attributes;

namespace Common.Benchmarks
{
    /// <summary>The reflection helpers claim to beat plain reflection. This is where that claim is measured.</summary>
    [MemoryDiagnoser]
    public class ReflectionBenchmarks
    {
        public sealed class Sample
        {
            public string Name { get; set; } = "Common";
            public int Count { get; set; } = 7;
        }

        private readonly Sample _sample = new Sample();

        [Benchmark(Baseline = true)]
        public object PlainReflectionGet() => typeof(Sample).GetProperty(nameof(Sample.Name)).GetValue(_sample);

        [Benchmark] public object GetPropertyValue() => _sample.GetPropertyValue(nameof(Sample.Name));
        [Benchmark] public string GetPropertyValueTyped() => _sample.GetPropertyValue<Sample, string>(nameof(Sample.Name));
        [Benchmark] public void SetPropertyValue() => _sample.SetPropertyValue(nameof(Sample.Count), 8);
    }
}
