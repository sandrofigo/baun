---
title: "DotNetRestoreSettings"
description: "The settings of dotnet restore, run by DotNet.Restore."
editUrl: false
---

Namespace: `Baun.Tools.DotNet` · Inherits from [`DotNetMSBuildSettings<DotNetRestoreSettings>`](../../baun-tools-dotnet/dotnetmsbuildsettings-1/)

```csharp
public sealed class DotNetRestoreSettings : DotNetMSBuildSettings<DotNetRestoreSettings>
```

The settings of `dotnet restore`, run by [`DotNet.Restore`](../../baun-tools-dotnet/dotnet/#restoredotnetrestoresettings-cancellationtoken).

## Constructors

### DotNetRestoreSettings()

```csharp
public DotNetRestoreSettings()
```

Creates settings of `dotnet restore`.

## Methods

### Project

```csharp
public DotNetRestoreSettings Project(string project)
```

Adds the project to restore, or the directory that contains it, instead of the one in the working directory.

Parameters:

- `project`: The path of the project or its directory.

### Solution

```csharp
public DotNetRestoreSettings Solution(string solution)
```

Adds the solution to restore instead of the one in the working directory.

Parameters:

- `solution`: The path of the solution.
