---
title: "Project"
description: "A .NET project file, such as src/App/App.csproj."
editUrl: false
---

Namespace: `Baun.Tools.DotNet`

```csharp
public sealed class Project : IEquatable<Project>
```

A .NET project file, such as `src/App/App.csproj`.

Read a project with [`Read`](#read), or get the projects of a solution with [`Solution.GetProjects`](../../baun-tools-dotnet/solution/#getprojects). A project converts to a `string` with its path implicitly, so it can be passed to a process, as in `dotnet build {project}`.

## Properties

### Directory

```csharp
public AbsolutePath Directory { get; }
```

Gets the directory that contains the project file.

### Name

```csharp
public string Name { get; }
```

Gets the name of the project, which is the name of its file without the extension, such as `App` for `App.csproj`.

### Path

```csharp
public AbsolutePath Path { get; }
```

Gets the absolute path of the project file.

### Solution

```csharp
public Solution? Solution { get; }
```

Gets the solution the project was read from, or `null` if it was read by itself with [`Read`](#read).

## Methods

### Read

```csharp
public static Project Read(AbsolutePath path)
```

Reads the project file at `path`, such as a `.csproj` file.

Exceptions:

- `FileNotFoundException`: The file doesn't exist.

### ToString

```csharp
public override string ToString()
```

Returns the path of the project file.

## Operators

### operator ==(Project?, Project?)

```csharp
public static bool operator ==(Project? left, Project? right)
```

Returns whether `left` and `right` have the same path.

### implicit operator string(Project)

```csharp
public static implicit operator string(Project project)
```

Converts `project` to the `string` of its path.

### operator !=(Project?, Project?)

```csharp
public static bool operator !=(Project? left, Project? right)
```

Returns whether `left` and `right` have different paths.
