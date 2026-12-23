---
title: Roadmap
nav_order: 5
---

# Improvement roadmap

This is a plan, not a promise. Items are ordered by value and risk. Anything that changes the public API follows semantic versioning:
additions are a minor version, and a break needs a major version and an entry in the [migration guide]({% link migration.md %}).
Performance changes ship only with before and after BenchmarkDotNet numbers.

## Now: 2.0.x and 2.1

| Item | Why | Version |
|---|---|---|
| Add `net8.0` and `net10.0` targets next to `netstandard2.0` | Newer runtimes get newer APIs and a newer C# version, with no change for .NET Framework users. Keeping `netstandard2.0` avoids a breaking change | 2.1 |
| System.Text.Json overloads for the JSON helpers, on the `net8.0` and `net10.0` targets only, under new names. The Newtonsoft overloads are marked `[Obsolete]` with a pointer to the replacement | Part of moving off Newtonsoft (see below). Additive, so nothing existing changes | 2.1 |
| Run the benchmark workflow and publish the results on this site | The suites exist, but only smoke runs have been done, so there are no numbers to show yet | 2.0.x (tooling) |
| Confirm the GitHub Actions workflows (Build, Security, Benchmarks) on their first runs | They have never run. Trivy has not run at all | 2.0.x (tooling) |
| Thread-safe random numbers | `Constants.random` is one shared `Random`, which is not thread safe. Use a per-thread source internally | 2.1 |
| Regex safety | Several `Regex` calls have no timeout, and `StringExts.Matches` builds a pattern from caller input. Add timeouts and an overload that escapes | 2.1 |
| Fill in XML documentation | Many `<summary>` blocks are empty. IntelliSense is the first documentation users see | 2.1 |

## Next: allocation and speed

Each item needs a benchmark first. If the numbers do not show a gain, the change does not ship.

- `Span<T>` based paths for the string helpers (`Truncate`, `Shorten`, `RemoveAccents`, slug generation) on the new targets.
- Cached or compiled regexes with `RegexOptions.Compiled` where the benchmark says it pays.
- Reflection helpers using compiled delegates, and the property-descriptor cache.
- JSON benchmarks (`ToJson`, `DeserializeTo`, `IsValidJson`) before any JSON change, comparing Newtonsoft and System.Text.Json.
- `HumanizeData` and `ToMoney` formatting without intermediate strings.
- A trimming and AOT check (`IsTrimmable`, `IsAotCompatible`) on the `net8.0` and `net10.0` targets.

## Later: 3.0 (breaking changes, batched)

These are known debts, recorded as exceptions in the architecture rules. They cannot be fixed without a major version.

| Debt | Fix |
|---|---|
| 10 mutable public static fields (`DataSizeExts.OneKb`, `DateTimeExts.DateFormat`, ...) | Make them `const` or `static readonly` |
| `Constants.random` is lowercase | Rename to PascalCase |
| `Common.IBaseInterface` is an abstract class named like an interface | Rename or turn it into a real interface |
| Namespace cycles: `Common` and `Common.Models`; `System.Formatting` and `System.Globalization` | Break the cycles |
| `HumanizeData()`, `FormatBytes()` and siblings are ambiguous without arguments | Remove the duplicate overloads |
| Namespaces deeper than two levels, and namespaces inside `System` | Move to `Common.*` namespaces, with type forwarding for a transition |
| `Backpack` (obsolete) | Remove |
| Newtonsoft.Json is the only dependency, and its types are in the public API (`JsonSerializerSettings`, `Formatting`, `JsonConverter`, `IContractResolver`, `ReferenceLoopHandling`) | Remove the Newtonsoft overloads and the dependency, see the plan below |

## Moving off Newtonsoft.Json

The goal is a library with no package dependencies. It is staged, because Newtonsoft types appear in the public API, so removing them is a breaking change.
System.Text.Json is only part of the framework on .NET 6 and later. On `netstandard2.0` it is a NuGet package with its own dependencies,
so swapping it in everywhere would make .NET Framework users worse off.

| Stage | Version | What happens | Who is affected |
|---|---|---|---|
| 1. Measure | 2.0.x | Benchmark `ToJson`, `DeserializeTo` and `IsValidJson` with both libraries. Record where the output differs | Nobody |
| 2. Add | 2.1 | System.Text.Json based overloads on the `net8.0` and `net10.0` targets, under new names so existing calls do not change. Mark the Newtonsoft overloads `[Obsolete]` with a message that names the replacement | Nobody breaks. New warnings appear for callers of the obsolete overloads |
| 3. Keep | 2.x | Newtonsoft keeps working on `netstandard2.0`, so .NET Framework users are not affected | Nobody |
| 4. Remove | 3.0 | Remove the Newtonsoft overloads and the dependency. The [migration guide]({% link migration.md %}) lists the output differences | Callers of the obsolete overloads |

Alternative to stage 4: move the Newtonsoft helpers into a separate package (for example `ForgeFusion.Shared.Common.Json.Newtonsoft`).
Users who still need Newtonsoft opt in, and the core package has no dependencies. It is a larger restructure and also breaks callers of those methods,
so it would still be a 3.0 change.

Output differences to document before stage 2:

- `ToJson()` writes indented JSON with the property names as declared. System.Text.Json writes compact JSON by default.
- Case sensitivity, enum handling, number handling and reference loops are different.
- `IsValidJson` must give the same answer for the same input, and tests must pin that.

## Quality and tooling

- Lower the 265 lines over 100 columns toward zero (`STYLE-001` ratchets this down).
- Pay down the Semgrep warnings (shared `Random`, `Regex` without timeouts).
- Generate more of the documentation from the contract, so it cannot drift. The [API reference]({% link reference/api.md %}) and [Features]({% link reference/features.md %}) already are.
- Enable private vulnerability reporting, so the link in `SECURITY.md` works.

## How to influence it

Open an [issue](https://github.com/geekswagg/shared.common/issues) with the method, the use case and, for performance, a benchmark.
