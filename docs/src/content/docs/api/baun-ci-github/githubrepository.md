---
title: "GitHubRepository"
description: "A GitHub repository, identified by its owner and name, such as octocat/Hello-World."
editUrl: false
---

Namespace: `Baun.CI.GitHub`

```csharp
public sealed record GitHubRepository
```

A GitHub repository, identified by its owner and name, such as `octocat/Hello-World`.

## Constructors

### GitHubRepository(string, string)

```csharp
public GitHubRepository(string Owner, string Name)
```

A GitHub repository, identified by its owner and name, such as `octocat/Hello-World`.

Parameters:

- `Owner`: The user or organization that owns the repository, such as `octocat`.
- `Name`: The name of the repository, such as `Hello-World`.

## Properties

### Name

```csharp
public string Name { get; init; }
```

The name of the repository, such as `Hello-World`.

### Owner

```csharp
public string Owner { get; init; }
```

The user or organization that owns the repository, such as `octocat`.

## Methods

### Parse

```csharp
public static GitHubRepository Parse(string value)
```

Parses a repository in the form `owner/name`, such as `octocat/Hello-World`.

Exceptions:

- `FormatException`: `value` isn't in the form `owner/name`.

### ToString

```csharp
public override string ToString()
```

Returns the repository in the form `owner/name`, such as `octocat/Hello-World`.

### TryParse

```csharp
public static bool TryParse(string? value, out GitHubRepository? repository)
```

Tries to parse a repository in the form `owner/name`, such as `octocat/Hello-World`.

Returns: `true` if `value` is in the form `owner/name`.
