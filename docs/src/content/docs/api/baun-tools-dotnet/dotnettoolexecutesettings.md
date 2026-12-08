---
title: "DotNetToolExecuteSettings"
description: "The settings of dotnet tool execute, run by DotNet.ToolExecute."
editUrl: false
---

Namespace: `Baun.Tools.DotNet` · Inherits from [`ToolSettings<DotNetToolExecuteSettings>`](../../baun/toolsettings-1/)

```csharp
public sealed class DotNetToolExecuteSettings : ToolSettings<DotNetToolExecuteSettings>
```

The settings of `dotnet tool execute`, run by [`DotNet.ToolExecute`](../../baun-tools-dotnet/dotnet/#toolexecutedotnettoolexecutesettings-cancellationtoken).

## Constructors

### DotNetToolExecuteSettings(string)

```csharp
public DotNetToolExecuteSettings(string package)
```

Creates settings of `dotnet tool execute`.

Parameters:

- `package`: The package of the tool, such as `dotnetsay` or `dotnetsay@3.0.3`.

## Methods

### AddSource

```csharp
public DotNetToolExecuteSettings AddSource(string source)
```

Adds `--add-source`, a package source to use in addition to the configured ones.

Parameters:

- `source`: The URL or path of the package source.

### AllowRollForward

```csharp
public DotNetToolExecuteSettings AllowRollForward()
```

Adds `--allow-roll-forward`, so the tool can run on a newer .NET runtime if the one it targets isn't installed.

### ConfigFile

```csharp
public DotNetToolExecuteSettings ConfigFile(string file)
```

Adds `--configfile`, the NuGet configuration file to use.

Parameters:

- `file`: The path of the NuGet configuration file.

### DisableParallel

```csharp
public DotNetToolExecuteSettings DisableParallel()
```

Adds `--disable-parallel`, so projects aren't restored in parallel.

### IgnoreFailedSources

```csharp
public DotNetToolExecuteSettings IgnoreFailedSources()
```

Adds `--ignore-failed-sources`, so failing package sources are warnings instead of errors.

### Interactive

```csharp
public DotNetToolExecuteSettings Interactive()
```

Adds `--interactive`, so the command can wait for user input, such as to authenticate.

### NoHttpCache

```csharp
public DotNetToolExecuteSettings NoHttpCache()
```

Adds `--no-http-cache`, so packages and HTTP requests aren't cached.

### Prerelease

```csharp
public DotNetToolExecuteSettings Prerelease()
```

Adds `--prerelease`, so prerelease packages are included.

### Source

```csharp
public DotNetToolExecuteSettings Source(string source)
```

Adds `--source`, a package source to use instead of the configured ones.

Parameters:

- `source`: The URL or path of the package source.

### ToolArguments

```csharp
public DotNetToolExecuteSettings ToolArguments(params string[] arguments)
```

Adds `--` and `arguments`, which are passed to the tool. Call it last, since every argument after it goes to the tool.

Parameters:

- `arguments`: The arguments of the tool.

### Verbosity

```csharp
public DotNetToolExecuteSettings Verbosity(DotNetVerbosity verbosity)
```

Adds `--verbosity`, which sets how much MSBuild writes.

Parameters:

- `verbosity`: The verbosity.

### Version

```csharp
public DotNetToolExecuteSettings Version(string version)
```

Adds `--version`, the version of the tool package, such as `1.2.3`.

Parameters:

- `version`: The version.
