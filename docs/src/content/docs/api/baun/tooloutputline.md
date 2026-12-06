---
title: "ToolOutputLine"
description: "A line that a tool wrote."
editUrl: false
---

Namespace: `Baun`

```csharp
public readonly record struct ToolOutputLine
```

A line that a tool wrote.

## Constructors

### ToolOutputLine(ToolStream, string)

```csharp
public ToolOutputLine(ToolStream Stream, string Text)
```

A line that a tool wrote.

Parameters:

- `Stream`: The stream the tool wrote the line to.
- `Text`: The line, with secrets as `***`.

## Properties

### Stream

```csharp
public ToolStream Stream { get; init; }
```

The stream the tool wrote the line to.

### Text

```csharp
public string Text { get; init; }
```

The line, with secrets as `***`.
