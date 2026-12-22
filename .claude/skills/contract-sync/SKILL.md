---
name: contract-sync
description: Regenerate, check or review the deterministic public-API contract (contracts/public-api.txt, contracts/features.json, Docs/architecture/FEATURES.md). Use when the public API of src/ changed, when the contract drift test fails, or when asked what features, modules or interfaces the library has.
---

# Contract sync

`tools/Common.Contract` reflects over the compiled `Common.dll` and writes a sorted, timestamp-free description of every
public type and member. The committed copy is the contract; `tests/Common.ArchitectureTests` fails if they differ.

## Commands

```bash
dotnet run --project tools/Common.Contract -c Release -- check      # exits 1 and shows the first differing line when stale
dotnet run --project tools/Common.Contract -c Release -- generate   # rewrite contracts/ and Docs/architecture/FEATURES.md
git diff contracts/public-api.txt                                   # the review artifact
```

## Workflow

1. Run `check`. If it passes, stop.
2. Run `generate`, then read `git diff contracts/public-api.txt` line by line.
3. Classify every changed line:
   - **added** member or type: minor version, fine.
   - **removed**, renamed, changed return type, parameter type, parameter order, or `static`/`virtual`/`abstract` modifier: **breaking**. Stop and tell the user. `dotnet pack` also fails via package validation against `Shared.Common` 2.0.0-beta.
   - **new optional parameter** on an existing method: source-compatible but binary-breaking. Treat as breaking, add an overload instead.
   - **overload added next to an all-optional-parameter overload** can create call-site ambiguity (this already happens with `HumanizeData`/`FormatBytes`). Check a call with no arguments still compiles.
4. Commit the regenerated files together with the code change, and note the API change in `CHANGELOG.md`.

## Answering "what does the library offer?"

Read `Docs/architecture/FEATURES.md` (modules by namespace, extension methods by extended type, contracts) and
`contracts/features.json` (machine readable). Do not re-derive it from source by hand.

The output is deterministic. If `generate` produces a diff with no code change, that is a bug in the tool: investigate sorting or culture use in `tools/Common.Contract/ApiSurface.cs`.
