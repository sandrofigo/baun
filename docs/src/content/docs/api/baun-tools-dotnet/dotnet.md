---
title: "DotNet"
description: "Runs dotnet, with typed commands such as Build, Test and Pack, and writes its output with Logger, which logs errors and warnings of MSBuild as such."
editUrl: false
---

Namespace: `Baun.Tools.DotNet`

```csharp
public static class DotNet
```

Runs `dotnet`, with typed commands such as [`Build`](#build), [`Test`](#test) and [`Pack`](#pack), and writes its output with [`Logger`](#logger), which logs errors and warnings of MSBuild as such.

Each typed command adds options with methods of its own, such as `Configuration("Release")`, and still takes any argument with `Arguments` and `Secret`. Run it with `RunAsync`, or with `Run`, which waits for `dotnet` to exit:

```csharp
await DotNet.Pack(Solution).Configuration("Release").Output(ArtifactsDirectory).Version("1.2.3").RunAsync();
```

For other commands, use [`Command`](#command), [`RunAsync`](#runasyncstring) or [`Run`](#runstring).

## Properties

### Logger

```csharp
public static ToolLogger Logger { get; set; }
```

Gets or sets the logger of the commands created from now on. Defaults to a [`DotNetLogger`](../../baun-tools-dotnet/dotnetlogger/). Set it to a class derived from [`DotNetLogger`](../../baun-tools-dotnet/dotnetlogger/) to change how the output of all `dotnet` commands is logged, or use `Logger(...)` of a command to change it for that command only.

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

Returns a command that runs `dotnet` with `arguments`, to add more arguments to and run with [`ToolCommand.RunAsync`](../../baun/toolcommand/#runasync).

Parameters:

- `arguments`: The arguments, each passed as it is, so an argument with spaces doesn't need quotes.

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

### Run(IEnumerable\<string>, AbsolutePath?, CancellationToken)

```csharp
public static ToolResult Run(IEnumerable<string> arguments, AbsolutePath? workingDirectory = null, CancellationToken cancellationToken = default)
```

Runs `dotnet` with `arguments`, and throws if it fails. Like [`RunAsync`](#runasyncienumerablestring-absolutepath-cancellationtoken), but waits for `dotnet` to exit.

Parameters:

- `arguments`: The arguments, each passed as it is, so an argument with spaces doesn't need quotes.
- `workingDirectory`: The directory to run in, or `null` for the current one.
- `cancellationToken`: Stops `dotnet`, with the processes it started, when it's canceled.

Returns: What `dotnet` wrote.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0.

### Run(string\[\])

```csharp
public static ToolResult Run(params string[] arguments)
```

Runs `dotnet` with `arguments` in the current directory, and throws if it fails. Like [`RunAsync`](#runasyncstring), but waits for `dotnet` to exit.

Parameters:

- `arguments`: The arguments, each passed as it is, so an argument with spaces doesn't need quotes.

Returns: What `dotnet` wrote.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0.

### RunAsync(IEnumerable\<string>, AbsolutePath?, CancellationToken)

```csharp
public static Task<ToolResult> RunAsync(IEnumerable<string> arguments, AbsolutePath? workingDirectory = null, CancellationToken cancellationToken = default)
```

Runs `dotnet` with `arguments`, and throws if it fails.

Parameters:

- `arguments`: The arguments, each passed as it is, so an argument with spaces doesn't need quotes.
- `workingDirectory`: The directory to run in, or `null` for the current one.
- `cancellationToken`: Stops `dotnet`, with the processes it started, when it's canceled.

Returns: What `dotnet` wrote.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0.

### RunAsync(string\[\])

```csharp
public static Task<ToolResult> RunAsync(params string[] arguments)
```

Runs `dotnet` with `arguments` in the current directory, and throws if it fails.

Parameters:

- `arguments`: The arguments, each passed as it is, so an argument with spaces doesn't need quotes.

Returns: What `dotnet` wrote.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0.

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
