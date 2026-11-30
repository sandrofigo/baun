---
title: git
description: Run git from steps and read information about the repository, such as its tags and branches.
---

`Git` runs git, with `Git.Command` and `Git.RunAsync` like their counterparts on `Tool` (see [Running Tools](../../guides/tools/)):

```csharp
await Git.RunAsync("fetch", "--tags");
```

## Repository Information

`Git` also reads information about the repository:

- `Git.GetCurrentTagAsync()` returns the tag of the commit that is checked out, such as v1.2.3, or null if it has none. With several tags, it returns the one with the highest version.
- `Git.GetCurrentTagsAsync()` returns all tags of the commit that is checked out, with the highest version first, or an empty list if it has none.
- `Git.GetCurrentBranchAsync()` returns the branch that is checked out, such as main, or null when no branch is checked out, such as when a CI server checks out a tag or a pull request.
- `Git.GetBranchesAsync()` returns the local branches, sorted by name, or an empty list before the first commit.
- `Git.GetRemoteBranchesAsync()` returns the branches of the remote origin, or of `remote`, without its name, from the remote-tracking branches.

They take an optional directory in the repository and a cancellation token, and throw a `ToolException` outside a repository. Each has a synchronous counterpart without `Async`, such as `Git.GetCurrentTag()` and `Git.Run(...)`, which waits for git to exit, for code that doesn't otherwise need to be async, such as a helper method. Since they run git, use them in a step rather than as a parameter's initial value. For example, to release the tag of the current commit unless `--tag` is passed:

```csharp
[Parameter("Tag to release. Defaults to the tag of the current commit")]
string? Tag;

Step Pack() => _ => _
    .Executes(async () =>
    {
        Tag ??= await Git.GetCurrentTagAsync();
        // ...
    });
```

## Tags and Branches

`GitRepository.Current` is the repository of the build, at `RootDirectory`. It reads the tags and branches of the repository:

- `GetCurrentTagAsync()` returns the tag of the commit that is checked out, with the highest version when it has several.
- `GetCurrentTagsAsync()` returns all tags of the commit that is checked out, with the highest version first.
- `GetDefaultBranchAsync()` returns the default branch of the remote origin, such as main. It reads the `origin/HEAD` ref that `git clone` sets, and asks the remote when that ref is missing, as in many CI checkouts. Pass `remote` to read another remote, such as `GetDefaultBranchAsync("upstream")`. It returns null when the repository has no such remote.
- `GetCurrentBranchAsync()` returns the branch that is checked out.
- `GetBranchesAsync()` returns the local branches, sorted by name, or an empty list before the first commit.
- `GetRemoteBranchesAsync()` returns the branches of the remote origin without its name, such as main for origin/main, sorted by name. It reads the remote-tracking branches that `git fetch` updates, so it doesn't contact the remote. Pass `remote` to read another remote. It returns an empty list when the repository has no such remote.

They run the methods of the same name on `Git` in the directory of the repository, so they only take a cancellation token, and `remote` where it applies. Like those, each has a synchronous counterpart, such as `GetCurrentTag()`. They throw a `ToolException` when the directory isn't in a repository. To read another repository, create one for a directory in it, such as `new GitRepository(RootDirectory / "external" / "lib")`. Creating one doesn't run git.

For example, to publish only from the default branch:

```csharp
Step Publish() => _ => _
    .Executes(async () =>
    {
        string? branch = await GitRepository.Current.GetCurrentBranchAsync();
        string? defaultBranch = await GitRepository.Current.GetDefaultBranchAsync();
        Assert.True(branch == defaultBranch, $"Publish from {defaultBranch}, not {branch}.");
        // ...
    });
```

## Output

`Git.Logger`, a `GitLogger` by default, writes lines of the standard error that start with `fatal:` or `error:` as errors, and lines that start with `warning:` as warnings. Other lines, such as progress and hints, which git also writes to its standard error, are written as Debug. To change that, see [Tool Loggers](../../guides/tools/#tool-loggers).
