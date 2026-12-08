---
title: "BuildSummaryContext"
description: "The result of a run, passed to LoggingConfiguration.Summary and LoggingConfiguration.ResultLine."
editUrl: false
---

Namespace: `Baun.Logging`

```csharp
public sealed class BuildSummaryContext
```

The result of a run, passed to [`LoggingConfiguration.Summary`](../../baun-logging/loggingconfiguration/#summary) and [`LoggingConfiguration.ResultLine`](../../baun-logging/loggingconfiguration/#resultline).

## Properties

### Canceled

```csharp
public bool Canceled { get; }
```

Gets whether the build was canceled, such as with Ctrl+C, before its steps finished. A canceled build doesn't succeed.

### Console

```csharp
public IAnsiConsole Console { get; }
```

Gets the console baun writes to, for output with Spectre.Console.

### Duration

```csharp
public TimeSpan Duration { get; }
```

Gets how long the steps and the build hooks ran.

### Out

```csharp
public TextWriter Out { get; }
```

Gets the output of [`Console`](#console) as a writer, for plain text or other console libraries.

### Steps

```csharp
public IReadOnlyList<StepResult> Steps { get; }
```

Gets the steps of the run in the order they ran. A group, which has no work of its own, is only listed when it failed.

### Succeeded

```csharp
public bool Succeeded { get; }
```

Gets whether the build succeeded.
