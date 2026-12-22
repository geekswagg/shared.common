---
description: Run the security scans available here (Semgrep rules, NuGet audit, Trivy if Docker exists) and triage findings
allowed-tools: Bash, Read
---

Use the `security-scan` skill. Run the local Semgrep scan on `src/` (all severities), `dotnet list Shared.Common.sln package --vulnerable --include-transitive`, and Trivy if Docker is available.
Report ERROR findings (CI-failing) separately from WARNING debt, say which scanners could not run and why, and propose fixes. Do not suppress anything without asking. $ARGUMENTS
