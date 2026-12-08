---
title: "GitLogger"
description: "Writes the output of git to the log, and logs git's errors and warnings as LogLevel.Error and LogLevel.Warning."
editUrl: false
---

Namespace: `Baun.Tools.Git` · Inherits from [`ToolLogger`](../../baun/toollogger/)

```csharp
public class GitLogger : ToolLogger
```

Writes the output of `git` to the log, and logs git's errors and warnings as [`LogLevel.Error`](../../baun-logging/loglevel/) and [`LogLevel.Warning`](../../baun-logging/loglevel/).

git also writes progress and hints to its standard error, so a line there is only an error when it starts with `fatal:` or `error:`, and only a warning when it starts with `warning:`. Other lines are logged as [`LogLevel.Debug`](../../baun-logging/loglevel/). To change this, override [`GetStandardErrorLevel`](#getstandarderrorlevel) for lines on the standard error, or [`GetLevel`](#getlevel) for any line. Then use your logger with [`Git.Logger`](../../baun-tools-git/git/#logger) or [`ToolSettings<TSelf>.WithLogger`](../../baun/toolsettings-1/#withlogger).

## Constructors

### GitLogger()

```csharp
public GitLogger()
```

## Methods

### GetLevel

```csharp
protected override LogLevel GetLevel(ToolOutputLine line)
```

Returns the level to log `line` with.

Parameters:

- `line`: The line the tool wrote.

### GetStandardErrorLevel

```csharp
protected virtual LogLevel GetStandardErrorLevel(string text)
```

Returns the level of `text`, a line that git wrote to its standard error.

Parameters:

- `text`: The line that git wrote.
