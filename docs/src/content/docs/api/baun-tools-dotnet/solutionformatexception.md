---
title: "SolutionFormatException"
description: "The exception that is thrown when a solution file isn't a valid .sln or .slnx file."
editUrl: false
---

Namespace: `Baun.Tools.DotNet`

```csharp
public sealed class SolutionFormatException : FormatException
```

The exception that is thrown when a solution file isn't a valid `.sln` or `.slnx` file.

## Constructors

### SolutionFormatException(string, Exception?)

```csharp
public SolutionFormatException(string message, Exception? innerException = null)
```

Initializes a new instance of the `SolutionFormatException` class.

Parameters:

- `message`: The message that describes the problem.
- `innerException`: The exception that caused this one, if any.
