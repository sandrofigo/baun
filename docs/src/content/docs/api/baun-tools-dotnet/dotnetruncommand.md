---
title: "DotNetRunCommand"
description: "A dotnet run command, which DotNet.Run creates."
editUrl: false
---

Namespace: `Baun.Tools.DotNet` · Inherits from [`DotNetMSBuildCommand<DotNetRunCommand>`](../../baun-tools-dotnet/dotnetmsbuildcommand-1/)

```csharp
public sealed class DotNetRunCommand : DotNetMSBuildCommand<DotNetRunCommand>
```

A `dotnet run` command, which [`DotNet.Run`](../../baun-tools-dotnet/dotnet/#run) creates.

## Methods

### ApplicationArguments

```csharp
public DotNetRunCommand ApplicationArguments(params string[] arguments)
```

Adds `--` and `arguments`, which are passed to the app. Call it last, since every argument after it goes to the app.

Parameters:

- `arguments`: The arguments of the app.

### Arch

```csharp
public DotNetRunCommand Arch(string architecture)
```

Adds `--arch`, the target architecture, such as `x64`.

Parameters:

- `architecture`: The target architecture.

### ArtifactsPath

```csharp
public DotNetRunCommand ArtifactsPath(string directory)
```

Adds `--artifacts-path`, the directory to put all output of the project in.

Parameters:

- `directory`: The artifacts directory.

### Configuration

```csharp
public DotNetRunCommand Configuration(string configuration)
```

Adds `--configuration`, such as `Release`.

Parameters:

- `configuration`: The build configuration.

### Device

```csharp
public DotNetRunCommand Device(string device)
```

Adds `--device`, the device to run the app on.

Parameters:

- `device`: The identifier of the device.

### DisableBuildServers

```csharp
public DotNetRunCommand DisableBuildServers()
```

Adds `--disable-build-servers`, so the build doesn't use persistent build servers.

### Environment

```csharp
public DotNetRunCommand Environment(string name, string value)
```

Adds `--environment name=value`, which sets an environment variable of the app.

Parameters:

- `name`: The name of the environment variable.
- `value`: The value of the environment variable.

### File

```csharp
public DotNetRunCommand File(string file)
```

Adds `--file`, the file-based app to run, such as `app.cs`.

Parameters:

- `file`: The path of the file.

### Framework

```csharp
public DotNetRunCommand Framework(string framework)
```

Adds `--framework`, such as `net10.0`.

Parameters:

- `framework`: The target framework.

### Interactive

```csharp
public DotNetRunCommand Interactive()
```

Adds `--interactive`, so the command can wait for user input, such as to authenticate.

### LaunchProfile

```csharp
public DotNetRunCommand LaunchProfile(string launchProfile)
```

Adds `--launch-profile`, the launch profile to run with.

Parameters:

- `launchProfile`: The name of the launch profile.

### ListDevices

```csharp
public DotNetRunCommand ListDevices()
```

Adds `--list-devices`, so the command lists the devices the app can run on instead of running it.

### NoBuild

```csharp
public DotNetRunCommand NoBuild()
```

Adds `--no-build`, so the app runs without building first.

### NoCache

```csharp
public DotNetRunCommand NoCache()
```

Adds `--no-cache`, so the app is always built before it runs, even when it's up to date.

### NoLaunchProfile

```csharp
public DotNetRunCommand NoLaunchProfile()
```

Adds `--no-launch-profile`, so the app runs without a launch profile.

### NoRestore

```csharp
public DotNetRunCommand NoRestore()
```

Adds `--no-restore`, so the command doesn't restore packages first.

### Os

```csharp
public DotNetRunCommand Os(string os)
```

Adds `--os`, the target operating system, such as `linux`.

Parameters:

- `os`: The target operating system.

### Project

```csharp
public DotNetRunCommand Project(string project)
```

Adds `--project`, the project to run, or the directory that contains it.

Parameters:

- `project`: The path of the project or its directory.

### SelfContained

```csharp
public DotNetRunCommand SelfContained(bool selfContained = true)
```

Adds `--self-contained` or `--no-self-contained`, whether to include the .NET runtime with the app.

Parameters:

- `selfContained`: Whether the app is self-contained.
