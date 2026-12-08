---
title: "DotNetLogger"
description: "Writes the output of dotnet to the log, and logs MSBuild and NuGet errors and warnings as LogLevel.Error and LogLevel.Warning."
editUrl: false
---

Namespace: `Baun.Tools.DotNet` · Inherits from [`ToolLogger`](../../baun/toollogger/)

```csharp
public class DotNetLogger : ToolLogger
```

Writes the output of `dotnet` to the log, and logs MSBuild and NuGet errors and warnings as [`LogLevel.Error`](../../baun-logging/loglevel/) and [`LogLevel.Warning`](../../baun-logging/loglevel/).

A line is an error or a warning when it has an MSBuild diagnostic, such as `Program.cs(3,1): error CS1002: ; expected` or `warning NETSDK1138: ...`, or when it starts with `error:`, `warning:` or `warn :`, as NuGet writes them. Other lines are logged the same way as [`ToolLogger.Default`](../../baun/toollogger/#default) logs them. To change this, override [`GetDiagnosticLevel`](#getdiagnosticlevel) to detect other diagnostics, or [`GetLevel`](#getlevel) to pick the level of any line. Then use your logger with [`DotNet.Logger`](../../baun-tools-dotnet/dotnet/#logger) or [`ToolSettings<TSelf>.WithLogger`](../../baun/toolsettings-1/#withlogger).

## Constructors

### DotNetLogger()

```csharp
public DotNetLogger()
```

## Methods

### GetDiagnosticLevel

```csharp
protected virtual LogLevel? GetDiagnosticLevel(string text)
```

Returns [`LogLevel.Error`](../../baun-logging/loglevel/) or [`LogLevel.Warning`](../../baun-logging/loglevel/) if `text` is an error or a warning, or `null` if it's neither.

Parameters:

- `text`: The line that `dotnet` wrote.

### GetLevel

```csharp
protected override LogLevel GetLevel(ToolOutputLine line)
```

Returns the level to log `line` with.

Parameters:

- `line`: The line the tool wrote.
