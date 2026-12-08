---
title: "DotNetRunSettings"
description: "The settings of dotnet run, run by DotNet.Run."
editUrl: false
---

Namespace: `Baun.Tools.DotNet` · Inherits from [`DotNetMSBuildSettings<DotNetRunSettings>`](../../baun-tools-dotnet/dotnetmsbuildsettings-1/)

```csharp
public sealed class DotNetRunSettings : DotNetMSBuildSettings<DotNetRunSettings>
```

The settings of `dotnet run`, run by [`DotNet.Run`](../../baun-tools-dotnet/dotnet/#rundotnetrunsettings-cancellationtoken).

## Constructors

### DotNetRunSettings()

```csharp
public DotNetRunSettings()
```

Creates settings of `dotnet run`.

## Methods

### ApplicationArguments

```csharp
public DotNetRunSettings ApplicationArguments(params string[] arguments)
```

Adds `--` and `arguments`, which are passed to the app. Call it last, since every argument after it goes to the app.

Parameters:

- `arguments`: The arguments of the app.

### Arch

```csharp
public DotNetRunSettings Arch(string architecture)
```

Adds `--arch`, the target architecture, such as `x64`.

Parameters:

- `architecture`: The target architecture.

### ArtifactsPath

```csharp
public DotNetRunSettings ArtifactsPath(string directory)
```

Adds `--artifacts-path`, the directory to put all output of the project in.

Parameters:

- `directory`: The artifacts directory.

### Configuration

```csharp
public DotNetRunSettings Configuration(string configuration)
```

Adds `--configuration`, such as `Release`.

Parameters:

- `configuration`: The build configuration.

### Device

```csharp
public DotNetRunSettings Device(string device)
```

Adds `--device`, the device to run the app on.

Parameters:

- `device`: The identifier of the device.

### DisableBuildServers

```csharp
public DotNetRunSettings DisableBuildServers()
```

Adds `--disable-build-servers`, so the build doesn't use persistent build servers.

### Environment

```csharp
public DotNetRunSettings Environment(string name, string value)
```

Adds `--environment name=value`, which sets an environment variable of the app.

Parameters:

- `name`: The name of the environment variable.
- `value`: The value of the environment variable.

### File

```csharp
public DotNetRunSettings File(string file)
```

Adds `--file`, the file-based app to run, such as `app.cs`.

Parameters:

- `file`: The path of the file.

### Framework

```csharp
public DotNetRunSettings Framework(string framework)
```

Adds `--framework`, such as `net10.0`.

Parameters:

- `framework`: The target framework.

### Interactive

```csharp
public DotNetRunSettings Interactive()
```

Adds `--interactive`, so the command can wait for user input, such as to authenticate.

### LaunchProfile

```csharp
public DotNetRunSettings LaunchProfile(string launchProfile)
```

Adds `--launch-profile`, the launch profile to run with.

Parameters:

- `launchProfile`: The name of the launch profile.

### ListDevices

```csharp
public DotNetRunSettings ListDevices()
```

Adds `--list-devices`, so the command lists the devices the app can run on instead of running it.

### NoBuild

```csharp
public DotNetRunSettings NoBuild()
```

Adds `--no-build`, so the app runs without building first.

### NoCache

```csharp
public DotNetRunSettings NoCache()
```

Adds `--no-cache`, so the app is always built before it runs, even when it's up to date.

### NoLaunchProfile

```csharp
public DotNetRunSettings NoLaunchProfile()
```

Adds `--no-launch-profile`, so the app runs without a launch profile.

### NoRestore

```csharp
public DotNetRunSettings NoRestore()
```

Adds `--no-restore`, so the command doesn't restore packages first.

### Os

```csharp
public DotNetRunSettings Os(string os)
```

Adds `--os`, the target operating system, such as `linux`.

Parameters:

- `os`: The target operating system.

### Project

```csharp
public DotNetRunSettings Project(string project)
```

Adds `--project`, the project to run, or the directory that contains it.

Parameters:

- `project`: The path of the project or its directory.

### SelfContained

```csharp
public DotNetRunSettings SelfContained(bool selfContained = true)
```

Adds `--self-contained` or `--no-self-contained`: whether to include the .NET runtime with the app.

Parameters:

- `selfContained`: Whether the app is self-contained.
