using System.Extensions;
using Newtonsoft.Json;
using BenchmarkDotNet.Attributes;

namespace Common.Benchmarks
{
    [MemoryDiagnoser]
    public class StringBenchmarks
    {
        private const string Sentence = "The quick brown fox jumps over the lazy dog, then reads a long article about performance.";
        private const string Email = "first.last+tag@example-domain.co.ke";
        private const string Json = "{\"id\":1,\"name\":\"Common\",\"tags\":[\"a\",\"b\",\"c\"],\"nested\":{\"ok\":true}}";

        [Benchmark] public string Truncate() => Sentence.Truncate(30);
        [Benchmark] public string Shorten() => Sentence.Shorten(30);
        [Benchmark] public int WordCount() => Sentence.WordCount();
        [Benchmark] public string GenerateUrlSlug() => Sentence.GenerateUrlSlug();
        [Benchmark] public bool IsEmailValid() => Email.IsEmailValid();
        [Benchmark] public bool IsValidJson() => Json.IsValidJson();
        [Benchmark] public bool ContainsAnyOf() => Sentence.ContainsAnyOf("cat", "bird", "dog");
        [Benchmark] public string ToBase64String() => Sentence.ToBase64String();
    }
}
