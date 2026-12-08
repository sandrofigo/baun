---
title: "DotNetToolUpdateSettings"
description: "The settings of dotnet tool update, run by DotNet.ToolUpdate."
editUrl: false
---

Namespace: `Baun.Tools.DotNet` · Inherits from [`ToolSettings<DotNetToolUpdateSettings>`](../../baun/toolsettings-1/)

```csharp
public sealed class DotNetToolUpdateSettings : ToolSettings<DotNetToolUpdateSettings>
```

The settings of `dotnet tool update`, run by [`DotNet.ToolUpdate`](../../baun-tools-dotnet/dotnet/#toolupdatedotnettoolupdatesettings-cancellationtoken).

## Constructors

### DotNetToolUpdateSettings()

```csharp
public DotNetToolUpdateSettings()
```

Creates settings of `dotnet tool update`.

## Methods

### AddSource

```csharp
public DotNetToolUpdateSettings AddSource(string source)
```

Adds `--add-source`, a package source to use in addition to the configured ones.

Parameters:

- `source`: The URL or path of the package source.

### All

```csharp
public DotNetToolUpdateSettings All()
```

Adds `--all`, so all tools are updated.

### AllowDowngrade

```csharp
public DotNetToolUpdateSettings AllowDowngrade()
```

Adds `--allow-downgrade`, so the tool can be changed to a lower version.

### ConfigFile

```csharp
public DotNetToolUpdateSettings ConfigFile(string file)
```

Adds `--configfile`, the NuGet configuration file to use.

Parameters:

- `file`: The path of the NuGet configuration file.

### DisableParallel

```csharp
public DotNetToolUpdateSettings DisableParallel()
```

Adds `--disable-parallel`, so projects aren't restored in parallel.

### Framework

```csharp
public DotNetToolUpdateSettings Framework(string framework)
```

Adds `--framework`, the target framework to update the tool for, such as `net10.0`.

Parameters:

- `framework`: The target framework.

### Global

```csharp
public DotNetToolUpdateSettings Global()
```

Adds `--global`, so the tool is updated for the current user instead of in the local tool manifest.

### IgnoreFailedSources

```csharp
public DotNetToolUpdateSettings IgnoreFailedSources()
```

Adds `--ignore-failed-sources`, so failing package sources are warnings instead of errors.

### Interactive

```csharp
public DotNetToolUpdateSettings Interactive()
```

Adds `--interactive`, so the command can wait for user input, such as to authenticate.

### Local

```csharp
public DotNetToolUpdateSettings Local()
```

Adds `--local`, so the tool is updated in the local tool manifest.

### NoHttpCache

```csharp
public DotNetToolUpdateSettings NoHttpCache()
```

Adds `--no-http-cache`, so packages and HTTP requests aren't cached.

### Package

```csharp
public DotNetToolUpdateSettings Package(string package)
```

Adds the package of the tool to update, such as `dotnetsay` or `dotnetsay@3.0.3`, instead of all tools with [`All`](#all).

Parameters:

- `package`: The package of the tool.

### Prerelease

```csharp
public DotNetToolUpdateSettings Prerelease()
```

Adds `--prerelease`, so prerelease packages are included.

### Source

```csharp
public DotNetToolUpdateSettings Source(string source)
```

Adds `--source`, a package source to use instead of the configured ones.

Parameters:

- `source`: The URL or path of the package source.

### ToolManifest

```csharp
public DotNetToolUpdateSettings ToolManifest(string manifest)
```

Adds `--tool-manifest`, the local tool manifest to use.

Parameters:

- `manifest`: The path of the manifest file.

### ToolPath

```csharp
public DotNetToolUpdateSettings ToolPath(string directory)
```

Adds `--tool-path`, the directory that contains the tool.

Parameters:

- `directory`: The directory.

### Verbosity

```csharp
public DotNetToolUpdateSettings Verbosity(DotNetVerbosity verbosity)
```

Adds `--verbosity`, which sets how much MSBuild writes.

Parameters:

- `verbosity`: The verbosity.

### Version

```csharp
public DotNetToolUpdateSettings Version(string version)
```

Adds `--version`, the version to update the tool package to, such as `1.2.3`.

Parameters:

- `version`: The version.
