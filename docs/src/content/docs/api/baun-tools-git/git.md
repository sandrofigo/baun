---
title: "Git"
description: "Runs git and reads information about the repository, such as GetCurrentTagAsync, GetCurrentTagsAsync, GetCurrentBranchAsync, GetBranchesAsync, GetRemoteBranchesAsync and GetDefaultBranchAsync."
editUrl: false
---

Namespace: `Baun.Tools.Git`

```csharp
public static class Git
```

Runs `git` and reads information about the repository, such as [`GetCurrentTagAsync`](#getcurrenttagasync), [`GetCurrentTagsAsync`](#getcurrenttagsasync), [`GetCurrentBranchAsync`](#getcurrentbranchasync), [`GetBranchesAsync`](#getbranchesasync), [`GetRemoteBranchesAsync`](#getremotebranchesasync) and [`GetDefaultBranchAsync`](#getdefaultbranchasync). It writes the output of git with [`Logger`](#logger), which logs its errors and warnings as such.

## Properties

### Logger

```csharp
public static ToolLogger Logger { get; set; }
```

Gets or sets the logger of the commands created from now on. Defaults to a [`GitLogger`](../../baun-tools-git/gitlogger/). Set it to a class derived from [`GitLogger`](../../baun-tools-git/gitlogger/) to change how the output of all `git` commands is logged, or use [`ToolCommand.Logger`](../../baun/toolcommand/#logger) to change it for one command only.

## Methods

### Command

```csharp
public static ToolCommand Command(params string[] arguments)
```

Returns a command that runs `git` with `arguments`, to add more arguments to and run with [`ToolCommand.RunAsync`](../../baun/toolcommand/#runasync).

Parameters:

- `arguments`: The arguments, each passed as it is, so an argument with spaces doesn't need quotes.

### GetBranches

```csharp
public static IReadOnlyList<string> GetBranches(AbsolutePath? workingDirectory = null, CancellationToken cancellationToken = default)
```

Returns the local branches of the repository, like [`GetBranchesAsync`](#getbranchesasync), but waits for git to exit.

Parameters:

- `workingDirectory`: A directory in the repository, or `null` for the current one.
- `cancellationToken`: Stops git when it's canceled.

Exceptions:

- [`ToolException`](../../baun/toolexception/): git failed, for example outside a repository.

### GetBranchesAsync

```csharp
public static Task<IReadOnlyList<string>> GetBranchesAsync(AbsolutePath? workingDirectory = null, CancellationToken cancellationToken = default)
```

Returns the local branches of the repository, such as `main` and `feature/login`, sorted by name, or an empty list if it has none, such as before the first commit.

Parameters:

- `workingDirectory`: A directory in the repository, or `null` for the current one.
- `cancellationToken`: Stops git when it's canceled.

Exceptions:

- [`ToolException`](../../baun/toolexception/): git failed, for example outside a repository.

### GetCurrentBranch

```csharp
public static string? GetCurrentBranch(AbsolutePath? workingDirectory = null, CancellationToken cancellationToken = default)
```

Returns the branch that is checked out, like [`GetCurrentBranchAsync`](#getcurrentbranchasync), but waits for git to exit.

Parameters:

- `workingDirectory`: A directory in the repository, or `null` for the current one.
- `cancellationToken`: Stops git when it's canceled.

Exceptions:

- [`ToolException`](../../baun/toolexception/): git failed, for example outside a repository.

### GetCurrentBranchAsync

```csharp
public static Task<string?> GetCurrentBranchAsync(AbsolutePath? workingDirectory = null, CancellationToken cancellationToken = default)
```

Returns the branch that is checked out, such as `main`, or `null` if no branch is checked out, such as when a CI server checks out a tag or a pull request.

Parameters:

- `workingDirectory`: A directory in the repository, or `null` for the current one.
- `cancellationToken`: Stops git when it's canceled.

Exceptions:

- [`ToolException`](../../baun/toolexception/): git failed, for example outside a repository.

### GetCurrentTag

```csharp
public static string? GetCurrentTag(AbsolutePath? workingDirectory = null, CancellationToken cancellationToken = default)
```

Returns the tag of the commit that is checked out, like [`GetCurrentTagAsync`](#getcurrenttagasync), but waits for git to exit.

Parameters:

- `workingDirectory`: A directory in the repository, or `null` for the current one.
- `cancellationToken`: Stops git when it's canceled.

Exceptions:

- [`ToolException`](../../baun/toolexception/): git failed, for example outside a repository.

### GetCurrentTagAsync

```csharp
public static Task<string?> GetCurrentTagAsync(AbsolutePath? workingDirectory = null, CancellationToken cancellationToken = default)
```

Returns the tag of the commit that is checked out, such as `v1.2.3`, or `null` if it has no tag. If it has several, it returns the one with the highest version.

Parameters:

- `workingDirectory`: A directory in the repository, or `null` for the current one.
- `cancellationToken`: Stops git when it's canceled.

Exceptions:

- [`ToolException`](../../baun/toolexception/): git failed, for example outside a repository.

### GetCurrentTags

```csharp
public static IReadOnlyList<string> GetCurrentTags(AbsolutePath? workingDirectory = null, CancellationToken cancellationToken = default)
```

Returns all tags of the commit that is checked out, like [`GetCurrentTagsAsync`](#getcurrenttagsasync), but waits for git to exit.

Parameters:

- `workingDirectory`: A directory in the repository, or `null` for the current one.
- `cancellationToken`: Stops git when it's canceled.

Exceptions:

- [`ToolException`](../../baun/toolexception/): git failed, for example outside a repository.

### GetCurrentTagsAsync

```csharp
public static Task<IReadOnlyList<string>> GetCurrentTagsAsync(AbsolutePath? workingDirectory = null, CancellationToken cancellationToken = default)
```

Returns all tags of the commit that is checked out, such as `v1.2.3` and `latest`, sorted by version with the highest first, or an empty list if it has no tag.

Parameters:

- `workingDirectory`: A directory in the repository, or `null` for the current one.
- `cancellationToken`: Stops git when it's canceled.

Exceptions:

- [`ToolException`](../../baun/toolexception/): git failed, for example outside a repository.

### GetDefaultBranch

```csharp
public static string? GetDefaultBranch(AbsolutePath? workingDirectory = null, string remote = "origin", CancellationToken cancellationToken = default)
```

Returns the default branch of `remote`, like [`GetDefaultBranchAsync`](#getdefaultbranchasync), but waits for git to exit.

Parameters:

- `workingDirectory`: A directory in the repository, or `null` for the current one.
- `remote`: The remote whose default branch to return. Defaults to `origin`.
- `cancellationToken`: Stops git when it's canceled.

Exceptions:

- [`ToolException`](../../baun/toolexception/): git failed, for example outside a repository or because the remote couldn't be reached.

### GetDefaultBranchAsync

```csharp
public static Task<string?> GetDefaultBranchAsync(AbsolutePath? workingDirectory = null, string remote = "origin", CancellationToken cancellationToken = default)
```

Returns the default branch of `remote`, such as `main`, or `null` if the repository has no such remote or the remote has no default branch. It reads the local `origin/HEAD` ref, which `git clone` sets, and asks the remote if that ref is missing, as in many CI checkouts.

Parameters:

- `workingDirectory`: A directory in the repository, or `null` for the current one.
- `remote`: The remote whose default branch to return. Defaults to `origin`.
- `cancellationToken`: Stops git when it's canceled.

Exceptions:

- [`ToolException`](../../baun/toolexception/): git failed, for example outside a repository or because the remote couldn't be reached.

### GetRemoteBranches

```csharp
public static IReadOnlyList<string> GetRemoteBranches(AbsolutePath? workingDirectory = null, string remote = "origin", CancellationToken cancellationToken = default)
```

Returns the branches of `remote` without its name, like [`GetRemoteBranchesAsync`](#getremotebranchesasync), but waits for git to exit.

Parameters:

- `workingDirectory`: A directory in the repository, or `null` for the current one.
- `remote`: The remote whose branches to return. Defaults to `origin`.
- `cancellationToken`: Stops git when it's canceled.

Exceptions:

- [`ToolException`](../../baun/toolexception/): git failed, for example outside a repository.

### GetRemoteBranchesAsync

```csharp
public static Task<IReadOnlyList<string>> GetRemoteBranchesAsync(AbsolutePath? workingDirectory = null, string remote = "origin", CancellationToken cancellationToken = default)
```

Returns the branches of `remote` without its name, such as `main` for `origin/main`, sorted by name, or an empty list if the repository has no such remote. It reads the remote-tracking branches, which `git fetch` updates, so it doesn't contact the remote.

Parameters:

- `workingDirectory`: A directory in the repository, or `null` for the current one.
- `remote`: The remote whose branches to return. Defaults to `origin`.
- `cancellationToken`: Stops git when it's canceled.

Exceptions:

- [`ToolException`](../../baun/toolexception/): git failed, for example outside a repository.

### Run(IEnumerable\<string>, AbsolutePath?, CancellationToken)

```csharp
public static ToolResult Run(IEnumerable<string> arguments, AbsolutePath? workingDirectory = null, CancellationToken cancellationToken = default)
```

Runs `git` with `arguments`, and throws if it fails. Like [`RunAsync`](#runasyncienumerablestring-absolutepath-cancellationtoken), but waits for git to exit.

Parameters:

- `arguments`: The arguments, each passed as it is, so an argument with spaces doesn't need quotes.
- `workingDirectory`: The directory to run in, or `null` for the current one.
- `cancellationToken`: Stops git when it's canceled.

Returns: What git wrote.

Exceptions:

- [`ToolException`](../../baun/toolexception/): git exited with a code other than 0.

### Run(string\[\])

```csharp
public static ToolResult Run(params string[] arguments)
```

Runs `git` with `arguments` in the current directory, and throws if it fails. Like [`RunAsync`](#runasyncstring), but waits for git to exit.

Parameters:

- `arguments`: The arguments, each passed as it is, so an argument with spaces doesn't need quotes.

Returns: What git wrote.

Exceptions:

- [`ToolException`](../../baun/toolexception/): git exited with a code other than 0.

### RunAsync(IEnumerable\<string>, AbsolutePath?, CancellationToken)

```csharp
public static Task<ToolResult> RunAsync(IEnumerable<string> arguments, AbsolutePath? workingDirectory = null, CancellationToken cancellationToken = default)
```

Runs `git` with `arguments`, and throws if it fails.

Parameters:

- `arguments`: The arguments, each passed as it is, so an argument with spaces doesn't need quotes.
- `workingDirectory`: The directory to run in, or `null` for the current one.
- `cancellationToken`: Stops git when it's canceled.

Returns: What git wrote.

Exceptions:

- [`ToolException`](../../baun/toolexception/): git exited with a code other than 0.

### RunAsync(string\[\])

```csharp
public static Task<ToolResult> RunAsync(params string[] arguments)
```

Runs `git` with `arguments` in the current directory, and throws if it fails.

Parameters:

- `arguments`: The arguments, each passed as it is, so an argument with spaces doesn't need quotes.

Returns: What git wrote.

Exceptions:

- [`ToolException`](../../baun/toolexception/): git exited with a code other than 0.

## Fields

### DefaultRemote

```csharp
public const string DefaultRemote = "origin";
```

The name of the remote that [`GetDefaultBranchAsync`](#getdefaultbranchasync) reads by default, `origin`.

### FileName

```csharp
public const string FileName = "git";
```

The file name of the tool, `git`.
