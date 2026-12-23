# Architecture rules and how their outcome is published

The architecture of `Common.dll` is enforced by tests in `tests/Common.ArchitectureTests`, built on
[ArchUnitNET](https://github.com/TNG/ArchUnitNET). The public contract is reverse-engineered by `tools/Common.Contract`.
Both run on every GitHub Actions and AppVeyor build.

## Rules

| Id | Rule | Why |
| --- | --- | --- |
| ARCH-001 | `Common.Models` and `Common.Enums` do not depend on the behaviour modules (extensions, formatting, IO, reflection, JSON) | Data contracts stay stable underneath the modules that change |
| ARCH-002 | Nothing depends on `HttpHandler` | Networking stays a leaf, pure helpers stay pure |
| ARCH-003 | Only `System*`, `Microsoft*`, `netstandard` and `Newtonsoft.Json` are referenced | The library stays dependency-light |
| ARCH-004 | Classes named `*Exts` or `*Utils` are static | Extension holders have no state |
| ARCH-005 | Types named `I<Name>` are interfaces | Naming does not lie. Known debt: `Common.IBaseInterface` is an abstract class |
| ARCH-006 | Attributes end with `Attribute`, delegates with `EventHandler` | Framework naming |
| ARCH-007 | No mutable public static fields | Thread safety. Known debt: 10 fields (see the report) |
| ARCH-008 | The namespace dependency graph is acyclic | Modules can be split and tested alone. Known debt: 2 cycles |
| ARCH-009 | The set of public namespaces is pinned | Moving a public type breaks consumers |
| STYLE-001 | Source lines are at most 100 columns | Google C# style. A per-file ratchet, see [STYLE.md](../STYLE.md) |
| CONTRACT | `contracts/` and `Docs/architecture/FEATURES.md` match the compiled API | Every API change is deliberate and reviewed |

Known debt is accepted and visible, never hidden: new violations fail the build, and fixing debt requires deleting its exception
(a stale exception also fails). `RuleEngineTests` proves the dependency checks see real dependencies, so a rule cannot pass by matching nothing.

## What is published

| Output | Where |
| --- | --- |
| `contracts/public-api.txt` | Every public type and member, sorted. The diff is the API review. Committed. |
| `contracts/features.json` | Machine-readable modules, types, contracts and extension targets, with the API SHA-256. Committed. |
| `Docs/architecture/FEATURES.md` | Human-readable features and architecture overview. Committed. |
| `artifacts/architecture/architecture-report.md` and `.json` | Result of every rule. GitHub Actions job summary and `architecture-report` artifact; AppVeyor `ArchitectureReport` artifact. |

All generated files are deterministic: no timestamps, ordinal sorting, LF line endings.

## Commands

```bash
dotnet run --project tools/Common.Contract -- generate    # after an intended API change
dotnet run --project tools/Common.Contract -- check
dotnet test tests/Common.ArchitectureTests/Common.ArchitectureTests.csproj -c Release
```
