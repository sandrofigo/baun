---
title: "Tool"
description: "Runs command-line tools, such as dotnet or git, and writes their output to the log."
editUrl: false
---

Namespace: `Baun`

```csharp
public static class Tool
```

Runs command-line tools, such as `dotnet` or `git`, and writes their output to the log.

Each run first logs the command as [`LogLevel.Information`](../../baun-logging/loglevel/), such as `› dotnet test`. Arguments added with [`ToolCommand.Secret`](../../baun/toolcommand/#secret) are logged as `***`, also where the tool writes them.

Each line the tool writes goes to a [`ToolLogger`](../../baun/toollogger/), which picks its level. The default one, [`Logger`](#logger), logs each line of the standard output as [`LogLevel.Debug`](../../baun-logging/loglevel/), and each line of the standard error as [`LogLevel.Warning`](../../baun-logging/loglevel/), since many tools write progress there. The lines are logged as they are, so braces in them don't count as message template properties.

## Properties

### Logger

```csharp
public static ToolLogger Logger { get; set; }
```

Gets or sets the logger of the commands [`Command`](#command) creates from now on. Defaults to [`ToolLogger.Default`](../../baun/toollogger/#default).

## Methods

### Command

```csharp
public static ToolCommand Command(string fileName)
```

Returns a command that runs `fileName`, to add arguments to and run with [`ToolCommand.RunAsync`](../../baun/toolcommand/#runasync).

Parameters:

- `fileName`: The tool to run, such as `dotnet`. It's searched in the `PATH`.

### Run(string, IEnumerable\<string>, AbsolutePath?, CancellationToken)

```csharp
public static ToolResult Run(string fileName, IEnumerable<string> arguments, AbsolutePath? workingDirectory = null, CancellationToken cancellationToken = default)
```

Runs `fileName` with `arguments`, and throws if it fails. Like [`RunAsync`](#runasyncstring-ienumerablestring-absolutepath-cancellationtoken), but waits for the tool to exit.

Parameters:

- `fileName`: The tool to run, such as `dotnet`. It's searched in the `PATH`.
- `arguments`: The arguments, each passed as it is, so an argument with spaces doesn't need quotes.
- `workingDirectory`: The directory to run the tool in, or `null` for the current one.
- `cancellationToken`: Stops the tool, with the processes it started, when it's canceled.

Returns: What the tool wrote.

Exceptions:

- [`ToolException`](../../baun/toolexception/): The tool exited with a code other than 0.

### Run(string, string\[\])

```csharp
public static ToolResult Run(string fileName, params string[] arguments)
```

Runs `fileName` with `arguments` in the current directory, and throws if it fails. Like [`RunAsync`](#runasyncstring-string), but waits for the tool to exit.

Parameters:

- `fileName`: The tool to run, such as `dotnet`. It's searched in the `PATH`.
- `arguments`: The arguments, each passed as it is, so an argument with spaces doesn't need quotes.

Returns: What the tool wrote.

Exceptions:

- [`ToolException`](../../baun/toolexception/): The tool exited with a code other than 0.

### RunAsync(string, IEnumerable\<string>, AbsolutePath?, CancellationToken)

```csharp
public static Task<ToolResult> RunAsync(string fileName, IEnumerable<string> arguments, AbsolutePath? workingDirectory = null, CancellationToken cancellationToken = default)
```

Runs `fileName` with `arguments`, and throws if it fails.

Parameters:

- `fileName`: The tool to run, such as `dotnet`. It's searched in the `PATH`.
- `arguments`: The arguments, each passed as it is, so an argument with spaces doesn't need quotes.
- `workingDirectory`: The directory to run the tool in, or `null` for the current one.
- `cancellationToken`: Stops the tool, with the processes it started, when it's canceled.

Returns: What the tool wrote.

Exceptions:

- [`ToolException`](../../baun/toolexception/): The tool exited with a code other than 0.

### RunAsync(string, string\[\])

```csharp
public static Task<ToolResult> RunAsync(string fileName, params string[] arguments)
```

Runs `fileName` with `arguments` in the current directory, and throws if it fails.

Parameters:

- `fileName`: The tool to run, such as `dotnet`. It's searched in the `PATH`.
- `arguments`: The arguments, each passed as it is, so an argument with spaces doesn't need quotes.

Returns: What the tool wrote.

Exceptions:

- [`ToolException`](../../baun/toolexception/): The tool exited with a code other than 0.
