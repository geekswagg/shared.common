# Code style: Google C# Style Guide

This repository follows the [Google C# Style Guide](https://google.github.io/styleguide/csharpguide.html).
The mechanical parts are in [`.editorconfig`](../.editorconfig) and enforced by the build. The rest is checked in review.

## What is enforced, and where

| Guide rule | How | Fails the build |
| --- | --- |---|
| 2-space indent, no tabs, K&R braces, no break before `else`/`catch`, spacing | `dotnet format whitespace Shared.Common.sln --verify-no-changes` | yes (CI, AppVeyor, `/verify`) |
| Braces always used (IDE0011), modifier order (IDE0036), accessibility modifiers (IDE0040), `using` outside the namespace (IDE0065) | build with `EnforceCodeStyleInBuild`. `Directory.Build.props` for net10.0 projects, `tools/Common.StyleCheck` for `src/` | yes |
| Naming: PascalCase types, methods and public members; camelCase locals and parameters; `_camelCase` private, protected and internal fields and properties; `I` prefix for interfaces (IDE1006) | same | yes |
| 100 column limit | `STYLE-001` in the architecture tests, a per-file ratchet in `tests/Common.ArchitectureTests/line-length-baseline.txt` | yes, for any file that gets worse |
| Comments, `var` usage, containers (`IReadOnlyList` vs `List`), LINQ chains, lambdas vs named methods, `out` placement, `ref` use, tuples | review, see `.claude/skills/google-csharp-style` | no |

`src/` targets `netstandard2.0` with C# 7.3, where the build does not run the code-style analyzers, so `tools/Common.StyleCheck`
compiles the same sources as net10.0 with the analyzers on. Run `dotnet build tools/Common.StyleCheck -c Release`.

## Fixing violations

```bash
dotnet format whitespace Shared.Common.sln          # indentation, braces layout, spacing
dotnet build tools/Common.StyleCheck -c Release     # shows the remaining style errors in src/
```

Commit formatting-only changes on their own so they can be listed in `.git-blame-ignore-revs`.

## Deliberate exceptions

The guide is written for application code. This library is a public API, so some rules give way to compatibility:

| Guide says | Here | Why |
| --- | --- | --- |
| Be sparing with extension methods | The library is extension methods | It is the library's purpose and public API |
| Namespaces at most 2 levels deep | `System.Reflection.Extensions`, `System.Linq.Expressions` | Public namespaces, pinned by `ARCH-009`. Moving them is a breaking change |
| Public fields are PascalCase | `Common.Constants.random` | Public API. Renaming breaks consumers. Suppressed in place with a comment. Candidate for the next major version |
| Prefer `const`/`readonly` | 10 mutable public static fields | Public API, recorded as known debt in `ARCH-007` |
| Use `out` for additional returns; avoid tuples | Existing members unchanged | Changing a signature is a breaking change |
| 100 columns | 265 existing long lines | Baseline in `line-length-baseline.txt`, reduce over time |

Never change a public name, signature or namespace to satisfy style. If a style rule conflicts with the public API, the API wins:
add the exception here and suppress that one diagnostic in place with a reason.
