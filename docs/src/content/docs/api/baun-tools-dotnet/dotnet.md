---
title: "DotNet"
description: "Runs dotnet through typed commands such as Build, Test and Pack."
editUrl: false
---

Namespace: `Baun.Tools.DotNet`

```csharp
public static class DotNet
```

Runs `dotnet` through typed commands such as [`Build`](#build), [`Test`](#test) and [`Pack`](#pack). The output is written with [`Logger`](#logger), which logs MSBuild errors and warnings as errors and warnings.

Each typed command has its own methods for options, such as `Configuration("Release")`, and still accepts any argument through `Arguments` and `Secret`. Run it with `RunAsync`, or with `Run` to wait for `dotnet` to exit:

```csharp
await DotNet.Pack(Solution).Configuration("Release").Output(ArtifactsDirectory).Version("1.2.3").RunAsync();
```

For other commands, use [`Command`](#command).

## Properties

### Logger

```csharp
public static ToolLogger Logger { get; set; }
```

Gets or sets the logger that commands created afterwards use. Defaults to a [`DotNetLogger`](../../baun-tools-dotnet/dotnetlogger/). Set it to a class derived from [`DotNetLogger`](../../baun-tools-dotnet/dotnetlogger/) to change how the output of all `dotnet` commands is logged, or call `Logger(...)` on a command to change it for that command only.

## Methods

### Build

```csharp
public static DotNetBuildCommand Build(string? target = null)
```

Returns a `dotnet build` command.

Parameters:

- `target`: The project or solution to build, or `null` for the one in the working directory.

### Clean

```csharp
public static DotNetCleanCommand Clean(string? target = null)
```

Returns a `dotnet clean` command.

Parameters:

- `target`: The project or solution to clean, or `null` for the one in the working directory.

### Command

```csharp
public static ToolCommand Command(params string[] arguments)
```

Returns a command that runs `dotnet` with `arguments`. Add more arguments with [`ToolCommand.Arguments`](../../baun/toolcommand/#argumentsstring) if needed, then run it with [`ToolCommand.RunAsync`](../../baun/toolcommand/#runasync).

Parameters:

- `arguments`: The arguments. An argument with spaces doesn't need quotes.

### NuGetPush

```csharp
public static DotNetNuGetPushCommand NuGetPush(string package)
```

Returns a `dotnet nuget push` command.

Parameters:

- `package`: The package to push, or a pattern such as `artifacts/*.nupkg`.

### Pack

```csharp
public static DotNetPackCommand Pack(string? target = null)
```

Returns a `dotnet pack` command.

Parameters:

- `target`: The project or solution to pack, or `null` for the one in the working directory.

### Publish

```csharp
public static DotNetPublishCommand Publish(string? target = null)
```

Returns a `dotnet publish` command.

Parameters:

- `target`: The project or solution to publish, or `null` for the one in the working directory.

### Restore

```csharp
public static DotNetRestoreCommand Restore(string? target = null)
```

Returns a `dotnet restore` command.

Parameters:

- `target`: The project or solution to restore, or `null` for the one in the working directory.

### Run

```csharp
public static DotNetRunCommand Run(string? project = null)
```

Returns a `dotnet run` command. Pass arguments to the app with [`DotNetRunCommand.ApplicationArguments`](../../baun-tools-dotnet/dotnetruncommand/#applicationarguments).

Parameters:

- `project`: The project to run, or `null` for the one in the working directory.

### Test

```csharp
public static DotNetTestCommand Test(string? target = null)
```

Returns a `dotnet test` command.

Parameters:

- `target`: The project or solution to test, or `null` for the one in the working directory. With Microsoft.Testing.Platform, leave it out and use [`DotNetTestCommand.Solution`](../../baun-tools-dotnet/dotnettestcommand/#solution) or [`DotNetTestCommand.Project`](../../baun-tools-dotnet/dotnettestcommand/#project) instead.

## Fields

### FileName

```csharp
public const string FileName = "dotnet";
```

The file name of the tool, `dotnet`.
