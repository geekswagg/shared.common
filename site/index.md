---
title: Home
layout: home
nav_order: 1
description: Extension methods and helpers for .NET.
---

# ForgeFusion.Shared.Common

A dependency-light .NET library of extension methods and helpers for strings, formatting, reflection, collections, IO and JSON.
It targets `netstandard2.0`, so it runs on .NET Framework 4.6.1 and later, .NET Core 2.0 and later, and every current .NET.

[![NuGet](https://img.shields.io/nuget/v/ForgeFusion.Shared.Common.svg?logo=nuget)](https://www.nuget.org/packages/ForgeFusion.Shared.Common)
[![Build status](https://ci.appveyor.com/api/projects/status/github/geekswagg/shared.common?branch=master&svg=true)](https://ci.appveyor.com/project/CollinsOmwenga/shared-common)

```bash
dotnet add package ForgeFusion.Shared.Common
```

```csharp
using System.Extensions;

"Hello, wonderful world of extension methods".Truncate(20);   // "Hello, wonderful wor..."
"Hello, World! Ünïcode & more".GenerateUrlSlug();             // "hello-world-unicode-more"
```

## Where to go

| I want to | Read |
|---|---|
| Install it and make a first call | [Getting started]({% link getting-started.md %}) |
| See working examples by area | [Usage guide]({% link usage.md %}) |
| Move from `Shared.Common` | [Migration guide]({% link migration.md %}) |
| Look up a method | [API reference]({% link reference/api.md %}) |
| See what is planned | [Roadmap]({% link roadmap.md %}) |
| Contribute | [Contributing]({% link contributing.md %}) |

## What you get

- 118 extension methods over `string`, numbers, dates, enums, collections, streams and objects.
- A stable public API. It is a contract, checked on every build against a generated snapshot, and packing fails if it breaks.
- Quality gates on every change: unit tests, ArchUnitNET architecture rules, Semgrep, Trivy, NuGet vulnerability audit and the Google C# style.
