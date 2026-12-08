---
title: "ToolResult"
description: "The exit code and output of a tool that Tool ran."
editUrl: false
---

Namespace: `Baun`

```csharp
public sealed record ToolResult
```

The exit code and output of a tool that [`Tool`](../../baun/tool/) ran.

## Constructors

### ToolResult(int, IReadOnlyList\<string>, IReadOnlyList\<string>)

```csharp
public ToolResult(int ExitCode, IReadOnlyList<string> StandardOutput, IReadOnlyList<string> StandardError)
```

The exit code and output of a tool that [`Tool`](../../baun/tool/) ran.

Parameters:

- `ExitCode`: The exit code of the tool.
- `StandardOutput`: The lines the tool wrote to its standard output.
- `StandardError`: The lines the tool wrote to its standard error.

## Properties

### ExitCode

```csharp
public int ExitCode { get; init; }
```

The exit code of the tool.

### StandardError

```csharp
public IReadOnlyList<string> StandardError { get; init; }
```

The lines the tool wrote to its standard error.

### StandardOutput

```csharp
public IReadOnlyList<string> StandardOutput { get; init; }
```

The lines the tool wrote to its standard output.
