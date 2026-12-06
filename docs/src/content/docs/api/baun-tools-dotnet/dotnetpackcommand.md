---
title: "DotNetPackCommand"
description: "A dotnet pack command, which DotNet.Pack creates."
editUrl: false
---

Namespace: `Baun.Tools.DotNet` · Inherits from [`DotNetMSBuildCommand<DotNetPackCommand>`](../../baun-tools-dotnet/dotnetmsbuildcommand-1/)

```csharp
public sealed class DotNetPackCommand : DotNetMSBuildCommand<DotNetPackCommand>
```

A `dotnet pack` command, which [`DotNet.Pack`](../../baun-tools-dotnet/dotnet/#pack) creates.

## Methods

### Configuration

```csharp
public DotNetPackCommand Configuration(string configuration)
```

Adds `--configuration`, such as `Release`.

Parameters:

- `configuration`: The build configuration.

### NoBuild

```csharp
public DotNetPackCommand NoBuild()
```

Adds `--no-build`, so the packages are created without building first.

### NoRestore

```csharp
public DotNetPackCommand NoRestore()
```

Adds `--no-restore`, so the command doesn't restore packages first.

### Output

```csharp
public DotNetPackCommand Output(string directory)
```

Adds `--output`, the directory to put the packages in.

Parameters:

- `directory`: The output directory.
