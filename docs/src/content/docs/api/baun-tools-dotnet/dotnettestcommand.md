---
title: "DotNetTestCommand"
description: "A dotnet test command, which DotNet.Test creates."
editUrl: false
---

Namespace: `Baun.Tools.DotNet` · Inherits from [`DotNetMSBuildCommand<DotNetTestCommand>`](../../baun-tools-dotnet/dotnetmsbuildcommand-1/)

```csharp
public sealed class DotNetTestCommand : DotNetMSBuildCommand<DotNetTestCommand>
```

A `dotnet test` command, which [`DotNet.Test`](../../baun-tools-dotnet/dotnet/#test) creates.

## Methods

### Configuration

```csharp
public DotNetTestCommand Configuration(string configuration)
```

Adds `--configuration`, such as `Release`.

Parameters:

- `configuration`: The build configuration.

### Framework

```csharp
public DotNetTestCommand Framework(string framework)
```

Adds `--framework`, such as `net10.0`.

Parameters:

- `framework`: The target framework.

### NoBuild

```csharp
public DotNetTestCommand NoBuild()
```

Adds `--no-build`, so the tests run without building first.

### NoRestore

```csharp
public DotNetTestCommand NoRestore()
```

Adds `--no-restore`, so the command doesn't restore packages first.

### Project

```csharp
public DotNetTestCommand Project(string project)
```

Adds `--project`, the project to test with Microsoft.Testing.Platform.

Parameters:

- `project`: The path of the project.

### Solution

```csharp
public DotNetTestCommand Solution(string solution)
```

Adds `--solution`, the solution to test with Microsoft.Testing.Platform.

Parameters:

- `solution`: The path of the solution.
