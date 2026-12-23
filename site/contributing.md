---
title: Contributing
nav_order: 6
---

# Contributing

## Set up

You need the .NET 10 SDK. The library targets `netstandard2.0`, and the tests and tools run on .NET 10.

```bash
git clone https://github.com/geekswagg/shared.common.git
cd shared.common
dotnet test tests/Common.UnitTests.csproj -c Release
```

## The gates

Run these before you open a pull request. CI runs the same checks.

```bash
dotnet format whitespace Shared.Common.sln --verify-no-changes
dotnet build tools/Common.StyleCheck -c Release
dotnet test tests/Common.UnitTests.csproj -c Release
dotnet test tests/Common.ArchitectureTests/Common.ArchitectureTests.csproj -c Release
dotnet pack src/Common.csproj -c Release -o /tmp/pack
```

## Rules

- **The public API is a contract.** Do not remove or change a public member. When you add one on purpose, run
  `dotnet run --project tools/Common.Contract -- generate` and commit `contracts/` and `Docs/architecture/`.
- **Follow the [code style]({% link reference/style.md %}).** It is the Google C# Style Guide. `dotnet format whitespace Shared.Common.sln` fixes most of it.
- **Architecture rules ratchet.** New violations fail the build, and a fixed one must be removed from the known-debt list. See the [rules]({% link reference/architecture-rules.md %}).
- **Performance claims need numbers.** Include a BenchmarkDotNet before and after.
- **No new package dependencies** without discussion.
- **Security.** Report vulnerabilities as described in the [security policy]({% link reference/security.md %}), not in a public issue.

## Releases

Maintainers publish by pushing a `v*` tag on `master`. AppVeyor builds, tests and pushes the package to NuGet. A published version can never be replaced.
