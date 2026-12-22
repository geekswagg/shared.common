using System.Collections.Generic;
using System.Linq;
using BenchmarkDotNet.Attributes;

namespace Common.Benchmarks
{
    [MemoryDiagnoser]
    public class CollectionBenchmarks
    {
        private List<int> _items;

        [Params(100, 10_000)]
        public int Size { get; set; }

        [GlobalSetup]
        public void Setup() => _items = Enumerable.Range(0, Size).ToList();

        [Benchmark(Baseline = true)]
        public int PlainForEach()
        {
            var sum = 0;
            foreach (var i in _items) sum += i;
            return sum;
        }

        [Benchmark]
        public int ForEachExtension()
        {
            var sum = 0;
            _items.ForEach(i => sum += i);
            return sum;
        }

        [Benchmark]
        public int RemoveWhere() => _items.RemoveWhere(i => i % 2 == 0).Count();
    }
}
