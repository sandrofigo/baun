---
title: "ToolResult"
description: "What a tool that Tool ran wrote."
editUrl: false
---

Namespace: `Baun`

```csharp
public sealed record ToolResult
```

What a tool that [`Tool`](../../baun/tool/) ran wrote.

## Constructors

### ToolResult(int, IReadOnlyList\<string>, IReadOnlyList\<string>)

```csharp
public ToolResult(int ExitCode, IReadOnlyList<string> StandardOutput, IReadOnlyList<string> StandardError)
```

What a tool that [`Tool`](../../baun/tool/) ran wrote.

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
