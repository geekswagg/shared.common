---
description: Run the architecture rules and show the published report
allowed-tools: Bash, Read
---

Run `dotnet test tests/Common.ArchitectureTests/Common.ArchitectureTests.csproj -c Release`, then print `artifacts/architecture/architecture-report.md`.
For any FAIL row, name the rule id, the violating types, and whether fixing it would change the public API. Use the `architecture-rules` skill for changes. $ARGUMENTS
