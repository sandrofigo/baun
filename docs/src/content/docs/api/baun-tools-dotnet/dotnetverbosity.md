---
title: "DotNetVerbosity"
description: "The verbosity of MSBuild, which --verbosity of commands such as dotnet build sets."
editUrl: false
---

Namespace: `Baun.Tools.DotNet`

```csharp
public enum DotNetVerbosity
```

The verbosity of MSBuild, which `--verbosity` of commands such as `dotnet build` sets.

## Values

- `Quiet`: `quiet`: only errors and warnings.
- `Minimal`: `minimal`: errors, warnings and the most important messages.
- `Normal`: `normal`.
- `Detailed`: `detailed`.
- `Diagnostic`: `diagnostic`: everything.
