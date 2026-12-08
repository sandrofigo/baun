---
title: "Enumeration<TSelf, TValue>"
description: "The base class of an enumeration whose items can have values of any type, such as strings, unlike a C# enum."
editUrl: false
---

Namespace: `Baun`

```csharp
public abstract class Enumeration<TSelf, TValue> : IComparable<TSelf>, IEquatable<TSelf>
    where TSelf : Enumeration<TSelf, TValue>
```

The base class of an enumeration whose items can have values of any type, such as strings, unlike a C# enum.

Declare each item as a `public static readonly` field (or a get-only static property) of the derived type. The name of the field is the [`Name`](#name) of the item:

```csharp
public sealed class Status(string value) : Enumeration<Status, string>(value)
{
    public static readonly Status Block = new("blocked");
    public static readonly Status Allow = new("allowed");
}

string value = Status.Block;            // "blocked"
Status status = Status.FromValue("allowed");
```

Items can't be named `Name` or `Value`, because they would hide the properties of the same name.

Type parameters:

- `TSelf`: The derived enumeration type.
- `TValue`: The type of the values of the items.

## Constructors

### Enumeration(TValue)

```csharp
protected Enumeration(TValue value)
```

Creates an item with `value`.

Parameters:

- `value`: The value of the item.

## Properties

### Name

```csharp
public string Name { get; }
```

The name of the static field or property that declares the item, such as `Block` for `Status.Block`.

Exceptions:

- `InvalidOperationException`: No static field or property of the enumeration has the value of the item.

### Value

```csharp
public TValue Value { get; }
```

The value of the item, such as `"blocked"` for `Status.Block`.

## Methods

### CompareTo

```csharp
public int CompareTo(TSelf? other)
```

Compares the values of the items.

### Equals

```csharp
public bool Equals(TSelf? other)
```

Returns whether `other` is of the same type and has the same value.

### FromName

```csharp
public static TSelf FromName(string name, bool ignoreCase = false)
```

Returns the item named `name`, such as `Status.Block` for `Block`.

Parameters:

- `name`: The name of the item.
- `ignoreCase`: Whether to ignore the case of `name`.

Exceptions:

- `ArgumentException`: No item is named `name`.

### FromValue

```csharp
public static TSelf FromValue(TValue value)
```

Returns the item with `value`.

Exceptions:

- `ArgumentException`: No item has `value`.

### GetAll

```csharp
public static IReadOnlyList<TSelf> GetAll()
```

Returns the items of the enumeration, in the order they're declared.

Exceptions:

- `InvalidOperationException`: Two items have the same value.

### ToString

```csharp
public override string ToString()
```

Returns the value of the item as text, so `$"--status {Status.Block}"` is `--status blocked`.

### TryFromName(string, bool, out TSelf?)

```csharp
public static bool TryFromName(string name, bool ignoreCase, out TSelf? item)
```

Returns whether an item is named `name`, and the item if so.

Parameters:

- `name`: The name of the item.
- `ignoreCase`: Whether to ignore the case of `name`.
- `item`: The item, or `null` if no item is named `name`.

### TryFromName(string, out TSelf?)

```csharp
public static bool TryFromName(string name, out TSelf? item)
```

Returns whether an item is named `name`, and the item if so.

Parameters:

- `name`: The name of the item.
- `item`: The item, or `null` if no item is named `name`.

### TryFromValue

```csharp
public static bool TryFromValue(TValue value, out TSelf? item)
```

Returns whether an item has `value`, and the item if so.

## Operators

### operator ==(Enumeration\<TSelf, TValue>?, Enumeration\<TSelf, TValue>?)

```csharp
public static bool operator ==(Enumeration<TSelf, TValue>? left, Enumeration<TSelf, TValue>? right)
```

Returns whether `left` and `right` are the same item.

### implicit operator TValue(Enumeration\<TSelf, TValue>)

```csharp
public static implicit operator TValue(Enumeration<TSelf, TValue> enumeration)
```

Returns the [`Value`](#value) of `enumeration`.

### operator !=(Enumeration\<TSelf, TValue>?, Enumeration\<TSelf, TValue>?)

```csharp
public static bool operator !=(Enumeration<TSelf, TValue>? left, Enumeration<TSelf, TValue>? right)
```

Returns whether `left` and `right` are different items.
