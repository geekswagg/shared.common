# Release notes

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
