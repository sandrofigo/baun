---
title: "DotNetMSBuildSettings<TSelf>"
description: "The base class of the settings of dotnet commands that run MSBuild, such as dotnet build."
editUrl: false
---

Namespace: `Baun.Tools.DotNet` · Inherits from [`ToolSettings<TSelf>`](../../baun/toolsettings-1/)

```csharp
public abstract class DotNetMSBuildSettings<TSelf> : ToolSettings<TSelf>
    where TSelf : DotNetMSBuildSettings<TSelf>
```

The base class of the settings of `dotnet` commands that run MSBuild, such as `dotnet build`. It has the options these commands share.

It only has options that every `dotnet` command running MSBuild accepts, including `dotnet restore` and `dotnet clean`. Options that only some commands have, such as `--configuration`, belong on those commands.

Type parameters:

- `TSelf`: The derived settings, which the methods return.

## Constructors

### DotNetMSBuildSettings(string\[\])

```csharp
protected DotNetMSBuildSettings(params string[] arguments)
```

Creates settings that run `dotnet` with `arguments`.

Parameters:

- `arguments`: The command, such as `build`.

## Methods

### AssemblyVersion

```csharp
public TSelf AssemblyVersion(string assemblyVersion)
```

Sets the version of the assemblies with `-p:AssemblyVersion=...`, such as `1.0.0.0`.

Parameters:

- `assemblyVersion`: The assembly version.

### ContinuousIntegrationBuild

```csharp
public TSelf ContinuousIntegrationBuild(bool continuousIntegrationBuild = true)
```

Sets the MSBuild property `ContinuousIntegrationBuild`, which makes the build deterministic, such as for a release.

Parameters:

- `continuousIntegrationBuild`: Whether the build runs in continuous integration.

### Copyright

```csharp
public TSelf Copyright(string copyright)
```

Sets the copyright of the assemblies and packages with `-p:Copyright=...`.

Parameters:

- `copyright`: The copyright notice.

### Deterministic

```csharp
public TSelf Deterministic(bool deterministic = true)
```

Sets the MSBuild property `Deterministic`, so the compiler produces the same assemblies from the same inputs.

Parameters:

- `deterministic`: Whether the build is deterministic.

### FileVersion

```csharp
public TSelf FileVersion(string fileVersion)
```

Sets the file version of the assemblies with `-p:FileVersion=...`, such as `1.2.3.4`.

Parameters:

- `fileVersion`: The file version.

### InformationalVersion

```csharp
public TSelf InformationalVersion(string informationalVersion)
```

Sets the informational version of the assemblies with `-p:InformationalVersion=...`, such as `1.2.3+abc1234`.

Parameters:

- `informationalVersion`: The informational version.

### Property

```csharp
public TSelf Property(string name, string value)
```

Sets the MSBuild property `name` with `-p:name=value`.

Parameters:

- `name`: The name of the property, such as `DebugType`.
- `value`: The value of the property.

### Runtime

```csharp
public TSelf Runtime(string runtime)
```

Adds `--runtime`, such as `linux-x64`.

Parameters:

- `runtime`: The runtime identifier.

### Verbosity

```csharp
public TSelf Verbosity(DotNetVerbosity verbosity)
```

Adds `--verbosity`, which sets how much MSBuild writes.

Parameters:

- `verbosity`: The verbosity.

### Version

```csharp
public TSelf Version(string version)
```

Sets the version of the assemblies and packages with `-p:Version=...`, such as `1.2.3`.

Parameters:

- `version`: The version.
