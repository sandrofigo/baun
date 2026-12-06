---
title: Logging Output
description: Set the default level, the form of each log line and further Serilog settings, such as sinks.
---

Change how a build writes [log messages](../../guides/logging/) with `Logging` in its [configuration](../../customization/configuration/):

```csharp
public void Configure(BuildConfiguration configuration) => configuration
    .Logging(logging => logging
        .MinimumLevel(LogLevel.Information)
        .OutputTemplate("{Timestamp:HH:mm:ss.fff} {Level:u3} {Message}")
        .Serilog(serilog => serilog.WriteTo.File("build.log")));
```

## Minimum Level

`MinimumLevel` sets the level a build writes when neither `--verbosity` nor `BAUN_VERBOSITY` sets one (see [Verbosity](../../guides/logging/#verbosity)). Without it, the level is Debug.

## Output Template

`OutputTemplate` sets the form of each line. It takes `{Timestamp}` with a [format](https://learn.microsoft.com/dotnet/standard/base-types/custom-date-and-time-format-strings), `{Level}`, `{Message}` and any other property of a message, such as one a Serilog enricher adds. `{Level}` writes the whole name, `{Level:u3}` and `{Level:w3}` three letters in upper or lower case, `{Level:u}` and `{Level:w}` the whole name in upper or lower case. A template must contain `{Message}`.

To add to the line instead of replacing it, build on the default:

```csharp
logging.OutputTemplate("{MachineName} " + LoggingConfiguration.DefaultOutputTemplate)
```

## Serilog

baun writes messages with [Serilog](https://serilog.net). `Serilog` changes its logger configuration, such as to write the messages to a file as well, with a sink from a Serilog package.
