---
title: "StepHeaders"
description: "The built-in step headings, to pass to LoggingConfiguration.StepHeader."
editUrl: false
---

Namespace: `Baun.Logging`

```csharp
public static class StepHeaders
```

The built-in step headings, to pass to [`LoggingConfiguration.StepHeader`](../../baun-logging/loggingconfiguration/#stepheader).

Each writes an empty line before and after the heading. The headings of short step names are as wide as the heading of the warnings and errors before the summary, so they line up.

## Methods

### Box

```csharp
public static void Box(StepHeaderContext context)
```

Writes the title in a faint box with rounded corners. This is the default.

Parameters:

- `context`: The heading to write.

### Line

```csharp
public static void Line(StepHeaderContext context)
```

Writes the title in the primary color within a faint horizontal line.

Parameters:

- `context`: The heading to write.

### Underline

```csharp
public static void Underline(StepHeaderContext context)
```

Writes the title over a faint line.

Parameters:

- `context`: The heading to write.
