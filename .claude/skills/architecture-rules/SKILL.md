---
name: architecture-rules
description: Add, change or debug the ArchUnitNET architecture rules in tests/Common.ArchitectureTests, interpret the architecture report, or pay down known architecture debt. Use when an architecture test fails, when asked to enforce a design rule, or when a refactor moves types between namespaces.
---

# Architecture rules

Rules live in `tests/Common.ArchitectureTests/ArchitectureRules.cs`, each with a stable id (`ARCH-001`...), a title, a rationale and an evaluator
returning one string per violation. The model comes from ArchUnitNET (`Architecture`, `IType.Dependencies`).

## Run

```bash
dotnet test tests/Common.ArchitectureTests/Common.ArchitectureTests.csproj -c Release
cat artifacts/architecture/architecture-report.md      # the published outcome (also .json)
```

CI uploads the report as the `architecture-report` artifact, adds it to the job summary, and AppVeyor keeps it as `ArchitectureReport`.

## Adding a rule

1. Append a new `ArchitectureRule` with the next free id. Never renumber or reuse ids.
2. Write the evaluator. For dependency rules use `DependenciesBetween(from, to)` with `InNamespaces(...)` (exact, library-only matching).
3. **Beware `ResideInNamespace` in the ArchUnitNET fluent API**: it is an unanchored regex, anchored patterns like `^X$` silently match nothing,
   and it also matches framework namespaces such as `System.Linq`. A rule built on it can pass without checking anything.
4. Prove it is not vacuous: add a case to `RuleEngineTests.cs` that shows the evaluator finds a known real dependency or violation.
5. Run it. If it reports existing violations, either fix them or list them as known debt (below) and tell the user.

## Known debt (the ratchet)

The trailing `params string[] knownViolations` of a rule are accepted violations. They show as `PASS (known debt)`.

- A violation **not** listed fails the build.
- A listed violation that **no longer occurs** also fails the build ("stale exception"). Delete the entry in the same change that fixes it.

Never add a known violation just to turn a build green without telling the user. Fixing debt that touches the public API (for example making public
static fields `const`) is a breaking change: see the `contract-sync` skill, and defer to a major version.

## Reading the report

`FAIL` rows list each violation. `CONTRACT` fails when `contracts/` no longer matches the compiled API: run `contract-sync`.
