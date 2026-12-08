---
title: "DotNetToolUninstallSettings"
description: "The settings of dotnet tool uninstall, run by DotNet.ToolUninstall."
editUrl: false
---

Namespace: `Baun.Tools.DotNet` · Inherits from [`ToolSettings<DotNetToolUninstallSettings>`](../../baun/toolsettings-1/)

```csharp
public sealed class DotNetToolUninstallSettings : ToolSettings<DotNetToolUninstallSettings>
```

The settings of `dotnet tool uninstall`, run by [`DotNet.ToolUninstall`](../../baun-tools-dotnet/dotnet/#tooluninstalldotnettooluninstallsettings-cancellationtoken).

## Constructors

### DotNetToolUninstallSettings(string)

```csharp
public DotNetToolUninstallSettings(string package)
```

Creates settings of `dotnet tool uninstall`.

Parameters:

- `package`: The package of the tool.

## Methods

### Global

```csharp
public DotNetToolUninstallSettings Global()
```

Adds `--global`, so the tool is uninstalled for the current user instead of from the local tool manifest.

### Local

```csharp
public DotNetToolUninstallSettings Local()
```

Adds `--local`, so the tool is removed from the local tool manifest.

### ToolManifest

```csharp
public DotNetToolUninstallSettings ToolManifest(string manifest)
```

Adds `--tool-manifest`, the local tool manifest to use.

Parameters:

- `manifest`: The path of the manifest file.

### ToolPath

```csharp
public DotNetToolUninstallSettings ToolPath(string directory)
```

Adds `--tool-path`, the directory that contains the tool.

Parameters:

- `directory`: The directory.
