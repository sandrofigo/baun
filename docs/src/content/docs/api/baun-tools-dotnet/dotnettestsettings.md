---
title: "DotNetTestSettings"
description: "The settings of dotnet test, run by DotNet.Test."
editUrl: false
---

Namespace: `Baun.Tools.DotNet` · Inherits from [`DotNetMSBuildSettings<DotNetTestSettings>`](../../baun-tools-dotnet/dotnetmsbuildsettings-1/)

```csharp
public sealed class DotNetTestSettings : DotNetMSBuildSettings<DotNetTestSettings>
```

The settings of `dotnet test`, run by [`DotNet.Test`](../../baun-tools-dotnet/dotnet/#testdotnettestsettings-cancellationtoken).

## Constructors

### DotNetTestSettings()

```csharp
public DotNetTestSettings()
```

Creates settings of `dotnet test`.

## Methods

### Configuration

```csharp
public DotNetTestSettings Configuration(string configuration)
```

Adds `--configuration`, such as `Release`.

Parameters:

- `configuration`: The build configuration.

### Framework

```csharp
public DotNetTestSettings Framework(string framework)
```

Adds `--framework`, such as `net10.0`.

Parameters:

- `framework`: The target framework.

### NoBuild

```csharp
public DotNetTestSettings NoBuild()
```

Adds `--no-build`, so the tests run without building first.

### NoRestore

```csharp
public DotNetTestSettings NoRestore()
```

Adds `--no-restore`, so the command doesn't restore packages first.

### Project

```csharp
public DotNetTestSettings Project(string project)
```

Adds `--project`, the project to test with Microsoft.Testing.Platform.

Parameters:

- `project`: The path of the project.

### Solution

```csharp
public DotNetTestSettings Solution(string solution)
```

Adds `--solution`, the solution to test with Microsoft.Testing.Platform.

Parameters:

- `solution`: The path of the solution.
