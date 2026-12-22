---
name: security-scan
description: Run and triage the repository's security scanning (Semgrep rules, Trivy, NuGet vulnerability audit) and fix or suppress findings correctly. Use when asked about security, vulnerabilities, CVEs, a failing Security workflow, or before a release.
---

# Security scan

| Tool | Local command | CI |
| --- | --- | --- |
| Semgrep | `semgrep scan --config .semgrep/dotnet.yml --metrics off --error --severity ERROR src/` | `security.yml` (also `p/csharp`) |
| NuGet audit | `dotnet list Shared.Common.sln package --vulnerable --include-transitive` | `security.yml`, and restore fails on vulnerable packages in `src/` |
| Trivy | `docker run --rm -v "$PWD:/work" -w /work ghcr.io/aquasecurity/trivy:0.77.0 fs --scanners vuln,secret,misconfig --severity HIGH,CRITICAL --ignore-unfixed .` | `security.yml` |

Semgrep installs with `pipx install semgrep==1.190.0` (or `pip install`). In cloud sessions `semgrep.dev` is blocked, so only the local rules run.

## Triage

1. ERROR (Semgrep) and fixable HIGH/CRITICAL (Trivy) fail CI. Fix these first.
2. WARNING findings are known debt, listed in the SARIF artifact. Current ones: `Regex` without a timeout (ReDoS), shared `Random`.
   `StringExts.Matches` builds a regex from its argument: never pass untrusted patterns.
3. For a vulnerable package: bump it (Dependabot PRs arrive weekly), re-run the audit. Do not add a suppression without a written reason.
4. A false positive: suppress at the line with `// nosemgrep: <rule-id> reason`, or for Trivy add the id and a reason and expiry date to `.trivyignore`.
   Say what you suppressed and why in the final answer.

## Adding a Semgrep rule

Add it to `.semgrep/dotnet.yml`, scan `src/`, check it finds the intended case and not noise, and validate the file loads. Prefer ERROR only for patterns that are
always wrong; use WARNING for debt that exists today so CI stays actionable.

Never commit a secret. Report vulnerabilities in this project per `SECURITY.md`.
