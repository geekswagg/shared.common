# Release notes

## 2.0.1 (2026-12-23)

A patch release. There are no API or behaviour changes, so upgrading from 2.0.0 needs no code changes.

**Highlights**
- The package README on nuget.org now shows the logo, working badges and working links, and has an Install section.
- `SetPropertyValue` keeps the original stack trace when it rethrows an exception.
- The library builds with zero warnings, and the repository now follows the Google C# Style Guide.
  This is internal tooling and has no effect on the package contents.

## 2.0.0 (2026-12-22)

The first stable ForgeFusion build of Shared.Common, based on `Shared.Common` `2.0.0-beta`.
It lets ForgeFusion libraries stop depending on a beta package.

**Highlights**
- New package id: `ForgeFusion.Shared.Common`.
- No API changes. Namespaces, the assembly name (`Common`) and the public API match
  `Shared.Common` `2.0.0-beta`, and packing fails if they drift.
- `Newtonsoft.Json` updated to 13.0.4.
- Tested on .NET 10; the library still targets `netstandard2.0`.

**Upgrading from `Shared.Common`**
1. Remove the `Shared.Common` package reference.
2. Add `ForgeFusion.Shared.Common` 2.0.0.
3. Rebuild. No code changes are needed.

Do not reference both packages in one project, as both contain `Common.dll`.

See [CHANGELOG.md](CHANGELOG.md) for the full list of changes.
