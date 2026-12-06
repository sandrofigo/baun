---
title: "ToolCommand"
description: "A command-line tool with its arguments, which Tool.Command creates."
editUrl: false
---

Namespace: `Baun`

```csharp
public sealed class ToolCommand
```

A command-line tool with its arguments, which [`Tool.Command`](../../baun/tool/#command) creates.

A command doesn't change: each method returns a new command, so one can be the base of others. [`ToString`](#tostring) returns the command as it's logged, with secrets as `***`.

## Properties

### FileName

```csharp
public string FileName { get; }
```

Gets the tool to run, such as `dotnet`.

## Methods

### AllowFailure

```csharp
public ToolCommand AllowFailure()
```

Returns a command whose [`RunAsync`](#runasync) and [`Run`](#run) return the result when the tool exits with a code other than 0, instead of throwing a [`ToolException`](../../baun/toolexception/). Use it for tools whose exit code is an answer, such as `git diff --quiet`, which exits with 1 when there are unstaged changes.

### Arguments(IEnumerable\<string>)

```csharp
public ToolCommand Arguments(IEnumerable<string> arguments)
```

Returns a command with `arguments` added.

Parameters:

- `arguments`: The arguments, each passed as it is, so an argument with spaces doesn't need quotes.

### Arguments(string\[\])

```csharp
public ToolCommand Arguments(params string[] arguments)
```

Returns a command with `arguments` added.

Parameters:

- `arguments`: The arguments, each passed as it is, so an argument with spaces doesn't need quotes.

### EnvironmentVariable

```csharp
public ToolCommand EnvironmentVariable(string name, string? value)
```

Returns a command that sets the environment variable `name` for the tool, on top of the variables it inherits. Setting a variable again replaces its value.

Parameters:

- `name`: The name of the variable.
- `value`: The value, or `null` to remove a variable the tool would inherit.

### Logger

```csharp
public ToolCommand Logger(ToolLogger logger)
```

Returns a command that writes the output of the tool with `logger`.

Parameters:

- `logger`: The logger that picks the level of each line the tool writes.

### Run

```csharp
public ToolResult Run(CancellationToken cancellationToken = default)
```

Runs the tool, and throws if it fails, unless the command was created with [`AllowFailure`](#allowfailure). Like [`RunAsync`](#runasync), but waits for the tool to exit.

Parameters:

- `cancellationToken`: Stops the tool, with the processes it started, when it's canceled.

Returns: What the tool wrote, as it wrote it, so including secrets, with its exit code.

Exceptions:

- [`ToolException`](../../baun/toolexception/): The tool exited with a code other than 0, and the command wasn't created with [`AllowFailure`](#allowfailure).
- `InvalidOperationException`: The tool couldn't be started, for example because it isn't installed or the working directory doesn't exist.

### RunAsync

```csharp
public Task<ToolResult> RunAsync(CancellationToken cancellationToken = default)
```

Runs the tool, and throws if it fails, unless the command was created with [`AllowFailure`](#allowfailure).

Parameters:

- `cancellationToken`: Stops the tool, with the processes it started, when it's canceled.

Returns: What the tool wrote, as it wrote it, so including secrets, with its exit code.

Exceptions:

- [`ToolException`](../../baun/toolexception/): The tool exited with a code other than 0, and the command wasn't created with [`AllowFailure`](#allowfailure).
- `InvalidOperationException`: The tool couldn't be started, for example because it isn't installed or the working directory doesn't exist.

### Secret

```csharp
public ToolCommand Secret(string value)
```

Returns a command with the secret `value`, such as an API key, added as an argument. It's passed as it is, but logged as `***`, also in the output of the tool.

Parameters:

- `value`: The secret.

### SecretEnvironmentVariable

```csharp
public ToolCommand SecretEnvironmentVariable(string name, string value)
```

Returns a command that sets the environment variable `name` for the tool to the secret `value`, such as an API key. It's passed as it is, but logged as `***` in the output of the tool. Setting a variable again replaces its value.

Parameters:

- `name`: The name of the variable.
- `value`: The secret.

### ToString

```csharp
public override string ToString()
```

Returns the command as it's logged, with secrets as `***` and arguments with spaces in quotes.

### WorkingDirectory

```csharp
public ToolCommand WorkingDirectory(AbsolutePath? directory)
```

Returns a command that runs in `directory`.

Parameters:

- `directory`: The directory to run the tool in, or `null` for the current one.
