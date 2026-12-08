---
title: "DotNetCleanSettings"
description: "The settings of dotnet clean, run by DotNet.Clean."
editUrl: false
---

Namespace: `Baun.Tools.DotNet` · Inherits from [`DotNetMSBuildSettings<DotNetCleanSettings>`](../../baun-tools-dotnet/dotnetmsbuildsettings-1/)

```csharp
public sealed class DotNetCleanSettings : DotNetMSBuildSettings<DotNetCleanSettings>
```

The settings of `dotnet clean`, run by [`DotNet.Clean`](../../baun-tools-dotnet/dotnet/#cleandotnetcleansettings-cancellationtoken).

## Constructors

### DotNetCleanSettings()

```csharp
public DotNetCleanSettings()
```

Creates settings of `dotnet clean`.

## Methods

### Configuration

```csharp
public DotNetCleanSettings Configuration(string configuration)
```

Adds `--configuration`, such as `Release`.

Parameters:

- `configuration`: The configuration to clean.

### Framework

```csharp
public DotNetCleanSettings Framework(string framework)
```

Adds `--framework`, such as `net10.0`.

Parameters:

- `framework`: The target framework to clean.

### Output

```csharp
public DotNetCleanSettings Output(string directory)
```

Adds `--output`, the directory with the built files to clean.

Parameters:

- `directory`: The output directory.

### Project

```csharp
public DotNetCleanSettings Project(string project)
```

Adds the project to clean, or the directory that contains it, instead of the one in the working directory.

Parameters:

- `project`: The path of the project or its directory.

### Solution

```csharp
public DotNetCleanSettings Solution(string solution)
```

Adds the solution to clean instead of the one in the working directory.

Parameters:

- `solution`: The path of the solution.
