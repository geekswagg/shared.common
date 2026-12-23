using System.Extensions;
using BenchmarkDotNet.Attributes;
using Newtonsoft.Json;

namespace Common.Benchmarks {
  [MemoryDiagnoser]
  public class StringBenchmarks {
    private const string _sentence = "The quick brown fox jumps over the lazy dog, then reads a long article about performance.";
    private const string _email = "first.last+tag@example-domain.co.ke";
    private const string _json = "{\"id\":1,\"name\":\"Common\",\"tags\":[\"a\",\"b\",\"c\"],\"nested\":{\"ok\":true}}";

    [Benchmark] public string Truncate() => _sentence.Truncate(30);
    [Benchmark] public string Shorten() => _sentence.Shorten(30);
    [Benchmark] public int WordCount() => _sentence.WordCount();
    [Benchmark] public string GenerateUrlSlug() => _sentence.GenerateUrlSlug();
    [Benchmark] public bool IsEmailValid() => _email.IsEmailValid();
    [Benchmark] public bool IsValidJson() => _json.IsValidJson();
    [Benchmark] public bool ContainsAnyOf() => _sentence.ContainsAnyOf("cat", "bird", "dog");
    [Benchmark] public string ToBase64String() => _sentence.ToBase64String();
  }
}
