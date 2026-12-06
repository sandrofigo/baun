---
title: "ChangelogCategory"
description: "A category of changes in a release of a changelog, such as Added or Fixed."
editUrl: false
---

Namespace: `Baun.CI`

```csharp
public sealed record ChangelogCategory
```

A category of changes in a release of a changelog, such as `Added` or `Fixed`.

## Constructors

### ChangelogCategory(string, IReadOnlyList\<string>)

```csharp
public ChangelogCategory(string Name, IReadOnlyList<string> Entries)
```

A category of changes in a release of a changelog, such as `Added` or `Fixed`.

Parameters:

- `Name`: The name of the category: `Added`, `Changed`, `Deprecated`, `Removed`, `Fixed` or `Security`.
- `Entries`: The entries of the category, without their leading `-`. An entry can span several lines, which end with `\n`.

## Properties

### Entries

```csharp
public IReadOnlyList<string> Entries { get; init; }
```

The entries of the category, without their leading `-`. An entry can span several lines, which end with `\n`.

### Name

```csharp
public string Name { get; init; }
```

The name of the category: `Added`, `Changed`, `Deprecated`, `Removed`, `Fixed` or `Security`.

## Methods

### ToString

```csharp
public override string ToString()
```

Returns the category as Markdown: its `### Name` heading followed by its entries as a list.
