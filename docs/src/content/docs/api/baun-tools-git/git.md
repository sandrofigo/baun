---
title: "Git"
description: "Runs git and reads information about the repository, such as GetCurrentTagAsync, GetCurrentTagsAsync, GetCurrentBranchAsync, GetBranchesAsync, GetRemoteBranchesAsync and GetDefaultBranchAsync."
editUrl: false
---

Namespace: `Baun.Tools.Git`

```csharp
public static class Git
```

Runs `git` and reads information about the repository, such as [`GetCurrentTagAsync`](#getcurrenttagasync), [`GetCurrentTagsAsync`](#getcurrenttagsasync), [`GetCurrentBranchAsync`](#getcurrentbranchasync), [`GetBranchesAsync`](#getbranchesasync), [`GetRemoteBranchesAsync`](#getremotebranchesasync) and [`GetDefaultBranchAsync`](#getdefaultbranchasync). The output of git is written with [`Logger`](#logger), which logs git's errors and warnings as errors and warnings.

## Properties

### Logger

```csharp
public static ToolLogger Logger { get; set; }
```

Gets or sets the logger that writes the output of `git`, unless the settings of a command set one with [`ToolSettings<TSelf>.WithLogger`](../../baun/toolsettings-1/#withlogger). Defaults to a [`GitLogger`](../../baun-tools-git/gitlogger/). Set it to a class derived from [`GitLogger`](../../baun-tools-git/gitlogger/) to change how the output of all `git` commands is logged.

## Methods

### Command

```csharp
public static ToolResult Command(Func<ToolSettings, ToolSettings> configure, CancellationToken cancellationToken = default)
```

Runs `git` with the arguments that `configure` adds, such as `s => s.WithArguments("fetch", "--tags")`. Like [`CommandAsync`](#commandasync), but waits for `git` to exit.

Parameters:

- `configure`: Configures the settings.
- `cancellationToken`: Stops `git` and the processes it started when canceled.

Returns: The exit code and output of `git`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `git` exited with a code other than 0, and failure isn't allowed.

### CommandAsync

```csharp
public static Task<ToolResult> CommandAsync(Func<ToolSettings, ToolSettings> configure, CancellationToken cancellationToken = default)
```

Runs `git` with the arguments that `configure` adds, such as `s => s.WithArguments("fetch", "--tags")`.

Parameters:

- `configure`: Configures the settings.
- `cancellationToken`: Stops `git` and the processes it started when canceled.

Returns: The exit code and output of `git`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `git` exited with a code other than 0, and failure isn't allowed.

### GetBranches

```csharp
public static IReadOnlyList<string> GetBranches(AbsolutePath? workingDirectory = null, CancellationToken cancellationToken = default)
```

Returns the local branches of the repository, like [`GetBranchesAsync`](#getbranchesasync), but waits for git to exit.

Parameters:

- `workingDirectory`: A directory in the repository, or `null` for the current one.
- `cancellationToken`: A token to cancel the operation, which stops git.

Exceptions:

- [`ToolException`](../../baun/toolexception/): git failed, for example outside a repository.

### GetBranchesAsync

```csharp
public static Task<IReadOnlyList<string>> GetBranchesAsync(AbsolutePath? workingDirectory = null, CancellationToken cancellationToken = default)
```

Returns the local branches of the repository, such as `main` and `feature/login`, sorted by name, or an empty list if it has none, such as before the first commit.

Parameters:

- `workingDirectory`: A directory in the repository, or `null` for the current one.
- `cancellationToken`: A token to cancel the operation, which stops git.

Exceptions:

- [`ToolException`](../../baun/toolexception/): git failed, for example outside a repository.

### GetCurrentBranch

```csharp
public static string? GetCurrentBranch(AbsolutePath? workingDirectory = null, CancellationToken cancellationToken = default)
```

Returns the branch that is checked out, like [`GetCurrentBranchAsync`](#getcurrentbranchasync), but waits for git to exit.

Parameters:

- `workingDirectory`: A directory in the repository, or `null` for the current one.
- `cancellationToken`: A token to cancel the operation, which stops git.

Exceptions:

- [`ToolException`](../../baun/toolexception/): git failed, for example outside a repository.

### GetCurrentBranchAsync

```csharp
public static Task<string?> GetCurrentBranchAsync(AbsolutePath? workingDirectory = null, CancellationToken cancellationToken = default)
```

Returns the branch that is checked out, such as `main`, or `null` if no branch is checked out, such as when a CI server checks out a tag or a pull request.

Parameters:

- `workingDirectory`: A directory in the repository, or `null` for the current one.
- `cancellationToken`: A token to cancel the operation, which stops git.

Exceptions:

- [`ToolException`](../../baun/toolexception/): git failed, for example outside a repository.

### GetCurrentTag

```csharp
public static string? GetCurrentTag(AbsolutePath? workingDirectory = null, CancellationToken cancellationToken = default)
```

Returns the tag of the commit that is checked out, like [`GetCurrentTagAsync`](#getcurrenttagasync), but waits for git to exit.

Parameters:

- `workingDirectory`: A directory in the repository, or `null` for the current one.
- `cancellationToken`: A token to cancel the operation, which stops git.

Exceptions:

- [`ToolException`](../../baun/toolexception/): git failed, for example outside a repository.

### GetCurrentTagAsync

```csharp
public static Task<string?> GetCurrentTagAsync(AbsolutePath? workingDirectory = null, CancellationToken cancellationToken = default)
```

Returns the tag of the commit that is checked out, such as `v1.2.3`, or `null` if it has no tag. If it has several, it returns the one with the highest version.

Parameters:

- `workingDirectory`: A directory in the repository, or `null` for the current one.
- `cancellationToken`: A token to cancel the operation, which stops git.

Exceptions:

- [`ToolException`](../../baun/toolexception/): git failed, for example outside a repository.

### GetCurrentTags

```csharp
public static IReadOnlyList<string> GetCurrentTags(AbsolutePath? workingDirectory = null, CancellationToken cancellationToken = default)
```

Returns all tags of the commit that is checked out, like [`GetCurrentTagsAsync`](#getcurrenttagsasync), but waits for git to exit.

Parameters:

- `workingDirectory`: A directory in the repository, or `null` for the current one.
- `cancellationToken`: A token to cancel the operation, which stops git.

Exceptions:

- [`ToolException`](../../baun/toolexception/): git failed, for example outside a repository.

### GetCurrentTagsAsync

```csharp
public static Task<IReadOnlyList<string>> GetCurrentTagsAsync(AbsolutePath? workingDirectory = null, CancellationToken cancellationToken = default)
```

Returns all tags of the commit that is checked out, such as `v1.2.3` and `latest`, sorted by version with the highest first, or an empty list if it has no tag.

Parameters:

- `workingDirectory`: A directory in the repository, or `null` for the current one.
- `cancellationToken`: A token to cancel the operation, which stops git.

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
- `cancellationToken`: A token to cancel the operation, which stops git.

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
- `cancellationToken`: A token to cancel the operation, which stops git.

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
- `cancellationToken`: A token to cancel the operation, which stops git.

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
- `cancellationToken`: A token to cancel the operation, which stops git.

Exceptions:

- [`ToolException`](../../baun/toolexception/): git failed, for example outside a repository.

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
