---
title: "GitRepository"
description: "A git repository, read through a directory in it: GetCurrentTagAsync, GetCurrentTagsAsync, GetDefaultBranchAsync, GetCurrentBranchAsync, GetBranchesAsync and GetRemoteBranchesAsync run git in Directory, like their counterparts on Git."
editUrl: false
---

Namespace: `Baun.Tools.Git`

```csharp
public sealed class GitRepository
```

A git repository, read through a directory in it: [`GetCurrentTagAsync`](#getcurrenttagasync), [`GetCurrentTagsAsync`](#getcurrenttagsasync), [`GetDefaultBranchAsync`](#getdefaultbranchasync), [`GetCurrentBranchAsync`](#getcurrentbranchasync), [`GetBranchesAsync`](#getbranchesasync) and [`GetRemoteBranchesAsync`](#getremotebranchesasync) run git in [`Directory`](#directory), like their counterparts on [`Git`](../../baun-tools-git/git/).

Use [`Current`](#current) for the repository of the build, or create one for another repository, such as `new GitRepository(RootDirectory / "external" / "lib")`. Creating one doesn't run git.

## Constructors

### GitRepository(AbsolutePath)

```csharp
public GitRepository(AbsolutePath directory)
```

Creates a repository that runs git in `directory`.

Parameters:

- `directory`: A directory in the repository.

Exceptions:

- `ArgumentNullException`: `directory` is `null`.

## Properties

### Current

```csharp
public static GitRepository Current { get; }
```

Gets the repository of the build: the one at [`BaunBuild.RootDirectory`](../../baun/baunbuild/#rootdirectory).

### Directory

```csharp
public AbsolutePath Directory { get; }
```

Gets the directory in the repository that git runs in.

## Methods

### GetBranches

```csharp
public IReadOnlyList<string> GetBranches(CancellationToken cancellationToken = default)
```

Returns the local branches of the repository, like [`GetBranchesAsync`](#getbranchesasync), but waits for git to exit. It's the same as [`Git.GetBranches`](../../baun-tools-git/git/#getbranches).

Parameters:

- `cancellationToken`: Stops git when it's canceled.

Exceptions:

- [`ToolException`](../../baun/toolexception/): git failed, for example because [`Directory`](#directory) isn't in a repository.

### GetBranchesAsync

```csharp
public Task<IReadOnlyList<string>> GetBranchesAsync(CancellationToken cancellationToken = default)
```

Returns the local branches of the repository, such as `main` and `feature/login`, sorted by name, or an empty list if it has none, such as before the first commit. It's the same as [`Git.GetBranchesAsync`](../../baun-tools-git/git/#getbranchesasync).

Parameters:

- `cancellationToken`: Stops git when it's canceled.

Exceptions:

- [`ToolException`](../../baun/toolexception/): git failed, for example because [`Directory`](#directory) isn't in a repository.

### GetCurrentBranch

```csharp
public string? GetCurrentBranch(CancellationToken cancellationToken = default)
```

Returns the branch that is checked out, like [`GetCurrentBranchAsync`](#getcurrentbranchasync), but waits for git to exit. It's the same as [`Git.GetCurrentBranch`](../../baun-tools-git/git/#getcurrentbranch).

Parameters:

- `cancellationToken`: Stops git when it's canceled.

Exceptions:

- [`ToolException`](../../baun/toolexception/): git failed, for example because [`Directory`](#directory) isn't in a repository.

### GetCurrentBranchAsync

```csharp
public Task<string?> GetCurrentBranchAsync(CancellationToken cancellationToken = default)
```

Returns the branch that is checked out, such as `main`, or `null` if no branch is checked out, such as when a CI server checks out a tag or a pull request. It's the same as [`Git.GetCurrentBranchAsync`](../../baun-tools-git/git/#getcurrentbranchasync).

Parameters:

- `cancellationToken`: Stops git when it's canceled.

Exceptions:

- [`ToolException`](../../baun/toolexception/): git failed, for example because [`Directory`](#directory) isn't in a repository.

### GetCurrentTag

```csharp
public string? GetCurrentTag(CancellationToken cancellationToken = default)
```

Returns the tag of the commit that is checked out, like [`GetCurrentTagAsync`](#getcurrenttagasync), but waits for git to exit. It's the same as [`Git.GetCurrentTag`](../../baun-tools-git/git/#getcurrenttag).

Parameters:

- `cancellationToken`: Stops git when it's canceled.

Exceptions:

- [`ToolException`](../../baun/toolexception/): git failed, for example because [`Directory`](#directory) isn't in a repository.

### GetCurrentTagAsync

```csharp
public Task<string?> GetCurrentTagAsync(CancellationToken cancellationToken = default)
```

Returns the tag of the commit that is checked out, such as `v1.2.3`, or `null` if it has no tag. If it has several, it returns the one with the highest version. It's the same as [`Git.GetCurrentTagAsync`](../../baun-tools-git/git/#getcurrenttagasync).

Parameters:

- `cancellationToken`: Stops git when it's canceled.

Exceptions:

- [`ToolException`](../../baun/toolexception/): git failed, for example because [`Directory`](#directory) isn't in a repository.

### GetCurrentTags

```csharp
public IReadOnlyList<string> GetCurrentTags(CancellationToken cancellationToken = default)
```

Returns all tags of the commit that is checked out, like [`GetCurrentTagsAsync`](#getcurrenttagsasync), but waits for git to exit. It's the same as [`Git.GetCurrentTags`](../../baun-tools-git/git/#getcurrenttags).

Parameters:

- `cancellationToken`: Stops git when it's canceled.

Exceptions:

- [`ToolException`](../../baun/toolexception/): git failed, for example because [`Directory`](#directory) isn't in a repository.

### GetCurrentTagsAsync

```csharp
public Task<IReadOnlyList<string>> GetCurrentTagsAsync(CancellationToken cancellationToken = default)
```

Returns all tags of the commit that is checked out, such as `v1.2.3` and `latest`, sorted by version with the highest first, or an empty list if it has no tag. It's the same as [`Git.GetCurrentTagsAsync`](../../baun-tools-git/git/#getcurrenttagsasync).

Parameters:

- `cancellationToken`: Stops git when it's canceled.

Exceptions:

- [`ToolException`](../../baun/toolexception/): git failed, for example because [`Directory`](#directory) isn't in a repository.

### GetDefaultBranch

```csharp
public string? GetDefaultBranch(string remote = "origin", CancellationToken cancellationToken = default)
```

Returns the default branch of `remote`, like [`GetDefaultBranchAsync`](#getdefaultbranchasync), but waits for git to exit. It's the same as [`Git.GetDefaultBranch`](../../baun-tools-git/git/#getdefaultbranch).

Parameters:

- `remote`: The remote whose default branch to return. Defaults to `origin`.
- `cancellationToken`: Stops git when it's canceled.

Exceptions:

- [`ToolException`](../../baun/toolexception/): git failed, for example because [`Directory`](#directory) isn't in a repository or the remote couldn't be reached.

### GetDefaultBranchAsync

```csharp
public Task<string?> GetDefaultBranchAsync(string remote = "origin", CancellationToken cancellationToken = default)
```

Returns the default branch of `remote`, such as `main`, or `null` if the repository has no such remote or the remote has no default branch. It's the same as [`Git.GetDefaultBranchAsync`](../../baun-tools-git/git/#getdefaultbranchasync).

Parameters:

- `remote`: The remote whose default branch to return. Defaults to `origin`.
- `cancellationToken`: Stops git when it's canceled.

Exceptions:

- [`ToolException`](../../baun/toolexception/): git failed, for example because [`Directory`](#directory) isn't in a repository or the remote couldn't be reached.

### GetRemoteBranches

```csharp
public IReadOnlyList<string> GetRemoteBranches(string remote = "origin", CancellationToken cancellationToken = default)
```

Returns the branches of `remote` without its name, like [`GetRemoteBranchesAsync`](#getremotebranchesasync), but waits for git to exit. It's the same as [`Git.GetRemoteBranches`](../../baun-tools-git/git/#getremotebranches).

Parameters:

- `remote`: The remote whose branches to return. Defaults to `origin`.
- `cancellationToken`: Stops git when it's canceled.

Exceptions:

- [`ToolException`](../../baun/toolexception/): git failed, for example because [`Directory`](#directory) isn't in a repository.

### GetRemoteBranchesAsync

```csharp
public Task<IReadOnlyList<string>> GetRemoteBranchesAsync(string remote = "origin", CancellationToken cancellationToken = default)
```

Returns the branches of `remote` without its name, such as `main` for `origin/main`, sorted by name, or an empty list if the repository has no such remote. It reads the remote-tracking branches, which `git fetch` updates, so it doesn't contact the remote. It's the same as [`Git.GetRemoteBranchesAsync`](../../baun-tools-git/git/#getremotebranchesasync).

Parameters:

- `remote`: The remote whose branches to return. Defaults to `origin`.
- `cancellationToken`: Stops git when it's canceled.

Exceptions:

- [`ToolException`](../../baun/toolexception/): git failed, for example because [`Directory`](#directory) isn't in a repository.
