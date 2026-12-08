---
title: "LoggingConfiguration"
description: "How a build writes log messages and step headings."
editUrl: false
---

Namespace: `Baun.Logging`

```csharp
public sealed class LoggingConfiguration
```

How a build writes log messages and step headings. Change it with [`BaunConfiguration.Logging`](../../baun/baunconfiguration/#logging).

## Constructors

### LoggingConfiguration()

```csharp
public LoggingConfiguration()
```

## Methods

### MinimumLevel

```csharp
public LoggingConfiguration MinimumLevel(LogLevel level)
```

Sets the lowest level that is written when neither `--verbosity` nor `BAUN_VERBOSITY` sets one. Defaults to [`LogLevel.Debug`](../../baun-logging/loglevel/).

Parameters:

- `level`: The lowest level to write.

Returns: This configuration, to chain further calls.

### OutputTemplate

```csharp
public LoggingConfiguration OutputTemplate(string template)
```

Sets the template of each log line. Defaults to [`DefaultOutputTemplate`](#defaultoutputtemplate).

The template is plain text with values in braces: `{Timestamp}` with a format such as `{Timestamp:HH:mm:ss}`, `{Level}` with the format `u3`, `w3`, `u` or `w` for three letters or the whole name in upper or lower case, `{Message}`, and any other property of the message, such as one a Serilog enricher adds. Use `{{` and `}}` for literal braces.

Parameters:

- `template`: The template, which must contain `{Message}`.

Returns: This configuration, to chain further calls.

Exceptions:

- `ArgumentException`: The template has no `{Message}`, or a format baun can't write.

### ResultLine

```csharp
public LoggingConfiguration ResultLine(Action<BuildSummaryContext> resultLine)
```

Sets how the last line of a run, after the summary, is written. Defaults to [`Summaries.ResultLine`](../../baun-logging/summaries/#resultline).

If it throws, the error is logged and [`Summaries.ResultLine`](../../baun-logging/summaries/#resultline) is written instead. The result of the build doesn't change.

Parameters:

- `resultLine`: Writes the result line, or does nothing to leave it out.

Returns: This configuration, to chain further calls.

### Serilog

```csharp
public LoggingConfiguration Serilog(Action<LoggerConfiguration> configure)
```

Changes the Serilog logger that writes the messages, such as to add a sink that writes them to a file too.

`configure` runs after baun sets up its own console output and minimum level. This method can be called more than once.

Parameters:

- `configure`: Changes the logger configuration.

Returns: This configuration, to chain further calls.

### StepHeader

```csharp
public LoggingConfiguration StepHeader(Action<StepHeaderContext> header)
```

Sets how the heading of each step, and of the warnings and errors before the summary, is written. Defaults to [`StepHeaders.Box`](../../baun-logging/stepheaders/#box).

The heading is written outside CI only. On CI, each step is in a log group named after it instead. baun writes nothing around the heading, so `header` also writes any empty lines it wants before or after it.

Parameters:

- `header`: Writes the heading, such as [`StepHeaders.Underline`](../../baun-logging/stepheaders/#underline).

Returns: This configuration, to chain further calls.

### Summary

```csharp
public LoggingConfiguration Summary(Action<BuildSummaryContext> summary)
```

Sets how the summary of the steps at the end of a run is written. Defaults to [`Summaries.Table`](../../baun-logging/summaries/#table).

If it throws, the error is logged and [`Summaries.Table`](../../baun-logging/summaries/#table) is written instead. The result of the build doesn't change.

Parameters:

- `summary`: Writes the summary, or does nothing to leave it out.

Returns: This configuration, to chain further calls.

## Fields

### DefaultOutputTemplate

```csharp
public const string DefaultOutputTemplate = "{Timestamp:HH:mm:ss} {Level:u3} {Message}";
```

The default template of each log line, which writes lines such as `14:03:52 INF Building App`. [`OutputTemplate`](#outputtemplate) replaces it. To add to the line, build on it, such as `"{MachineName} " + LoggingConfiguration.DefaultOutputTemplate`.
