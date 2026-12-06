---
title: "ToolCommand<TSelf>"
description: "The base of typed commands of a tool, such as DotNet.Pack(...), which add options with methods of their own and still take any argument with Arguments and Secret."
editUrl: false
---

Namespace: `Baun`

```csharp
public abstract class ToolCommand<TSelf>
    where TSelf : ToolCommand<TSelf>
```

The base of typed commands of a tool, such as `DotNet.Pack(...)`, which add options with methods of their own and still take any argument with [`Arguments`](#argumentsstring) and [`Secret`](#secret).

A command doesn't change: each method returns a new command, so one can be the base of others. To add a typed command for a tool, derive from this class with the derived class as `TSelf`, implement [`With`](#with), and add methods that return `Arguments(...)`.

Type parameters:

- `TSelf`: The derived command, which the methods return.

## Constructors

### ToolCommand(ToolCommand)

```csharp
protected ToolCommand(ToolCommand command)
```

Creates a typed command that runs `command`.

Parameters:

- `command`: The command with the arguments so far.

## Properties

### Command

```csharp
public ToolCommand Command { get; }
```

Gets the command with the arguments so far.

## Methods

### AllowFailure

```csharp
public TSelf AllowFailure()
```

Returns a command whose [`ToolCommand.RunAsync`](../../baun/toolcommand/#runasync) and [`ToolCommand.Run`](../../baun/toolcommand/#run) return the result when the tool exits with a code other than 0, instead of throwing a [`ToolException`](../../baun/toolexception/). Use it for tools whose exit code is an answer, such as `git diff --quiet`, which exits with 1 when there are unstaged changes.

### Arguments(IEnumerable\<string>)

```csharp
public TSelf Arguments(IEnumerable<string> arguments)
```

Returns a command with `arguments` added.

Parameters:

- `arguments`: The arguments, each passed as it is, so an argument with spaces doesn't need quotes.

### Arguments(string\[\])

```csharp
public TSelf Arguments(params string[] arguments)
```

Returns a command with `arguments` added.

Parameters:

- `arguments`: The arguments, each passed as it is, so an argument with spaces doesn't need quotes.

### EnvironmentVariable

```csharp
public TSelf EnvironmentVariable(string name, string? value)
```

Returns a command that sets the environment variable `name` for the tool, on top of the variables it inherits. Setting a variable again replaces its value.

Parameters:

- `name`: The name of the variable.
- `value`: The value, or `null` to remove a variable the tool would inherit.

### Logger

```csharp
public TSelf Logger(ToolLogger logger)
```

Returns a command that writes the output of the tool with `logger`.

Parameters:

- `logger`: The logger that picks the level of each line the tool writes.

### Run

```csharp
public ToolResult Run(CancellationToken cancellationToken = default)
```

Runs the tool, and throws if it fails, unless the command was created with [`ToolCommand.AllowFailure`](../../baun/toolcommand/#allowfailure). Like [`ToolCommand.RunAsync`](../../baun/toolcommand/#runasync), but waits for the tool to exit.

Parameters:

- `cancellationToken`: Stops the tool, with the processes it started, when it's canceled.

Returns: What the tool wrote, as it wrote it, so including secrets, with its exit code.

Exceptions:

- [`ToolException`](../../baun/toolexception/): The tool exited with a code other than 0, and the command wasn't created with [`ToolCommand.AllowFailure`](../../baun/toolcommand/#allowfailure).

### RunAsync

```csharp
public Task<ToolResult> RunAsync(CancellationToken cancellationToken = default)
```

Runs the tool, and throws if it fails, unless the command was created with [`ToolCommand.AllowFailure`](../../baun/toolcommand/#allowfailure).

Parameters:

- `cancellationToken`: Stops the tool, with the processes it started, when it's canceled.

Returns: What the tool wrote, as it wrote it, so including secrets, with its exit code.

Exceptions:

- [`ToolException`](../../baun/toolexception/): The tool exited with a code other than 0, and the command wasn't created with [`ToolCommand.AllowFailure`](../../baun/toolcommand/#allowfailure).

### Secret

```csharp
public TSelf Secret(string value)
```

Returns a command with the secret `value`, such as an API key, added as an argument. It's passed as it is, but logged as `***`, also in the output of the tool.

Parameters:

- `value`: The secret.

### SecretEnvironmentVariable

```csharp
public TSelf SecretEnvironmentVariable(string name, string value)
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

### With

```csharp
protected abstract TSelf With(ToolCommand command)
```

Returns a typed command of the same type that runs `command`.

Parameters:

- `command`: The command with the arguments so far.

### WorkingDirectory

```csharp
public TSelf WorkingDirectory(AbsolutePath? directory)
```

Returns a command that runs in `directory`.

Parameters:

- `directory`: The directory to run the tool in, or `null` for the current one.
