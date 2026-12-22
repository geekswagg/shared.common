# Changelog

All notable changes to `ForgeFusion.Shared.Common` are documented in this file.
The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and the
project uses [Semantic Versioning](https://semver.org/).

## [2.0.0] - 2026-12-22

First stable release of the ForgeFusion build of [Shared.Common](https://github.com/tmacharia/shared.common)
`2.0.0-beta` by Timothy Macharia.

### Added
- Published as the NuGet package `ForgeFusion.Shared.Common`.
- AppVeyor pipeline (`appveyor.yml`) that builds, tests and, for version tags, publishes to NuGet.
- Package validation: packing fails if the public API breaks compared with `Shared.Common` `2.0.0-beta`.
- `CHANGELOG.md`, `RELEASE_NOTES.md`, `CONTRIBUTORS.md`, `OWNERS.md` and `.github/CODEOWNERS`.

### Changed
- Updated `Newtonsoft.Json` to 13.0.4.
- Unit tests now run on .NET 10.
- README badges point at this fork's CI and NuGet package.

### Removed
- The workflow that published to nuget.org on every push to `master`. Publishing now happens
  only for version tags.

### Compatibility
- The namespaces, the assembly name (`Common`) and the public API are unchanged.
- Reference only one of `Shared.Common` and `ForgeFusion.Shared.Common` in a project, because
  both contain `Common.dll`.

[2.0.0]: https://github.com/geekswagg/shared.common/releases/tag/v2.0.0
