---
title: "ToolException"
description: "The exception that Tool throws when a tool exits with a code other than 0."
editUrl: false
---

Namespace: `Baun`

```csharp
public sealed class ToolException : Exception
```

The exception that [`Tool`](../../baun/tool/) throws when a tool exits with a code other than 0.

## Properties

### FileName

```csharp
public string FileName { get; }
```

Gets the tool that failed.

### Result

```csharp
public ToolResult Result { get; }
```

Gets what the tool wrote, with its exit code.
