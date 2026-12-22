# Security policy

## Supported versions

Security fixes are released for the latest minor version of `ForgeFusion.Shared.Common`.

| Version | Supported |
| --- | --- |
| 2.0.x | Yes |
| Older, and `Shared.Common` 2.0.0-beta or earlier | No. Upgrade to `ForgeFusion.Shared.Common`. |

## Reporting a vulnerability

Please do not open a public issue for a security problem.

Report it privately through GitHub:
<https://github.com/geekswagg/shared.common/security/advisories/new>

Include the affected version, what you found, and steps or code to reproduce it. We aim to
acknowledge a report within 5 working days and to publish a fix or mitigation for confirmed issues
within 30 days. You will be told if a fix needs longer.

## How the project is checked

| Check | Tool | When |
| --- | --- | --- |
| Known vulnerabilities in dependencies, secrets, misconfiguration | [Trivy](https://trivy.dev) | every push and pull request, weekly |
| NuGet vulnerability audit, direct and transitive | `dotnet list package --vulnerable` | every push and pull request, weekly |
| Static analysis for insecure patterns | [Semgrep](https://semgrep.dev), rules in `.semgrep/` | every push and pull request, weekly |
| Dependency updates | Dependabot, see `.github/dependabot.yml` | weekly |
| Architecture rules and public API contract | ArchUnitNET, see `Docs/architecture/` | every build |

Workflow actions are pinned to commit SHAs. Packages are published from tagged builds only.

## Known issues

Semgrep reports, and the architecture rules record, some existing debt: for example regular
expressions without a match timeout and a shared `System.Random` instance in `Common.Constants`.
Treat `Common.StringExts.Matches` as unsafe for untrusted patterns. These are tracked in the
architecture report and are not hidden.
