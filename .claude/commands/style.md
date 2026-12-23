---
description: Check or fix Google C# style conformity (usage: /style [check|fix])
argument-hint: [check|fix]
allowed-tools: Bash, Read, Edit
---

Use the `google-csharp-style` skill. Mode: `$ARGUMENTS` (default `check`).

- `check`: run `dotnet format whitespace Shared.Common.sln --verify-no-changes`, `dotnet build tools/Common.StyleCheck -c Release`, and the architecture tests (STYLE-001). Report each result, and for failures the first useful lines.
- `fix`: run `dotnet format whitespace Shared.Common.sln`, then the StyleCheck build and fix what remains by hand (naming, braces). Never rename a public member or change a signature: report those instead, and add them to `Docs/STYLE.md` if they are deliberate. Re-run `check`, the unit tests and `dotnet run --project tools/Common.Contract -c Release -- check` (the public API must be unchanged). Do not commit.
