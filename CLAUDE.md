# ForgeFusion.Shared.Common

A dependency-light .NET library of extension methods and helpers (strings, formatting, reflection, collections, IO, JSON).
Published to NuGet as `ForgeFusion.Shared.Common`. Fork of Shared.Common 2.0.0-beta by Timothy Macharia (MIT).
Assembly name `Common`, public API unchanged from upstream beta. See `CHANGELOG.md`, `OWNERS.md`.

## Layout

| Path | What |
| --- | --- |
| `src/` | The library. Targets `netstandard2.0`, `LangVersion 7.3`. |
| `tests/Common.UnitTests.csproj` | NUnit unit tests (net10.0). |
| `tests/Common.ArchitectureTests/` | ArchUnitNET rules plus the public-contract drift test. Writes `artifacts/architecture/architecture-report.{md,json}`. |
| `tools/Common.StyleCheck/` | Compiles `src/` as net10.0 with the style analyzers on. Enforces `.editorconfig` on the shipped library. |
| `tools/Common.Contract/` | Deterministic reverse-engineering of the public API into `contracts/` and `Docs/architecture/FEATURES.md`. |
| `benchmarks/Common.Benchmarks/` | BenchmarkDotNet suites. |
| `.semgrep/` | Semgrep rules. Trivy and Semgrep run in `.github/workflows/security.yml`. |
| `site/` | GitHub Pages docs (Jekyll, just-the-docs). `python3 site/prepare.py` generates `site/reference/` from `contracts/`, `Docs/`, `CHANGELOG.md`. Samples in the guides must compile: re-check them when the API changes. |
| `appveyor.yml` | Build, test and NuGet publish (tag builds only). |

## The gates (run all before you say a change is done)

```bash
dotnet format whitespace Shared.Common.sln --verify-no-changes   # Google C# style, see Docs/STYLE.md
dotnet build tools/Common.StyleCheck -c Release                   # style analyzers on src/
dotnet test tests/Common.UnitTests.csproj -c Release
dotnet test tests/Common.ArchitectureTests/Common.ArchitectureTests.csproj -c Release
dotnet pack src/Common.csproj -c Release -o /tmp/pack          # package validation fails on API breaks vs 2.0.0-beta
semgrep scan --config .semgrep/dotnet.yml --metrics off --severity ERROR --error src/
dotnet list Shared.Common.sln package --vulnerable --include-transitive
```

Or run `/verify`.

## Rules

- **The public API is a contract.** Never remove or change a public member. Additions are a minor version, breaks need a major.
  When the API changes on purpose, run `dotnet run --project tools/Common.Contract -- generate` and commit `contracts/` and `Docs/architecture/`.
  Never hand-edit the generated files.
- **Architecture rules ratchet.** A rule in `tests/Common.ArchitectureTests/ArchitectureRules.cs` may list known violations (debt).
  New violations fail the build. When debt is fixed the stale exception must be deleted, or the build fails.
  Do not add a known violation to make a build pass without saying so to the user.
- **Code style is the Google C# Style Guide** (`.editorconfig`, `Docs/STYLE.md`): 2-space indent, K&R braces, `_camelCase` private fields,
  100 columns. Run `dotnet format whitespace Shared.Common.sln` before committing. Never rename or reshape a public member for style:
  the public API wins, and the exception goes in `Docs/STYLE.md`. Do not raise a file's long-line baseline (STYLE-001).
- **Performance claims need numbers.** Change a hot path only with a BenchmarkDotNet before/after (see the `perf-benchmark` skill).
  Do not quote `--job dry` results; they are cold-start smoke tests.
- **No new package dependencies** without asking. ARCH-003 limits references to System, Microsoft and Newtonsoft.Json.
- **Security findings.** ERROR-severity Semgrep findings and HIGH/CRITICAL fixable Trivy findings fail CI. Warnings are reported debt.
- Language level is C# 7.3 in `src/`. No `Span<T>` or `is not` in the library unless the target frameworks are extended.
- Publishing is a tag (`v*`) on `master`. Never push a tag without the user saying so: NuGet versions cannot be replaced.

## Environment notes

- The .NET 10 SDK is installed from the Ubuntu archive (`apt-get install dotnet-sdk-10.0`) in cloud sessions.
- `semgrep.dev` is not reachable from cloud sessions, so `p/csharp` cannot be fetched there; local rules in `.semgrep/` work offline.
