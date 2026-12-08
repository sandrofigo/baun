---
title: "DotNetPublishSettings"
description: "The settings of dotnet publish, run by DotNet.Publish."
editUrl: false
---

Namespace: `Baun.Tools.DotNet` · Inherits from [`DotNetMSBuildSettings<DotNetPublishSettings>`](../../baun-tools-dotnet/dotnetmsbuildsettings-1/)

```csharp
public sealed class DotNetPublishSettings : DotNetMSBuildSettings<DotNetPublishSettings>
```

The settings of `dotnet publish`, run by [`DotNet.Publish`](../../baun-tools-dotnet/dotnet/#publishdotnetpublishsettings-cancellationtoken).

## Constructors

### DotNetPublishSettings()

```csharp
public DotNetPublishSettings()
```

Creates settings of `dotnet publish`.

## Methods

### Configuration

```csharp
public DotNetPublishSettings Configuration(string configuration)
```

Adds `--configuration`, such as `Release`.

Parameters:

- `configuration`: The build configuration.

### Framework

```csharp
public DotNetPublishSettings Framework(string framework)
```

Adds `--framework`, such as `net10.0`.

Parameters:

- `framework`: The target framework.

### NoBuild

```csharp
public DotNetPublishSettings NoBuild()
```

Adds `--no-build`, so the files are published without building first.

### NoRestore

```csharp
public DotNetPublishSettings NoRestore()
```

Adds `--no-restore`, so the command doesn't restore packages first.

### Output

```csharp
public DotNetPublishSettings Output(string directory)
```

Adds `--output`, the directory to publish to.

Parameters:

- `directory`: The output directory.

### Project

```csharp
public DotNetPublishSettings Project(string project)
```

Adds the project to publish, or the directory that contains it, instead of the one in the working directory.

Parameters:

- `project`: The path of the project or its directory.

### SelfContained

```csharp
public DotNetPublishSettings SelfContained(bool selfContained = true)
```

Adds `--self-contained` or `--no-self-contained`: whether to publish the .NET runtime with the app.

Parameters:

- `selfContained`: Whether the app is self-contained.

### Solution

```csharp
public DotNetPublishSettings Solution(string solution)
```

Adds the solution to publish instead of the one in the working directory.

Parameters:

- `solution`: The path of the solution.
