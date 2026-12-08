---
title: "StepResult"
description: "The result of a step in a run, as listed by BuildSummaryContext."
editUrl: false
---

Namespace: `Baun.Logging`

```csharp
public sealed record StepResult
```

The result of a step in a run, as listed by [`BuildSummaryContext`](../../baun-logging/buildsummarycontext/).

## Constructors

### StepResult(string, StepStatus, TimeSpan?)

```csharp
public StepResult(string Name, StepStatus Status, TimeSpan? Duration)
```

The result of a step in a run, as listed by [`BuildSummaryContext`](../../baun-logging/buildsummarycontext/).

Parameters:

- `Name`: The name of the step.
- `Status`: How the step ended.
- `Duration`: How long the step ran, or `null` when it didn't run.

## Properties

### Duration

```csharp
public TimeSpan? Duration { get; init; }
```

How long the step ran, or `null` when it didn't run.

### Name

```csharp
public string Name { get; init; }
```

The name of the step.

### Status

```csharp
public StepStatus Status { get; init; }
```

How the step ended.
