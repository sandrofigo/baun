---
title: "DotNetPackSettings"
description: "The settings of dotnet pack, run by DotNet.Pack."
editUrl: false
---

Namespace: `Baun.Tools.DotNet` · Inherits from [`DotNetMSBuildSettings<DotNetPackSettings>`](../../baun-tools-dotnet/dotnetmsbuildsettings-1/)

```csharp
public sealed class DotNetPackSettings : DotNetMSBuildSettings<DotNetPackSettings>
```

The settings of `dotnet pack`, run by [`DotNet.Pack`](../../baun-tools-dotnet/dotnet/#packdotnetpacksettings-cancellationtoken).

## Constructors

### DotNetPackSettings()

```csharp
public DotNetPackSettings()
```

Creates settings of `dotnet pack`.

## Methods

### Configuration

```csharp
public DotNetPackSettings Configuration(string configuration)
```

Adds `--configuration`, such as `Release`.

Parameters:

- `configuration`: The build configuration.

### NoBuild

```csharp
public DotNetPackSettings NoBuild()
```

Adds `--no-build`, so the packages are created without building first.

### NoRestore

```csharp
public DotNetPackSettings NoRestore()
```

Adds `--no-restore`, so the command doesn't restore packages first.

### Output

```csharp
public DotNetPackSettings Output(string directory)
```

Adds `--output`, the directory to put the packages in.

Parameters:

- `directory`: The output directory.

### Project

```csharp
public DotNetPackSettings Project(string project)
```

Adds the project to pack, or the directory that contains it, instead of the one in the working directory.

Parameters:

- `project`: The path of the project or its directory.

### Solution

```csharp
public DotNetPackSettings Solution(string solution)
```

Adds the solution to pack instead of the one in the working directory.

Parameters:

- `solution`: The path of the solution.
