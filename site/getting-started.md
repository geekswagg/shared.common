---
title: Getting started
nav_order: 2
---

# Getting started

## Install

```bash
dotnet add package ForgeFusion.Shared.Common
```

or in a project file:

```xml
<PackageReference Include="ForgeFusion.Shared.Common" Version="2.0.1" />
```

The only dependency is `Newtonsoft.Json`. The package targets `netstandard2.0`, so it works with:

| Runtime | Minimum |
|---|---|
| .NET Framework | 4.6.1 |
| .NET Core | 2.0 |
| .NET and .NET 5+ | any |
| Mono, Xamarin, Unity | versions that implement .NET Standard 2.0 |

{: .warning }
Do not reference both `Shared.Common` and `ForgeFusion.Shared.Common` in one project. Both contain `Common.dll`.

## Namespaces

The extension methods live in a few namespaces. Add the ones you need:

| You want | Add |
|---|---|
| Strings, URLs, enums (`StringExts`, `UrlExts`, `EnumExts`) | `using System.Extensions;` |
| Money, data sizes, dates and `ToHuman()`, `DataFormat`, `Country` | `using System.Formatting;` |
| `ToJson()`, `DeserializeTo<T>()`, `IsValidJson()` | `using Newtonsoft.Json;` |
| Collection helpers (`RemoveWhere`, `ForEach`, ...) | `using System.Linq;` |
| File names and streams | `using System.IO;` |
| Reflection helpers and `DescriptionAttr()` | `using System.Reflection.Extensions;` |
| `IsPositive()` and `Negate()` | `using System;` |

The [API reference]({% link reference/api.md %}) lists every type. [Features]({% link reference/features.md %}) lists the namespaces with their sizes.

## A first program

```csharp
using System;
using System.Extensions;
using System.Formatting;

Console.WriteLine("ada@example.com".IsEmailValid());         // True
Console.WriteLine(1234.5m.ToMoney(Country.KE));              // Ksh 1,234.50
Console.WriteLine(5400000L.HumanizeData(2));                 // 5.40 MB
Console.WriteLine(DateTime.UtcNow.AddHours(-3).ToMoment());  // 3 hrs ago
```

## Things to know

- **Pass the precision to the data-size helpers.** `5L.HumanizeData()`, `FormatBytes()` and their siblings are ambiguous when called with no
  arguments, because two overloads both have defaults. Write `HumanizeData(2)`. This is a known issue on the [roadmap]({% link roadmap.md %}).
- **Lambdas and `GetIndexOf`.** `GetIndexOf` has a `Func<T, bool>` and a `Predicate<T>` overload, so a bare lambda is ambiguous.
  Cast it: `list.GetIndexOf((Func<int, bool>)(n => n == 4))`.
- **`Backpack` is obsolete.** It is still public, and it is not recommended for new code.
- **`ToMoment()` is relative to now.** It is meant for display. Do not parse its output.
- **Thread safety.** `Constants.random` is a shared `Random`, which is not thread safe. Do not use it from several threads.
