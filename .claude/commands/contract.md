---
description: Check or regenerate the public API contract and review what changed (usage: /contract [check|generate])
argument-hint: [check|generate]
allowed-tools: Bash, Read
---

Use the `contract-sync` skill. Mode: `$ARGUMENTS` (default `check`).

- `check`: run `dotnet run --project tools/Common.Contract -c Release -- check` and report.
- `generate`: run it with `generate`, then show `git diff --stat contracts Docs/architecture`, classify every changed line of `contracts/public-api.txt` as added or breaking, and state the version bump required. Do not commit.
