---
title: "AssertionException"
description: "The exception that Assert throws when a check fails or a build calls Assert.Fail."
editUrl: false
---

Namespace: `Baun`

```csharp
public sealed class AssertionException : Exception
```

The exception that [`Assert`](../../baun/assert/) throws when a check fails or a build calls [`Assert.Fail`](../../baun/assert/#failstring). baun shows it as its message only, without a stack trace, and fails the step.

## Constructors

### AssertionException(string)

```csharp
public AssertionException(string message)
```

Creates the exception with the message baun shows.

Parameters:

- `message`: What went wrong.
