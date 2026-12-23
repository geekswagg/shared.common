---
title: Migration guide
nav_order: 4
---

# Migrating from `Shared.Common`

`ForgeFusion.Shared.Common` is a stable build of [Shared.Common](https://github.com/tmacharia/shared.common) `2.0.0-beta` by Timothy Macharia, used under the MIT licence.
The namespaces, the assembly name (`Common`) and the public API are the same. Packing fails if they drift from the beta, so the swap is a package change only.

## Steps

1. Remove the `Shared.Common` package reference.
2. Add `ForgeFusion.Shared.Common`.
3. Restore and rebuild. No code changes are needed.

```bash
dotnet remove package Shared.Common
dotnet add package ForgeFusion.Shared.Common
```

{: .warning }
Never reference both packages in one project. Both contain `Common.dll`, and the build or the runtime will pick one at random.

## What changed

| Area | Change |
|---|---|
| Package id | `ForgeFusion.Shared.Common` |
| Version | 2.0.0 stable, then 2.0.1. Semantic versioning from here |
| `Newtonsoft.Json` | 13.0.4 |
| Publishing | Version tags on `master`, through AppVeyor |
| Quality | Architecture rules, security scanning and the Google C# style on every build |

## Version history

| Version | Notes |
|---|---|
| 2.0.1 | README fixes for nuget.org, original stack trace kept on rethrow. No API change |
| 2.0.0 | First stable ForgeFusion build |

See the [changelog]({% link reference/changelog.md %}) for details.

## Upgrading within ForgeFusion.Shared.Common

The public API is a contract. Additions arrive in minor versions and a break needs a major version. The [roadmap]({% link roadmap.md %}) lists
the changes that would be breaking, so you can see them coming.
