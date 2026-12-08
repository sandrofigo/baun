---
title: "DotNetToolRestoreSettings"
description: "The settings of dotnet tool restore, run by DotNet.ToolRestore."
editUrl: false
---

Namespace: `Baun.Tools.DotNet` · Inherits from [`ToolSettings<DotNetToolRestoreSettings>`](../../baun/toolsettings-1/)

```csharp
public sealed class DotNetToolRestoreSettings : ToolSettings<DotNetToolRestoreSettings>
```

The settings of `dotnet tool restore`, run by [`DotNet.ToolRestore`](../../baun-tools-dotnet/dotnet/#toolrestoredotnettoolrestoresettings-cancellationtoken).

## Constructors

### DotNetToolRestoreSettings()

```csharp
public DotNetToolRestoreSettings()
```

Creates settings of `dotnet tool restore`.

## Methods

### AddSource

```csharp
public DotNetToolRestoreSettings AddSource(string source)
```

Adds `--add-source`, a package source to use in addition to the configured ones.

Parameters:

- `source`: The URL or path of the package source.

### ConfigFile

```csharp
public DotNetToolRestoreSettings ConfigFile(string file)
```

Adds `--configfile`, the NuGet configuration file to use.

Parameters:

- `file`: The path of the NuGet configuration file.

### DisableParallel

```csharp
public DotNetToolRestoreSettings DisableParallel()
```

Adds `--disable-parallel`, so projects aren't restored in parallel.

### IgnoreFailedSources

```csharp
public DotNetToolRestoreSettings IgnoreFailedSources()
```

Adds `--ignore-failed-sources`, so failing package sources are warnings instead of errors.

### Interactive

```csharp
public DotNetToolRestoreSettings Interactive()
```

Adds `--interactive`, so the command can wait for user input, such as to authenticate.

### NoHttpCache

```csharp
public DotNetToolRestoreSettings NoHttpCache()
```

Adds `--no-http-cache`, so packages and HTTP requests aren't cached.

### ToolManifest

```csharp
public DotNetToolRestoreSettings ToolManifest(string manifest)
```

Adds `--tool-manifest`, the local tool manifest to restore.

Parameters:

- `manifest`: The path of the manifest file.

### Verbosity

```csharp
public DotNetToolRestoreSettings Verbosity(DotNetVerbosity verbosity)
```

Adds `--verbosity`, which sets how much MSBuild writes.

Parameters:

- `verbosity`: The verbosity.
