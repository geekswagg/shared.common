using BenchmarkDotNet.Running;

namespace Common.Benchmarks
{
    public static class Program
    {
        // dotnet run -c Release --project benchmarks/Common.Benchmarks -- --filter "*String*"
        // dotnet run -c Release --project benchmarks/Common.Benchmarks -- --filter "*" --job short   (quick CI run)
        public static void Main(string[] args) => BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(args);
    }
}
