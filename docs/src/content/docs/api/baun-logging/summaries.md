---
title: "Summaries"
description: "The built-in summary and result line, to pass to LoggingConfiguration.Summary and LoggingConfiguration.ResultLine."
editUrl: false
---

Namespace: `Baun.Logging`

```csharp
public static class Summaries
```

The built-in summary and result line, to pass to [`LoggingConfiguration.Summary`](../../baun-logging/loggingconfiguration/#summary) and [`LoggingConfiguration.ResultLine`](../../baun-logging/loggingconfiguration/#resultline).

## Methods

### ResultLine

```csharp
public static void ResultLine(BuildSummaryContext context)
```

Writes whether the build succeeded, failed or was canceled and how long it took, such as `✓ Build succeeded in 12s`. This is the default result line.

Parameters:

- `context`: The result of the run.

### Table

```csharp
public static void Table(BuildSummaryContext context)
```

Writes the steps as a table with their status and duration, after an empty line. This is the default summary.

Parameters:

- `context`: The result of the run.
