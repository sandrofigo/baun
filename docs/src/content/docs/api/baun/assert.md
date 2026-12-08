---
title: "Assert"
description: "Checks values in a build and fails the step when a check doesn't hold."
editUrl: false
---

Namespace: `Baun`

```csharp
public static class Assert
```

Checks values in a build and fails the step when a check doesn't hold.

A failed check throws an [`AssertionException`](../../baun/assertionexception/), which baun shows as its message only, without a stack trace. Like any failure, it stops the build unless the step has [`StepBuilder.ProceedAfterFailure`](../../baun/stepbuilder/#proceedafterfailure). Every check takes an optional message to fail with instead of the default one, which names the checked expression or path:

```csharp
Assert.NotNullOrWhiteSpace(Version);
AbsolutePath package = Assert.FileExists(OutputDirectory / "Baun.nupkg");
Assert.True(IsCIBuild, "Releases only run in CI");
```

## Methods

### DirectoryDoesNotExist

```csharp
public static AbsolutePath DirectoryDoesNotExist(AbsolutePath path, string? message = null)
```

Fails the step if there is a directory at `path`.

Parameters:

- `path`: The path of the directory that must not exist.
- `message`: The message to fail with instead of the default one.

Returns: `path`.

Exceptions:

- [`AssertionException`](../../baun/assertionexception/): There is a directory at `path`.

### DirectoryExists

```csharp
public static AbsolutePath DirectoryExists(AbsolutePath path, string? message = null)
```

Fails the step if there is no directory at `path`.

Parameters:

- `path`: The path of the directory that must exist.
- `message`: The message to fail with instead of the default one.

Returns: `path`.

Exceptions:

- [`AssertionException`](../../baun/assertionexception/): There is no directory at `path`.

### Empty(IEnumerable, string?, string)

```csharp
public static void Empty(IEnumerable value, string? message = null, string expression = "")
```

Fails the step if `value` has items, or is `null` despite its type. For a collection that can be `null`, use [`NullOrEmpty`](#nulloremptyienumerable-string-string).

Parameters:

- `value`: The collection that must have no items.
- `message`: The message to fail with instead of the default one.
- `expression`: The expression of `value`, filled in by the compiler.

Exceptions:

- [`AssertionException`](../../baun/assertionexception/): `value` has items or is `null`.

### Empty(string, string?, string)

```csharp
public static void Empty(string value, string? message = null, string expression = "")
```

Fails the step if `value` isn't empty, or is `null` despite its type. For text that can be `null`, use [`NullOrEmpty`](#nulloremptystring-string-string).

Parameters:

- `value`: The text that must be empty.
- `message`: The message to fail with instead of the default one.
- `expression`: The expression of `value`, filled in by the compiler.

Exceptions:

- [`AssertionException`](../../baun/assertionexception/): `value` isn't empty or is `null`.

### Fail\<T>(string)

```csharp
public static T? Fail<T>(string message)
```

Fails the step with `message`. The return type lets it stand where a value is expected, such as `Version ?? Assert.Fail<string>("No version")`.

Type parameters:

- `T`: The type of the value expected in place of the call.

Parameters:

- `message`: Why the step fails.

Returns: Never returns.

Exceptions:

- [`AssertionException`](../../baun/assertionexception/): Always.

### Fail(string)

```csharp
public static void Fail(string message)
```

Fails the step with `message`.

Parameters:

- `message`: Why the step fails.

Exceptions:

- [`AssertionException`](../../baun/assertionexception/): Always.

### False

```csharp
public static void False(bool condition, string? message = null, string expression = "")
```

Fails the step if `condition` is `true`.

Parameters:

- `condition`: The condition that must be false.
- `message`: The message to fail with instead of the default one.
- `expression`: The expression of `condition`, filled in by the compiler.

Exceptions:

- [`AssertionException`](../../baun/assertionexception/): `condition` is `true`.

### FileDoesNotExist

```csharp
public static AbsolutePath FileDoesNotExist(AbsolutePath path, string? message = null)
```

Fails the step if there is a file at `path`.

Parameters:

- `path`: The path of the file that must not exist.
- `message`: The message to fail with instead of the default one.

Returns: `path`.

Exceptions:

- [`AssertionException`](../../baun/assertionexception/): There is a file at `path`.

### FileExists

```csharp
public static AbsolutePath FileExists(AbsolutePath path, string? message = null)
```

Fails the step if there is no file at `path`.

Parameters:

- `path`: The path of the file that must exist.
- `message`: The message to fail with instead of the default one.

Returns: `path`.

Exceptions:

- [`AssertionException`](../../baun/assertionexception/): There is no file at `path`.

### NotEmpty\<TCollection>(TCollection, string?, string)

```csharp
public static TCollection NotEmpty<TCollection>(TCollection value, string? message = null, string expression = "")
    where TCollection : IEnumerable
```

Fails the step if `value` has no items, or is `null` despite its type. For a collection that can be `null`, use [`NotNullOrEmpty`](#notnulloremptytcollectiontcollection-string-string).

Type parameters:

- `TCollection`: The type of the collection.

Parameters:

- `value`: The collection that must have items.
- `message`: The message to fail with instead of the default one.
- `expression`: The expression of `value`, filled in by the compiler.

Returns: `value`.

Exceptions:

- [`AssertionException`](../../baun/assertionexception/): `value` has no items or is `null`.

### NotEmpty(string, string?, string)

```csharp
public static string NotEmpty(string value, string? message = null, string expression = "")
```

Fails the step if `value` is empty, or `null` despite its type. For text that can be `null`, use [`NotNullOrEmpty`](#notnulloremptystring-string-string).

Parameters:

- `value`: The text that must not be empty.
- `message`: The message to fail with instead of the default one.
- `expression`: The expression of `value`, filled in by the compiler.

Returns: `value`.

Exceptions:

- [`AssertionException`](../../baun/assertionexception/): `value` is empty or `null`.

### NotNull\<T>(T?, string?, string)

```csharp
public static T NotNull<T>(T? value, string? message = null, string expression = "")
    where T : class
```

Fails the step if `value` is `null`.

Type parameters:

- `T`: The type of the value.

Parameters:

- `value`: The value that must be set.
- `message`: The message to fail with instead of the default one.
- `expression`: The expression of `value`, filled in by the compiler.

Returns: `value`.

Exceptions:

- [`AssertionException`](../../baun/assertionexception/): `value` is `null`.

### NotNull\<T>(T?, string?, string)

```csharp
public static T NotNull<T>(T? value, string? message = null, string expression = "")
    where T : struct
```

Fails the step if `value` is `null`.

Type parameters:

- `T`: The type of the value.

Parameters:

- `value`: The value that must be set.
- `message`: The message to fail with instead of the default one.
- `expression`: The expression of `value`, filled in by the compiler.

Returns: `value`.

Exceptions:

- [`AssertionException`](../../baun/assertionexception/): `value` is `null`.

### NotNullOrEmpty\<TCollection>(TCollection?, string?, string)

```csharp
public static TCollection NotNullOrEmpty<TCollection>(TCollection? value, string? message = null, string expression = "")
    where TCollection : IEnumerable
```

Fails the step if `value` is `null` or has no items.

Type parameters:

- `TCollection`: The type of the collection.

Parameters:

- `value`: The collection that must have items.
- `message`: The message to fail with instead of the default one.
- `expression`: The expression of `value`, filled in by the compiler.

Returns: `value`.

Exceptions:

- [`AssertionException`](../../baun/assertionexception/): `value` is `null` or has no items.

### NotNullOrEmpty(string?, string?, string)

```csharp
public static string NotNullOrEmpty(string? value, string? message = null, string expression = "")
```

Fails the step if `value` is `null` or empty.

Parameters:

- `value`: The text that must not be empty.
- `message`: The message to fail with instead of the default one.
- `expression`: The expression of `value`, filled in by the compiler.

Returns: `value`.

Exceptions:

- [`AssertionException`](../../baun/assertionexception/): `value` is `null` or empty.

### NotNullOrWhiteSpace

```csharp
public static string NotNullOrWhiteSpace(string? value, string? message = null, string expression = "")
```

Fails the step if `value` is `null`, empty or only white space.

Parameters:

- `value`: The text that must have content.
- `message`: The message to fail with instead of the default one.
- `expression`: The expression of `value`, filled in by the compiler.

Returns: `value`.

Exceptions:

- [`AssertionException`](../../baun/assertionexception/): `value` is `null`, empty or only white space.

### Null\<T>(T?, string?, string)

```csharp
public static void Null<T>(T? value, string? message = null, string expression = "")
    where T : class
```

Fails the step if `value` isn't `null`.

Type parameters:

- `T`: The type of the value.

Parameters:

- `value`: The value that must not be set.
- `message`: The message to fail with instead of the default one.
- `expression`: The expression of `value`, filled in by the compiler.

Exceptions:

- [`AssertionException`](../../baun/assertionexception/): `value` isn't `null`.

### Null\<T>(T?, string?, string)

```csharp
public static void Null<T>(T? value, string? message = null, string expression = "")
    where T : struct
```

Fails the step if `value` isn't `null`.

Type parameters:

- `T`: The type of the value.

Parameters:

- `value`: The value that must not be set.
- `message`: The message to fail with instead of the default one.
- `expression`: The expression of `value`, filled in by the compiler.

Exceptions:

- [`AssertionException`](../../baun/assertionexception/): `value` isn't `null`.

### NullOrEmpty(IEnumerable?, string?, string)

```csharp
public static void NullOrEmpty(IEnumerable? value, string? message = null, string expression = "")
```

Fails the step if `value` has items.

Parameters:

- `value`: The collection that must be `null` or have no items.
- `message`: The message to fail with instead of the default one.
- `expression`: The expression of `value`, filled in by the compiler.

Exceptions:

- [`AssertionException`](../../baun/assertionexception/): `value` has items.

### NullOrEmpty(string?, string?, string)

```csharp
public static void NullOrEmpty(string? value, string? message = null, string expression = "")
```

Fails the step if `value` isn't `null` or empty.

Parameters:

- `value`: The text that must be `null` or empty.
- `message`: The message to fail with instead of the default one.
- `expression`: The expression of `value`, filled in by the compiler.

Exceptions:

- [`AssertionException`](../../baun/assertionexception/): `value` isn't `null` or empty.

### NullOrWhiteSpace

```csharp
public static void NullOrWhiteSpace(string? value, string? message = null, string expression = "")
```

Fails the step if `value` has content, that is if it isn't `null`, empty or only white space.

Parameters:

- `value`: The text that must have no content.
- `message`: The message to fail with instead of the default one.
- `expression`: The expression of `value`, filled in by the compiler.

Exceptions:

- [`AssertionException`](../../baun/assertionexception/): `value` has content.

### True

```csharp
public static void True(bool condition, string? message = null, string expression = "")
```

Fails the step if `condition` is `false`.

Parameters:

- `condition`: The condition that must be true.
- `message`: The message to fail with instead of the default one.
- `expression`: The expression of `condition`, filled in by the compiler.

Exceptions:

- [`AssertionException`](../../baun/assertionexception/): `condition` is `false`.
