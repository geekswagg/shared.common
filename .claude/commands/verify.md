---
description: Run every quality gate (unit tests, architecture rules and contract, pack, Semgrep, NuGet audit) and report pass or fail
allowed-tools: Bash
---

Run these in order from the repository root. Run them all even if one fails, then summarise.

1. `dotnet test tests/Common.UnitTests.csproj -c Release`
2. `dotnet test tests/Common.ArchitectureTests/Common.ArchitectureTests.csproj -c Release` then show `artifacts/architecture/architecture-report.md`
3. `dotnet pack src/Common.csproj -c Release -o /tmp/pack` (package validation catches API breaks)
4. `semgrep scan --config .semgrep/dotnet.yml --metrics off --severity ERROR --error src/` (skip and say so if semgrep is not installed)
5. `dotnet list Shared.Common.sln package --vulnerable --include-transitive`

Report a table: gate, result, and for failures the first useful lines of output. Do not fix anything unless I ask. $ARGUMENTS
