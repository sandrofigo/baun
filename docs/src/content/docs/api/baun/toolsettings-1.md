---
title: "ToolSettings<TSelf>"
description: "The base class of the settings of a tool's commands, such as DotNetPackSettings."
editUrl: false
---

Namespace: `Baun`

```csharp
public abstract class ToolSettings<TSelf>
    where TSelf : ToolSettings<TSelf>
```

The base class of the settings of a tool's commands, such as `DotNetPackSettings`. Methods that start with `With` are Baun's, such as [`WithArguments`](#withargumentsstring) and [`WithAllowFailure`](#withallowfailure); every other method of a derived class adds an argument of the tool, so it can be named after any verb or option.

Settings are immutable: each method returns a copy, so one settings object can serve as the base of others. The arguments are added in the order of the calls, typed methods and [`WithArguments`](#withargumentsstring) alike. [`ToString`](#tostring) returns the command as it's logged, with secrets as `***`. To add typed settings for a tool, derive from this class with the derived class as `TSelf`, and add methods that return `WithArguments(...)`.

Type parameters:

- `TSelf`: The derived settings, which the methods return.

## Constructors

### ToolSettings(string, string\[\])

```csharp
protected ToolSettings(string fileName, params string[] arguments)
```

Creates settings that run `fileName` with `arguments`.

Parameters:

- `fileName`: The tool to run, such as `dotnet`. It's searched in the `PATH`.
- `arguments`: The first arguments, such as the command of the tool.

## Methods

### ToString

```csharp
public override string ToString()
```

Returns the command as it's logged, with secrets as `***` and arguments with spaces in quotes.

### WithAllowFailure

```csharp
public TSelf WithAllowFailure()
```

Returns settings that return the result when the tool exits with a code other than 0, instead of throwing a [`ToolException`](../../baun/toolexception/). Use it for tools whose exit code is an answer, such as `git diff --quiet`, which exits with 1 when there are unstaged changes.

### WithArguments(IEnumerable\<string>)

```csharp
public TSelf WithArguments(IEnumerable<string> arguments)
```

Returns settings with `arguments` added, such as options without a method of their own.

Parameters:

- `arguments`: The arguments. An argument with spaces doesn't need quotes.

### WithArguments(string\[\])

```csharp
public TSelf WithArguments(params string[] arguments)
```

Returns settings with `arguments` added, such as options without a method of their own.

Parameters:

- `arguments`: The arguments. An argument with spaces doesn't need quotes.

### WithEnvironmentVariable

```csharp
public TSelf WithEnvironmentVariable(string name, string? value)
```

Returns settings that set the environment variable `name` for the tool, on top of the variables it inherits. Setting a variable again replaces its value.

Parameters:

- `name`: The name of the variable.
- `value`: The value, or `null` to remove a variable the tool would inherit.

### WithLogger

```csharp
public TSelf WithLogger(ToolLogger logger)
```

Returns settings that write the output of the tool with `logger` instead of the tool's logger.

Parameters:

- `logger`: The logger that picks the level of each line the tool writes.

### WithSecret

```csharp
public TSelf WithSecret(string value)
```

Returns settings with the secret `value`, such as an API key, added as an argument. The value is passed to the tool unchanged, but logged as `***`, including in the tool's output.

Parameters:

- `value`: The secret.

### WithSecretEnvironmentVariable

```csharp
public TSelf WithSecretEnvironmentVariable(string name, string value)
```

Returns settings that set the environment variable `name` for the tool to the secret `value`, such as an API key. The value is passed to the tool unchanged, but logged as `***` in the tool's output. Setting a variable again replaces its value.

Parameters:

- `name`: The name of the variable.
- `value`: The secret.

### WithWorkingDirectory

```csharp
public TSelf WithWorkingDirectory(AbsolutePath? directory)
```

Returns settings that run the tool in `directory`.

Parameters:

- `directory`: The directory to run the tool in, or `null` for the current one.
