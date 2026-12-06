---
title: "StringExtensions"
description: "Checks text inline."
editUrl: false
---

Namespace: `Baun`

```csharp
public static class StringExtensions
```

Checks text inline. The `Is` methods return whether a check holds, the `Not` methods return the checked text and fail the step like [`Assert`](../../baun/assert/) when the check doesn't hold:

```csharp
string version = Version.NotNullOrWhiteSpace();
if (Tag.IsNullOrEmpty()) { ... }
```

Empty means no characters at all; only the `WhiteSpace` checks treat white space as empty. The checks without `Null` in their name are for text that can't be `null`.

## Methods

### IsEmpty

```csharp
public static bool IsEmpty(this string value)
```

Returns whether `value` is empty. Use [`IsNullOrEmpty`](#isnullorempty) for text that can be `null`.

Parameters:

- `value`: The text to check.

Returns: Whether `value` is empty.

Exceptions:

- `ArgumentNullException`: `value` is `null`.

### IsNullOrEmpty

```csharp
public static bool IsNullOrEmpty(this string? value)
```

Returns whether `value` is `null` or empty.

Parameters:

- `value`: The text to check.

Returns: Whether `value` is `null` or empty.

### IsNullOrWhiteSpace

```csharp
public static bool IsNullOrWhiteSpace(this string? value)
```

Returns whether `value` is `null`, empty or only white space.

Parameters:

- `value`: The text to check.

Returns: Whether `value` is `null`, empty or only white space.

### NotEmpty

```csharp
public static string NotEmpty(this string value, string? message = null, string expression = "")
```

Fails the step if `value` is empty. Use [`Assert.NotNullOrEmpty`](../../baun/assert/#notnulloremptystring-string-string) for text that can be `null`; here `null` fails the step too.

Parameters:

- `value`: The text that must not be empty.
- `message`: The message to fail with instead of the default one.
- `expression`: The expression of `value`, filled in by the compiler.

Returns: `value`.

Exceptions:

- [`AssertionException`](../../baun/assertionexception/): `value` is empty or `null`.

### NotNullOrEmpty

```csharp
public static string NotNullOrEmpty(this string? value, string? message = null, string expression = "")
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
public static string NotNullOrWhiteSpace(this string? value, string? message = null, string expression = "")
```

Fails the step if `value` is `null`, empty or only white space.

Parameters:

- `value`: The text that must have content.
- `message`: The message to fail with instead of the default one.
- `expression`: The expression of `value`, filled in by the compiler.

Returns: `value`.

Exceptions:

- [`AssertionException`](../../baun/assertionexception/): `value` is `null`, empty or only white space.
