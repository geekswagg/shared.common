---
description: Run BenchmarkDotNet suites (usage: /bench <filter> [quick])
argument-hint: <filter> [quick]
allowed-tools: Bash, Read
---

Use the `perf-benchmark` skill. Arguments: `$ARGUMENTS` (first word is the BenchmarkDotNet `--filter` glob such as `*String*`; default `*`).

If the second word is `quick`, add `--job short`. Otherwise run the default job. Never use `--job dry` for numbers.
Run from `benchmarks/Common.Benchmarks` with `dotnet run -c Release -- --filter "<filter>"`, then summarise the result tables (mean, ratio, allocated). Say which numbers come from a noisy short job.
