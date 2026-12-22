---
name: perf-benchmark
description: Measure and improve the performance of the library with BenchmarkDotNet. Use when asked to speed something up, reduce allocations, add or run benchmarks, or review a change that touches a hot path in src/ (string, formatting, reflection, collection helpers).
---

# Performance work

Never optimise from intuition. Every performance change needs a measured before and after.

## Run

```bash
cd benchmarks/Common.Benchmarks
dotnet run -c Release -- --filter "*StringBenchmarks*"                 # full, trustworthy run
dotnet run -c Release -- --filter "*" --job short --exporters json github   # quick run, used by the weekly workflow
dotnet run -c Release -- --filter "*" --job dry                        # smoke test only: proves they execute. Do NOT quote these numbers.
```

Results land in `BenchmarkDotNet.Artifacts/results/`. Run on a quiet machine, release build, no debugger.

## Workflow

1. **Baseline first.** Run the relevant benchmark on the unchanged code and keep the table.
2. If no benchmark exists for the member, add one in `benchmarks/Common.Benchmarks/` (one class per area, `[MemoryDiagnoser]`).
   Use realistic inputs. Return the result (or a cheap scalar of it) so the JIT cannot remove the work.
   BenchmarkDotNet rejects benchmarks that return a deferred `IEnumerable`: materialise to a count.
3. Change the code. Keep behaviour identical: run `dotnet test tests/Common.UnitTests.csproj -c Release`.
4. Re-run the same benchmark. Report mean, ratio to baseline and allocated bytes, before and after.
5. The public API must not change: run `dotnet run --project tools/Common.Contract -c Release -- check`.

## What to look for in this codebase

- `Regex` built per call, or without a timeout: use a cached `static readonly Regex` (with a timeout) or manual parsing.
- LINQ and closures in tight string helpers: allocation per call.
- Reflection: compare the helpers with plain reflection (`ReflectionBenchmarks`). Cache delegates or `PropertyDescriptor`s per type.
- Repeated `string +` and `Substring` in loops: `StringBuilder` or `string.Create`.
- Shared `Random` in `Common.Constants` is not thread-safe: correctness before speed.

## Constraints

`src/` is `netstandard2.0` with C# 7.3, so no `Span<T>`-based APIs without extending `TargetFrameworks` (see the `modernizer` agent).
Do not claim an improvement unless the ratio is clearly outside the reported error and the benchmark is stable across two runs.
