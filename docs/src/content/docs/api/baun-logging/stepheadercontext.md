---
title: "StepHeaderContext"
description: "The heading to write, which LoggingConfiguration.StepHeader gets."
editUrl: false
---

Namespace: `Baun.Logging`

```csharp
public sealed class StepHeaderContext
```

The heading to write, which [`LoggingConfiguration.StepHeader`](../../baun-logging/loggingconfiguration/#stepheader) gets.

## Properties

### Console

```csharp
public IAnsiConsole Console { get; }
```

Gets the console baun writes to, for output with Spectre.Console.

### Count

```csharp
public int? Count { get; }
```

Gets the number of steps of the run that have work, or `null` for the warnings and errors.

### Number

```csharp
public int? Number { get; }
```

Gets the position of the step among the steps of the run that have work, starting at 1, or `null` for the warnings and errors. A step that is skipped still has its number.

### Out

```csharp
public TextWriter Out { get; }
```

Gets the output of [`Console`](#console) as a writer, for plain text or other console libraries.

### Title

```csharp
public string Title { get; }
```

Gets the name of the step, or `Errors and Warnings` for the warnings and errors before the summary.
