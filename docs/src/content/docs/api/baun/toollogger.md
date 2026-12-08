---
title: "ToolLogger"
description: "Writes the output of a tool to the log, line by line, and picks the level of each line."
editUrl: false
---

Namespace: `Baun`

```csharp
public class ToolLogger
```

Writes the output of a tool to the log, line by line, and picks the level of each line.

The default logger logs each line of the standard output as [`LogLevel.Debug`](../../baun-logging/loglevel/), and each line of the standard error as [`LogLevel.Warning`](../../baun-logging/loglevel/). Derive from it, or from the logger of a tool such as `DotNetLogger`, and override [`GetLevel`](#getlevel) to pick other levels, such as [`LogLevel.Error`](../../baun-logging/loglevel/) for lines with errors, or [`Write`](#write) to skip or change lines. Call the base method for the lines you don't handle.

A tool's standard output and standard error are read at the same time, so [`Write`](#write) can be called from two threads at once, and a logger can be used by several commands. Keep loggers without state, or make them thread-safe.

## Constructors

### ToolLogger()

```csharp
public ToolLogger()
```

## Properties

### Default

```csharp
public static ToolLogger Default { get; }
```

Gets the logger that logs the standard output as [`LogLevel.Debug`](../../baun-logging/loglevel/) and the standard error as [`LogLevel.Warning`](../../baun-logging/loglevel/).

## Methods

### GetLevel

```csharp
protected virtual LogLevel GetLevel(ToolOutputLine line)
```

Returns the level to log `line` with.

Parameters:

- `line`: The line the tool wrote.

### Write

```csharp
protected virtual void Write(ToolOutputLine line)
```

Writes `line` to the log, at the level that [`GetLevel`](#getlevel) returns.

Parameters:

- `line`: The line the tool wrote.

### WriteLine

```csharp
protected static void WriteLine(LogLevel level, string text)
```

Writes `text` to the log as it is, so braces in it don't count as message template properties.

Parameters:

- `level`: The level of the message.
- `text`: The text to write.
