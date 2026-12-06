---
title: "ChangelogFormatException"
description: "The exception that is thrown when a changelog isn't in the Keep a Changelog format."
editUrl: false
---

Namespace: `Baun.CI`

```csharp
public sealed class ChangelogFormatException : FormatException
```

The exception that is thrown when a changelog isn't in the [Keep a Changelog](https://keepachangelog.com/) format.

## Constructors

### ChangelogFormatException(string, int, Exception?)

```csharp
public ChangelogFormatException(string message, int lineNumber, Exception? innerException = null)
```

Initializes a new instance of the `ChangelogFormatException` class.

Parameters:

- `message`: The message that describes the problem, including the line.
- `lineNumber`: The 1-based number of the line with the problem.
- `innerException`: The exception that caused this one, if any.

## Properties

### LineNumber

```csharp
public int LineNumber { get; }
```

Gets the 1-based number of the line with the problem.
