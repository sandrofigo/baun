---
title: "DotNetPublishCommand"
description: "A dotnet publish command, which DotNet.Publish creates."
editUrl: false
---

Namespace: `Baun.Tools.DotNet` · Inherits from [`DotNetMSBuildCommand<DotNetPublishCommand>`](../../baun-tools-dotnet/dotnetmsbuildcommand-1/)

```csharp
public sealed class DotNetPublishCommand : DotNetMSBuildCommand<DotNetPublishCommand>
```

A `dotnet publish` command, which [`DotNet.Publish`](../../baun-tools-dotnet/dotnet/#publish) creates.

## Methods

### Configuration

```csharp
public DotNetPublishCommand Configuration(string configuration)
```

Adds `--configuration`, such as `Release`.

Parameters:

- `configuration`: The build configuration.

### Framework

```csharp
public DotNetPublishCommand Framework(string framework)
```

Adds `--framework`, such as `net10.0`.

Parameters:

- `framework`: The target framework.

### NoBuild

```csharp
public DotNetPublishCommand NoBuild()
```

Adds `--no-build`, so the files are published without building first.

### NoRestore

```csharp
public DotNetPublishCommand NoRestore()
```

Adds `--no-restore`, so the command doesn't restore packages first.

### Output

```csharp
public DotNetPublishCommand Output(string directory)
```

Adds `--output`, the directory to publish to.

Parameters:

- `directory`: The output directory.

### SelfContained

```csharp
public DotNetPublishCommand SelfContained(bool selfContained = true)
```

Adds `--self-contained` or `--no-self-contained`, whether to publish the .NET runtime with the app.

Parameters:

- `selfContained`: Whether the app is self-contained.
