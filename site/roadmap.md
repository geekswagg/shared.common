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

## Quality and tooling

- Lower the 265 lines over 100 columns toward zero (`STYLE-001` ratchets this down).
- Pay down the Semgrep warnings (shared `Random`, `Regex` without timeouts).
- Generate more of the documentation from the contract, so it cannot drift. The [API reference]({% link reference/api.md %}) and [Features]({% link reference/features.md %}) already are.
- Enable private vulnerability reporting, so the link in `SECURITY.md` works.

## How to influence it

Open an [issue](https://github.com/geekswagg/shared.common/issues) with the method, the use case and, for performance, a benchmark.
