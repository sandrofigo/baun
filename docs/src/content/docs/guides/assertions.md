---
title: Assertions
description: Check values in steps with Assert and fail a step on purpose.
---

`Assert` checks values in a step and fails the step when a check doesn't hold, such as a version that isn't set or a package that wasn't built. `Assert.Fail` fails the step on purpose:

```csharp
Step Publish() => _ => _
    .DependsOn(Pack)
    .Executes(async () =>
    {
        Assert.NotEmpty(Version);
        AbsolutePath package = Assert.FileExists(OutputDirectory / $"App.{Version}.nupkg");

        ToolResult status = await Git.RunAsync("status", "--porcelain");
        Assert.Empty(status.StandardOutput, "The working tree has uncommitted changes");

        await DotNet.NuGetPush(package).RunAsync();
    });
```

A failed check writes its message as an error, without a stack trace, and the step fails:

```text
14:03:52 ERR Assertion failed: Version is empty
14:03:52 ERR Step Publish failed
```

## Checks

Every check has a counterpart that checks the opposite:

| Check | Fails when | Counterpart |
| --- | --- | --- |
| `True(condition)` | the condition is false | `False(condition)` |
| `NotNull(value)` | the value is `null` | `Null(value)` |
| `NotEmpty(text)` | the text is `null`, empty or only white space | `Empty(text)` |
| `NotEmpty(collection)` | the collection is `null` or has no items | `Empty(collection)` |
| `FileExists(path)` | there is no file at the path | `FileDoesNotExist(path)` |
| `DirectoryExists(path)` | there is no directory at the path | `DirectoryDoesNotExist(path)` |

The default message names the checked expression or path, such as `Assertion failed: IsCIBuild is false`. Pass a message to use instead:

```csharp
Assert.True(IsCIBuild, "Releases only run in CI");
```

`NotNull`, `NotEmpty`, `FileExists`, `DirectoryExists` and their counterparts for paths return what they checked, so a check can stand where the value is used. After `NotNull` and `NotEmpty`, the compiler also knows that the value isn't `null`.

## Failing a Step

`Assert.Fail(message)` always fails the step with the message, for a failure no check covers:

```csharp
if (Changelog.Read().Unreleased is null)
{
    Assert.Fail("CHANGELOG.md has no Unreleased section");
}
```

`Assert.Fail<T>(message)` does the same where a value is expected:

```csharp
string tag = GitHubActions.Tag ?? Assert.Fail<string>("No tag to release");
```

A failed assertion is a failure like any other: it stops the build unless the step has [`ProceedAfterFailure`](../../guides/control-flow/#failures), and steps with `AlwaysRuns` still run. In a [hook](../../guides/hooks/), it fails the hook with its message only. It throws an `AssertionException`, so code that catches exceptions can tell it apart.
