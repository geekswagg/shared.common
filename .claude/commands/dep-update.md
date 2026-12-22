---
description: Review outdated or vulnerable dependencies and apply safe updates, then run all gates
allowed-tools: Bash, Read, Edit
---

1. `dotnet list Shared.Common.sln package --outdated` and `--vulnerable --include-transitive`.
2. Propose updates grouped by risk (patch, minor, major). Apply patch and minor updates to test, tool and benchmark projects. For `src/Common.csproj` (Newtonsoft.Json), apply only after telling me what changes.
3. Run `/verify`. If anything fails, revert that update and report why.
4. Add a `CHANGELOG.md` entry under an Unreleased section for any change that ships in the package. $ARGUMENTS
