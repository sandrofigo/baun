---
title: "Solution"
description: "A .NET solution file in the .sln or .slnx format, with its projects."
editUrl: false
---

Namespace: `Baun.Tools.DotNet`

```csharp
public sealed class Solution : IEquatable<Solution>
```

A .NET solution file in the `.sln` or `.slnx` format, with its projects.

Read a solution with [`Read`](#read), as in `Solution.Read(RootDirectory / "App.slnx")`. A solution converts implicitly to a `string` of its path, so it can be passed to a process, as in `dotnet test {solution}`.

## Properties

### Directory

```csharp
public AbsolutePath Directory { get; }
```

Gets the directory that contains the solution file.

### Name

```csharp
public string Name { get; }
```

Gets the name of the solution, which is the name of its file without the extension, such as `App` for `App.slnx`.

### Path

```csharp
public AbsolutePath Path { get; }
```

Gets the absolute path of the solution file.

## Methods

### GetProject

```csharp
public Project GetProject(string name)
```

Gets the project with `name`, such as `App` for `App.csproj`, ignoring case.

Exceptions:

- `InvalidOperationException`: The solution has no project with `name`.

### GetProjects

```csharp
public IReadOnlyList<Project> GetProjects()
```

Returns the projects of the solution, sorted by path. Projects in solution folders are included.

### GlobProjects

```csharp
public IReadOnlyList<Project> GlobProjects(params string[] patterns)
```

Returns the projects whose names match any of `patterns`, such as `*.Tests`, sorted by path. Matching ignores case.

`*` matches any characters and `?` matches one character. A pattern that starts with `!` excludes the projects it matches, as in `GlobProjects("*", "!*.Tests")`.

Parameters:

- `patterns`: The patterns to match the project names with, such as `*.Tests`.

### Read

```csharp
public static Solution Read(AbsolutePath path)
```

Reads the solution file at `path`, in the `.sln` or `.slnx` format.

Exceptions:

- `FileNotFoundException`: The file doesn't exist.
- [`SolutionFormatException`](../../baun-tools-dotnet/solutionformatexception/): The file isn't a `.sln` or `.slnx` file, or isn't valid.

### ToString

```csharp
public override string ToString()
```

Returns the path of the solution file.

### TryGetProject

```csharp
public bool TryGetProject(string name, out Project? project)
```

Tries to get the project with `name`, such as `App` for `App.csproj`, ignoring case. If several projects have the name, it gets the first one.

Returns: `true` if the solution has a project with `name`.

## Operators

### operator ==(Solution?, Solution?)

```csharp
public static bool operator ==(Solution? left, Solution? right)
```

Returns whether `left` and `right` have the same path.

### implicit operator string(Solution)

```csharp
public static implicit operator string(Solution solution)
```

Converts `solution` to its path as a `string`.

### operator !=(Solution?, Solution?)

```csharp
public static bool operator !=(Solution? left, Solution? right)
```

Returns whether `left` and `right` have different paths.
