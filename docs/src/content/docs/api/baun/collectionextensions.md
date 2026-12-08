---
title: "CollectionExtensions"
description: "Checks collections inline."
editUrl: false
---

Namespace: `Baun`

```csharp
public static class CollectionExtensions
```

Checks collections inline. The `Is` methods return whether a check holds. The `Not` methods return the checked collection, and fail the step like [`Assert`](../../baun/assert/) when the check doesn't hold:

```csharp
var packages = OutputDirectory.GlobFiles("*.nupkg").NotEmpty();
if (Projects.IsNullOrEmpty()) { ... }
```

The checks without `Null` in their name are for collections that can't be `null`. The checks only look at the first item, so they don't enumerate a whole lazy collection.

## Methods

### IsEmpty

```csharp
public static bool IsEmpty(this IEnumerable value)
```

Returns whether `value` has no items. Use [`IsNullOrEmpty`](#isnullorempty) for a collection that can be `null`.

Parameters:

- `value`: The collection to check.

Returns: Whether `value` has no items.

Exceptions:

- `ArgumentNullException`: `value` is `null`.

### IsNullOrEmpty

```csharp
public static bool IsNullOrEmpty(this IEnumerable? value)
```

Returns whether `value` is `null` or has no items.

Parameters:

- `value`: The collection to check.

Returns: Whether `value` is `null` or has no items.

### NotEmpty\<TCollection>

```csharp
public static TCollection NotEmpty<TCollection>(this TCollection value, string? message = null, string expression = "")
    where TCollection : IEnumerable
```

Fails the step if `value` has no items, or is `null` despite its type. For a collection that can be `null`, use [`Assert.NotNullOrEmpty`](../../baun/assert/#notnulloremptytcollectiontcollection-string-string).

Type parameters:

- `TCollection`: The type of the collection.

Parameters:

- `value`: The collection that must have items.
- `message`: The message to fail with instead of the default one.
- `expression`: The expression of `value`, filled in by the compiler.

Returns: `value`.

Exceptions:

- [`AssertionException`](../../baun/assertionexception/): `value` has no items or is `null`.

### NotNullOrEmpty\<TCollection>

```csharp
public static TCollection NotNullOrEmpty<TCollection>(this TCollection? value, string? message = null, string expression = "")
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
