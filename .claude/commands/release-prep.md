---
description: Prepare a release (version, changelog, notes, gates). Never tags or pushes
argument-hint: <version>
allowed-tools: Bash, Read, Edit
---

Use the `release` skill to prepare version `$ARGUMENTS`: pick or verify the semantic version from the contract diff, update `src/Common.csproj`, `CHANGELOG.md` and `RELEASE_NOTES.md`, run all gates, and show me the final checklist.
Stop before tagging. Creating or pushing the `v<version>` tag publishes to NuGet and cannot be undone, so only do it if I explicitly say so afterwards.
