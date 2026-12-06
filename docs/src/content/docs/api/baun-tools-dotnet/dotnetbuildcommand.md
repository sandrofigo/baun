---
title: "DotNetBuildCommand"
description: "A dotnet build command, which DotNet.Build creates."
editUrl: false
---

Namespace: `Baun.Tools.DotNet` · Inherits from [`DotNetMSBuildCommand<DotNetBuildCommand>`](../../baun-tools-dotnet/dotnetmsbuildcommand-1/)

```csharp
public sealed class DotNetBuildCommand : DotNetMSBuildCommand<DotNetBuildCommand>
```

A `dotnet build` command, which [`DotNet.Build`](../../baun-tools-dotnet/dotnet/#build) creates.

## Methods

### Configuration

```csharp
public DotNetBuildCommand Configuration(string configuration)
```

Adds `--configuration`, such as `Release`.

Parameters:

- `configuration`: The build configuration.

### Framework

```csharp
public DotNetBuildCommand Framework(string framework)
```

Adds `--framework`, such as `net10.0`.

Parameters:

- `framework`: The target framework.

### NoRestore

```csharp
public DotNetBuildCommand NoRestore()
```

Adds `--no-restore`, so the command doesn't restore packages first.

### Output

```csharp
public DotNetBuildCommand Output(string directory)
```

Adds `--output`, the directory to put the built files in.

Parameters:

- `directory`: The output directory.

### SelfContained

```csharp
public DotNetBuildCommand SelfContained(bool selfContained = true)
```

Adds `--self-contained` or `--no-self-contained`, whether to include the .NET runtime with the app.

Parameters:

- `selfContained`: Whether the app is self-contained.
