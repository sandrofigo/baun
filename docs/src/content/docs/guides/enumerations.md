---
title: Enumerations
description: Enum-like types whose items map to a value of any type, such as a string.
---

A C# enum can only map its items to numbers. When the items stand for something else, such as the text a tool or an API expects, derive from `Enumeration<TSelf, TValue>` and choose the type of the values:

```csharp
public sealed class Status(string value) : Enumeration<Status, string>(value)
{
    public static readonly Status Block = new("blocked");
    public static readonly Status Allow = new("allowed");
}
```

Each `public static readonly` field of the type is an item, and its name is the name of the field. A get-only static property works too. Each item needs its own value.

## Values And Names

An item converts implicitly to its value, and formats as its value:

```csharp
string value = Status.Block;     // "blocked"
Status.Block.Value;              // "blocked"
Status.Block.Name;               // "Block"
$"--status {Status.Block}";      // "--status blocked"
```

The value can be of any type:

```csharp
public sealed class Priority(int value) : Enumeration<Priority, int>(value)
{
    public static readonly Priority Low = new(1);
    public static readonly Priority High = new(10);
}

int priority = Priority.High;    // 10
```

Items are equal when they have the same type and value, and compare by their values.

## Finding Items

```csharp
Status.GetAll();                       // [Block, Allow], in declaration order
Status.FromValue("allowed");           // Status.Allow
Status.FromName("block", ignoreCase: true);
Status.TryFromValue("nope", out var status);
Status.TryFromName("Block", out status);
```

`FromValue` and `FromName` throw an `ArgumentException` that lists the valid values or names when no item matches.

Items can have any name, including `All`, except `Name` and `Value`, which would hide the properties of the same name. The compiler warns about this with CS0108.

## As Parameters

An enumeration can be the type of a [parameter](../../guides/parameters/), like an enum. Its value is set by the name of an item, ignoring case, not by the value of the item:

```csharp
[Parameter("Status to set")]
Status Status = Status.Allow;
```

```sh
baun --status block
```
