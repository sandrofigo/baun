---
title: "BaunBuild"
description: "Runs baun builds."
editUrl: false
---

Namespace: `Baun`

```csharp
public static class BaunBuild
```

Runs baun builds.

A build usually doesn't call this itself. When a build has no top-level statements and no `Main` method, the baun source generator adds an entry point that calls [`RunAsync`](#runasynctbuild) for its build class. Call it yourself to run code before or after the build:

```csharp
Log.Information("Starting");
await BaunBuild.RunAsync<Build>();
```

## Properties

### RootDirectory

```csharp
public static AbsolutePath RootDirectory { get; }
```

Gets the root directory of the repository: the nearest folder, from the current directory up through its parents, that contains a `.baun` folder. Without one, it's the current directory.

It's found once, the first time it's used, so changing the current directory later doesn't change it. Build classes also get a `RootDirectory` property from the baun source generator that returns this value.

### TempDirectory

```csharp
public static AbsolutePath TempDirectory { get; }
```

Gets baun's temp directory: `.baun/temp` in the [`RootDirectory`](#rootdirectory), which `baun init` adds to `.baun/.gitignore`. Without a `.baun` folder, it's a `baun` folder in the system's temp directory. The directory is created if it doesn't exist.

Use it for files a build only needs while it runs, such as downloads or generated settings. baun doesn't delete what's in it, so the files stay available to look at after a run. Build classes also get a `TempDirectory` property from the baun source generator that returns this value.

## Methods

### CreateTempDirectory

```csharp
public static AbsolutePath CreateTempDirectory(string? prefix = null)
```

Creates an empty directory with a unique name in [`TempDirectory`](#tempdirectory), like `Directory.CreateTempSubdirectory`.

baun doesn't delete the directory. Delete it yourself when you no longer need it.

Parameters:

- `prefix`: The start of the name of the directory, such as `download-`.

Returns: The path of the directory.

Exceptions:

- `ArgumentException`: `prefix` contains a directory separator or an invalid character.

### CreateTempFile

```csharp
public static AbsolutePath CreateTempFile(string? extension = null)
```

Creates an empty file with a unique name in [`TempDirectory`](#tempdirectory), like `Path.GetTempFileName`.

baun doesn't delete the file. Delete it yourself when you no longer need it.

Parameters:

- `extension`: The extension of the file, such as `.json` or `json`. Defaults to `.tmp`.

Returns: The path of the file.

Exceptions:

- `ArgumentException`: `extension` contains a directory separator or an invalid character.

### RunAsync\<TBuild>

```csharp
public static Task RunAsync<TBuild>()
    where TBuild : IBaunBuild, new()
```

Runs the steps named on the command line, or the step marked with [`EntryAttribute`](../../baun/entryattribute/) if none are named.

The command-line arguments are read from `Environment.GetCommandLineArgs`. If the build fails, `Environment.ExitCode` is set to a non-zero value.

Ctrl+C or `SIGTERM` cancels the build: the running step gets a canceled token, and no further step runs. Pressing Ctrl+C again stops the process at once.

Type parameters:

- `TBuild`: The build class. It must be `partial` so baun can complete it.
