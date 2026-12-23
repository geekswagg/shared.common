---
name: google-csharp-style
description: Apply, check or review the Google C# Style Guide conformity of this repository (formatting, naming, braces, 100 columns, plus the review-only guidance on comments, var, containers, LINQ). Use when writing or reviewing C# here, when the style gate or STYLE-001 fails, or when asked about code style.
---

# Google C# style

Standard: https://google.github.io/styleguide/csharpguide.html. Encoded in `.editorconfig`, explained with the deliberate exceptions in `Docs/STYLE.md`.

## Commands

```bash
dotnet format whitespace Shared.Common.sln                       # fix indentation, brace layout, spacing
dotnet format whitespace Shared.Common.sln --verify-no-changes   # the CI check
dotnet build tools/Common.StyleCheck -c Release                  # style analyzers on src/ (braces, naming, modifier order, using placement)
dotnet test tests/Common.ArchitectureTests/Common.ArchitectureTests.csproj -c Release   # includes STYLE-001, the 100 column ratchet
```

`dotnet format style` does not work on `src/` (netstandard2.0 / C# 7.3 does not run the analyzers). To auto-fix braces or modifier order there,
use a throwaway `net10.0` project that compiles `src/**/*.cs` with `EnforceCodeStyleInBuild`, as `tools/Common.StyleCheck` does.

## Rules that are enforced

2-space indent, no tabs. K&R braces (none before an opening brace, none before `else`/`catch`/`finally`). Braces always, even for one statement.
`using` outside the namespace, `System` first, then alphabetical. Modifier order `public protected internal private new abstract virtual override sealed static readonly ...`.
PascalCase types, methods, enums, public members, namespaces. camelCase locals and parameters. `_camelCase` private, protected and internal fields and properties
(const and static do not change this). Interfaces start with `I`. Acronyms are words: `MyRpc`, not `MyRPC`. 100 columns.

## Rules reviewed by hand

- **Comments**: non-obvious classes and almost every method get a comment starting with a verb ("Opens the file"). Say what inputs and outputs are, whether arguments may be null,
  whether the object keeps arguments after the call, and performance implications. Do not state the obvious. Tricky blocks get an explanatory comment. Empty `<summary>` blocks are not documentation: fill them or leave them out.
- **Constants**: make it `const` if it can be, else `readonly`. Named constants over magic numbers.
- **Containers**: parameters use the type with the fewest capabilities needed (`IReadOnlyCollection`). `IEnumerable` only if the code iterates at most once.
  Return `IList` over `List` when handing over ownership. `List<>` over arrays for public APIs unless the size is fixed.
- **Properties and bodies**: expression-bodied for single-line read-only properties; `{ get; set; }` otherwise. Expression bodies for single-statement methods only.
- **LINQ**: short, single-line calls. Method syntax, not query syntax. No `Container.ForEach` for more than one statement.
- **Lambdas** longer than a couple of statements, or reused, become named methods.
- **`out`/`ref`**: `out` parameters last. `ref` rarely, never as a struct performance trick or to pass a mutable container.
- **Structs**: almost always a class. **Tuples**: prefer a named type. **Nullable structs**: prefer a `bool` result plus `out` where performance matters.
- **Delegates**: call with `?.Invoke()`. **`var`**: when the type is obvious or noise, not for basic types like `var ok = true`.
- **Strings**: whatever reads best, but `StringBuilder` for repeated concatenation. **Removing while iterating**: `RemoveAll`, or build a new container.
- **Arguments**: when a literal is unclear (`Foo(x, 7, false, null)`), use named arguments, an enum instead of a bool, or an options object.
- **Attributes** on the line above the member, one per line.

## When the guide conflicts with the public API

The public API always wins. Never rename a public member, change a signature or move a namespace for style. Add a row to the exceptions table in `Docs/STYLE.md`
and suppress only that diagnostic in place, with a reason (`#pragma warning disable IDE1006` plus a comment).

## 100 column ratchet

Do not raise a number in `tests/Common.ArchitectureTests/line-length-baseline.txt`. When you shorten lines, lower the number: STYLE-001 tells you the new value.
