---
title: "EnvironmentVariables"
description: "Reads environment variables."
editUrl: false
---

Namespace: `Baun`

```csharp
public static class EnvironmentVariables
```

Reads environment variables. An empty variable counts as not set, because CI servers often pass undefined values as empty ones.

## Methods

### Get

```csharp
public static string? Get(string name)
```

Returns the value of the variable `name`, or `null` if it's not set or empty.

### GetNumber

```csharp
public static long? GetNumber(string name)
```

Returns the variable `name` as a whole number, or `null` if it's not set or not a number.

### IsTrue

```csharp
public static bool IsTrue(string name)
```

Returns whether the variable `name` is `true` or `1`, ignoring case.
