---
title: "DotNetToolInstallSettings"
description: "The settings of dotnet tool install, run by DotNet.ToolInstall."
editUrl: false
---

Namespace: `Baun.Tools.DotNet` · Inherits from [`ToolSettings<DotNetToolInstallSettings>`](../../baun/toolsettings-1/)

```csharp
public sealed class DotNetToolInstallSettings : ToolSettings<DotNetToolInstallSettings>
```

The settings of `dotnet tool install`, run by [`DotNet.ToolInstall`](../../baun-tools-dotnet/dotnet/#toolinstalldotnettoolinstallsettings-cancellationtoken).

## Constructors

### DotNetToolInstallSettings(string)

```csharp
public DotNetToolInstallSettings(string package)
```

Creates settings of `dotnet tool install`.

Parameters:

- `package`: The package of the tool, such as `dotnetsay` or `dotnetsay@3.0.3`.

## Methods

### AddSource

```csharp
public DotNetToolInstallSettings AddSource(string source)
```

Adds `--add-source`, a package source to use in addition to the configured ones.

Parameters:

- `source`: The URL or path of the package source.

### AllowDowngrade

```csharp
public DotNetToolInstallSettings AllowDowngrade()
```

Adds `--allow-downgrade`, so the tool can be changed to a lower version.

### AllowRollForward

```csharp
public DotNetToolInstallSettings AllowRollForward()
```

Adds `--allow-roll-forward`, so the tool can run on a newer .NET runtime if the one it targets isn't installed.

### Arch

```csharp
public DotNetToolInstallSettings Arch(string architecture)
```

Adds `--arch`, the target architecture, such as `x64`.

Parameters:

- `architecture`: The target architecture.

### ConfigFile

```csharp
public DotNetToolInstallSettings ConfigFile(string file)
```

Adds `--configfile`, the NuGet configuration file to use.

Parameters:

- `file`: The path of the NuGet configuration file.

### CreateManifestIfNeeded

```csharp
public DotNetToolInstallSettings CreateManifestIfNeeded(bool createManifestIfNeeded = true)
```

Adds `--create-manifest-if-needed`: whether to create a local tool manifest if none is found, which `dotnet tool install` does by default.

Parameters:

- `createManifestIfNeeded`: Whether to create a manifest.

### DisableParallel

```csharp
public DotNetToolInstallSettings DisableParallel()
```

Adds `--disable-parallel`, so projects aren't restored in parallel.

### Framework

```csharp
public DotNetToolInstallSettings Framework(string framework)
```

Adds `--framework`, the target framework to install the tool for, such as `net10.0`.

Parameters:

- `framework`: The target framework.

### Global

```csharp
public DotNetToolInstallSettings Global()
```

Adds `--global`, so the tool is installed for the current user instead of in the local tool manifest.

### IgnoreFailedSources

```csharp
public DotNetToolInstallSettings IgnoreFailedSources()
```

Adds `--ignore-failed-sources`, so failing package sources are warnings instead of errors.

### Interactive

```csharp
public DotNetToolInstallSettings Interactive()
```

Adds `--interactive`, so the command can wait for user input, such as to authenticate.

### Local

```csharp
public DotNetToolInstallSettings Local()
```

Adds `--local`, so the tool is installed in the local tool manifest.

### NoHttpCache

```csharp
public DotNetToolInstallSettings NoHttpCache()
```

Adds `--no-http-cache`, so packages and HTTP requests aren't cached.

### Prerelease

```csharp
public DotNetToolInstallSettings Prerelease()
```

Adds `--prerelease`, so prerelease packages are included.

### Source

```csharp
public DotNetToolInstallSettings Source(string source)
```

Adds `--source`, a package source to use instead of the configured ones.

Parameters:

- `source`: The URL or path of the package source.

### ToolManifest

```csharp
public DotNetToolInstallSettings ToolManifest(string manifest)
```

Adds `--tool-manifest`, the local tool manifest to use.

Parameters:

- `manifest`: The path of the manifest file.

### ToolPath

```csharp
public DotNetToolInstallSettings ToolPath(string directory)
```

Adds `--tool-path`, the directory to install the tool in.

Parameters:

- `directory`: The directory.

### Verbosity

```csharp
public DotNetToolInstallSettings Verbosity(DotNetVerbosity verbosity)
```

Adds `--verbosity`, which sets how much MSBuild writes.

Parameters:

- `verbosity`: The verbosity.

### Version

```csharp
public DotNetToolInstallSettings Version(string version)
```

Adds `--version`, the version of the tool package, such as `1.2.3`.

Parameters:

- `version`: The version.
