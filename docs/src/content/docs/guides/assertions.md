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
        Assert.NotNullOrWhiteSpace(Version);
        AbsolutePath package = Assert.FileExists(OutputDirectory / $"App.{Version}.nupkg");

        ToolResult status = await Git.RunAsync("status", "--porcelain");
        Assert.NullOrWhiteSpace(status.StandardOutput, "The working tree has uncommitted changes");

        await DotNet.NuGetPush(package).RunAsync();
    });
```

A failed check writes its message as an error, without a stack trace, and the step fails:

```text
14:03:52 ERR Assertion failed: Version is null
14:03:52 ERR Step Publish failed
```

## Checks

Every check has a counterpart that checks the opposite:

| Check | Fails when | Counterpart |
| --- | --- | --- |
| `True(condition)` | the condition is false | `False(condition)` |
| `NotNull(value)` | the value is `null` | `Null(value)` |
| `NotNullOrWhiteSpace(text)` | the text is `null`, empty or only white space | `NullOrWhiteSpace(text)` |
| `NotNullOrEmpty(text)` | the text is `null` or empty | `NullOrEmpty(text)` |
| `NotEmpty(text)` | the text is empty | `Empty(text)` |
| `NotNullOrEmpty(collection)` | the collection is `null` or has no items | `NullOrEmpty(collection)` |
| `NotEmpty(collection)` | the collection has no items | `Empty(collection)` |
| `FileExists(path)` | there is no file at the path | `FileDoesNotExist(path)` |
| `DirectoryExists(path)` | there is no directory at the path | `DirectoryDoesNotExist(path)` |

The default message names the checked expression or path, such as `Assertion failed: IsCIBuild is false`. Pass a message to use instead:

```csharp
Assert.True(IsCIBuild, "Releases only run in CI");
```

The `Not` checks, `FileExists`, `DirectoryExists` and their counterparts for paths return what they checked, so a check can stand where the value is used. After a `Not` check, the compiler also knows that the value isn't `null`.

## Null, Empty and White Space

The names of the checks on text and collections say exactly what they check:

- Empty means no characters or no items. Text of only white space isn't empty; only the `WhiteSpace` checks treat it like empty text.
- Checks with `Null` in their name accept a value that can be `null`, such as a `string?` parameter.
- Checks without `Null` in their name, `NotEmpty` and `Empty`, are for values that can't be `null`. Called with a value that can be, they give a compiler warning, and a `null` fails the step.

```csharp
string? version = Version;

Assert.NotNullOrEmpty(version); // fails on null or ""
Assert.NotEmpty(version);       // warning: version can be null
```

## Extension Methods

Text and collections also have checks as extension methods. The `Is` methods return whether the check holds, and the `Not` methods return the value and fail the step like the `Assert` checks of the same name:

```csharp
string version = Version.NotNullOrWhiteSpace();
var packages = OutputDirectory.GlobFiles("*.nupkg").NotEmpty("No packages to publish");

if (ReleaseNotes.IsNullOrEmpty())
{
    // ...
}
```

| Check | Fails when | Returns whether |
| --- | --- | --- |
| `text.NotNullOrWhiteSpace()` | the text is `null`, empty or only white space | `text.IsNullOrWhiteSpace()` |
| `text.NotNullOrEmpty()` | the text is `null` or empty | `text.IsNullOrEmpty()` |
| `text.NotEmpty()` | the text is empty | `text.IsEmpty()` |
| `collection.NotNullOrEmpty()` | the collection is `null` or has no items | `collection.IsNullOrEmpty()` |
| `collection.NotEmpty()` | the collection has no items | `collection.IsEmpty()` |

They follow the same rules for `null`: `NotNullOrWhiteSpace` and `NotNullOrEmpty` turn a `string?` into a `string`, or a nullable collection into one that isn't `null`. `NotEmpty` and `IsEmpty` are for values that can't be `null`; on `null`, `NotEmpty` fails the step and `IsEmpty` throws an `ArgumentNullException`, like `Enumerable.Any`. The checks on collections only read the first item, so a lazy collection isn't enumerated to the end.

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
