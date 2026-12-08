---
title: "ChangelogRelease"
description: "A release in a changelog, or its [Unreleased] section."
editUrl: false
---

Namespace: `Baun.CI`

```csharp
public sealed record ChangelogRelease
```

A release in a changelog, or its `[Unreleased]` section.

## Constructors

### ChangelogRelease(string, DateOnly?, bool, IReadOnlyList\<ChangelogCategory>)

```csharp
public ChangelogRelease(string Version, DateOnly? Date, bool IsYanked, IReadOnlyList<ChangelogCategory> Categories)
```

A release in a changelog, or its `[Unreleased]` section.

Parameters:

- `Version`: The version of the release, such as `1.2.3`, or `Unreleased` for the `[Unreleased]` section.
- `Date`: The date of the release, or `null` if it has none, such as the `[Unreleased]` section.
- `IsYanked`: Whether the release is marked as `[YANKED]`.
- `Categories`: The categories of the release, in the order of Keep a Changelog: Added, Changed, Deprecated, Removed, Fixed and Security.

## Properties

### Categories

```csharp
public IReadOnlyList<ChangelogCategory> Categories { get; init; }
```

The categories of the release, in the order of Keep a Changelog: Added, Changed, Deprecated, Removed, Fixed and Security.

### Date

```csharp
public DateOnly? Date { get; init; }
```

The date of the release, or `null` if it has none, such as the `[Unreleased]` section.

### IsYanked

```csharp
public bool IsYanked { get; init; }
```

Whether the release is marked as `[YANKED]`.

### Link

```csharp
public string? Link { get; init; }
```

Gets the URL of the release's link at the end of the changelog, or `null` if the changelog has no link for the release. For example, the link `[1.1.0]: https://github.com/octocat/Hello-World/compare/v1.0.0...v1.1.0` gives `https://github.com/octocat/Hello-World/compare/v1.0.0...v1.1.0`.

### Notes

```csharp
public string Notes { get; }
```

Gets the categories and entries of the release as Markdown, without its `## [version] - date` heading. Use them, for example, as the notes of a GitHub release, which shows its own title instead. Categories without entries are left out, and lines end with `\n`.

### Version

```csharp
public string Version { get; init; }
```

The version of the release, such as `1.2.3`, or `Unreleased` for the `[Unreleased]` section.
