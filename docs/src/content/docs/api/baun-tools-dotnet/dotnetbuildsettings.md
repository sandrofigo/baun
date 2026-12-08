---
title: "DotNetBuildSettings"
description: "The settings of dotnet build, run by DotNet.Build."
editUrl: false
---

Namespace: `Baun.Tools.DotNet` · Inherits from [`DotNetMSBuildSettings<DotNetBuildSettings>`](../../baun-tools-dotnet/dotnetmsbuildsettings-1/)

```csharp
public sealed class DotNetBuildSettings : DotNetMSBuildSettings<DotNetBuildSettings>
```

The settings of `dotnet build`, run by [`DotNet.Build`](../../baun-tools-dotnet/dotnet/#builddotnetbuildsettings-cancellationtoken).

## Constructors

### DotNetBuildSettings()

```csharp
public DotNetBuildSettings()
```

Creates settings of `dotnet build`.

## Methods

### Configuration

```csharp
public DotNetBuildSettings Configuration(string configuration)
```

Adds `--configuration`, such as `Release`.

Parameters:

- `configuration`: The build configuration.

### Framework

```csharp
public DotNetBuildSettings Framework(string framework)
```

Adds `--framework`, such as `net10.0`.

Parameters:

- `framework`: The target framework.

### NoRestore

```csharp
public DotNetBuildSettings NoRestore()
```

Adds `--no-restore`, so the command doesn't restore packages first.

### Output

```csharp
public DotNetBuildSettings Output(string directory)
```

Adds `--output`, the directory to put the built files in.

Parameters:

- `directory`: The output directory.

### Project

```csharp
public DotNetBuildSettings Project(string project)
```

Adds the project to build, or the directory that contains it, instead of the one in the working directory.

Parameters:

- `project`: The path of the project or its directory.

### SelfContained

```csharp
public DotNetBuildSettings SelfContained(bool selfContained = true)
```

Adds `--self-contained` or `--no-self-contained`: whether to include the .NET runtime with the app.

Parameters:

- `selfContained`: Whether the app is self-contained.

### Solution

```csharp
public DotNetBuildSettings Solution(string solution)
```

Adds the solution to build instead of the one in the working directory.

Parameters:

- `solution`: The path of the solution.
