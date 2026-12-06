---
title: "DotNetCleanCommand"
description: "A dotnet clean command, which DotNet.Clean creates."
editUrl: false
---

Namespace: `Baun.Tools.DotNet` · Inherits from [`DotNetMSBuildCommand<DotNetCleanCommand>`](../../baun-tools-dotnet/dotnetmsbuildcommand-1/)

```csharp
public sealed class DotNetCleanCommand : DotNetMSBuildCommand<DotNetCleanCommand>
```

A `dotnet clean` command, which [`DotNet.Clean`](../../baun-tools-dotnet/dotnet/#clean) creates.

## Methods

### Configuration

```csharp
public DotNetCleanCommand Configuration(string configuration)
```

Adds `--configuration`, such as `Release`.

Parameters:

- `configuration`: The configuration to clean.

### Framework

```csharp
public DotNetCleanCommand Framework(string framework)
```

Adds `--framework`, such as `net10.0`.

Parameters:

- `framework`: The target framework to clean.

### Output

```csharp
public DotNetCleanCommand Output(string directory)
```

Adds `--output`, the directory with the built files to clean.

Parameters:

- `directory`: The output directory.
