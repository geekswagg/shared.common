---
description: Run every quality gate (Google C# style, unit tests, architecture rules and contract, pack, Semgrep, NuGet audit) and report pass or fail
allowed-tools: Bash
---

Run these in order from the repository root. Run them all even if one fails, then summarise.

1. `dotnet format whitespace Shared.Common.sln --verify-no-changes` and `dotnet build tools/Common.StyleCheck -c Release` (Google C# style)
2. `dotnet test tests/Common.UnitTests.csproj -c Release`
3. `dotnet test tests/Common.ArchitectureTests/Common.ArchitectureTests.csproj -c Release` then show `artifacts/architecture/architecture-report.md`
4. `dotnet pack src/Common.csproj -c Release -o /tmp/pack` (package validation catches API breaks)
5. `semgrep scan --config .semgrep/dotnet.yml --metrics off --severity ERROR --error src/` (skip and say so if semgrep is not installed)
6. `dotnet list Shared.Common.sln package --vulnerable --include-transitive`

Report a table: gate, result, and for failures the first useful lines of output. Do not fix anything unless I ask. $ARGUMENTS
