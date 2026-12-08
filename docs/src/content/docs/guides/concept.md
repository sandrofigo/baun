---
title: Concept
description: Steps, dependencies, the entry step, how a run works and sharing values between steps.
---

A baun build is a small build project that sits next to your code, or, for small builds, a single C# file, `Build.cs`. Inside it you declare **steps**, which are named units of work, and how they depend on each other. baun works out the execution order and runs only the steps that are needed.

```csharp
[Entry(nameof(Test))]
partial class Build
{
    Step Clean => _ => _
        .Executes(() =>
        {
            // delete output directories
        });

    Step Compile => _ => _
        .DependsOn(Clean)
        .Executes(() =>
        {
            DotNet.Build();
        });

    Step Test => _ => _
        .DependsOn(Compile)
        .Executes(() =>
        {
            DotNet.Test();
        });
}
```

## Steps

The partial class `Build` holds the steps, and each step is a property of type `Step`. A step's name is its property name, and steps refer to each other through these properties, so the compiler catches a misspelled or missing dependency, and renaming works like for any other property.

A step returns a lambda that configures it through the builder `_`. Put each call on its own line, so a step reads from top to bottom: its name, its dependencies, then its work. IntelliSense lists every option after `_.`:

- `DependsOn` names the steps that run first.
- `Executes` sets the work of the step, as a synchronous or an async lambda. It can take a cancellation token, which is canceled when the build is (see [Cancellation](#cancellation)).
- `Requires` names values the step needs, such as an API key (see [Step Requirements](../../guides/parameters/#step-requirements)).
- `OnlyWhen`, `After`, `Before`, `Triggers`, `TriggeredBy`, `ProceedAfterFailure` and `AlwaysRuns` control when and in which order steps run (see [Control Flow](../../guides/control-flow/)).

To share steps and parameters between builds, put them in a [module](../../guides/modules/).

## Grouping Steps

A step without `Executes` is a group: it only runs its dependencies, so you can run several steps under one name:

```csharp
Step Ci => _ => _
    .DependsOn(Compile, Test, Pack);
```

`baun Ci` runs `Compile`, `Test` and `Pack`. A group has no work of its own, so it doesn't appear in the summary unless it fails. A group can be the entry step, and other steps can depend on it like on any other step.

## The Entry Step

The `[Entry]` attribute on the build class names the step that runs when you don't name a step on the command line. Use `nameof`, so the compiler checks the name and renaming the step updates it.

## How a Run Works

When you run `baun Pack`, baun:

1. Applies the [configuration](../../customization/configuration/) of the build, if it has one.
2. Sets the [parameters](../../guides/parameters/) from the command line, environment variables and `parameters.json`.
3. Works out the steps to run: the named steps, or the entry step, with their dependencies and the steps they [trigger](../../guides/control-flow/#triggers).
4. Checks the [requirements](../../guides/parameters/#step-requirements) of these steps, so a missing value can't stop the build halfway.
5. Runs the steps one at a time, each once.
6. Writes a summary and exits with code 0 when every step succeeded, or 1 when the build failed, so a CI server sees the result.

Because the parameters are set first, a step's configuration, such as `OnlyWhen` or `Requires`, can already use them. A mistake found before the steps run, such as an unknown step, an invalid parameter value or a circular dependency, fails the build before any step runs. [Hooks](../../guides/hooks/) run code at points of this sequence.

A step runs after its dependencies, which run in the order `DependsOn` lists them. Steps named together, such as `baun Test Pack`, run in the order you name them, unless one depends on the other. To order steps that don't depend on each other, use [`After` and `Before`](../../guides/control-flow/#ordering). `baun --plan` shows the order without running anything (see [Viewing the Plan](../../reference/cli/#viewing-the-plan)).

## Cancellation

Ctrl+C cancels the build. The running step gets a canceled token, and the summary shows it as `Canceled` and ends with `Build canceled`. No further step runs, not even one that [always runs](../../guides/control-flow/#failures). Pressing Ctrl+C again stops the build at once. In CI, `SIGTERM` cancels the build too. A canceled build fails.

To stop a tool when the build is canceled, let `Executes` take the token and pass it on:

```csharp
Step Test => _ => _
    .Executes(ct => DotNet.Test(s => s.Solution(Solution), ct));
```
## Sharing Values Between Steps

All steps of a run work on the same build instance, so a step can store a value in a field for the steps after it:

```csharp
string Version = "0.0.0";

Step SetVersion => _ => _
    .Executes(() =>
    {
        if (GitRepository.Current.GetCurrentTag() is { } tag)
        {
            Version = tag.TrimStart('v');
        }
    });

Step Pack => _ => _
    .DependsOn(SetVersion)
    .Executes(() =>
    {
        DotNet.Pack(s => s.Version(Version));
    });
```

Make the step that reads the value depend on the step that sets it, because only then does `baun Pack` run both, in the right order. For values that need no work, such as a path, use a property instead: `AbsolutePath ArtifactsDirectory => RootDirectory / "artifacts";`.

## The Source Generator

baun includes a source generator that completes the build class at compile time: it registers every property of type `Step`, so you never register anything by hand. It also reports mistakes as compiler errors, such as a build class that isn't partial or an entry attribute that doesn't name a step. The [Diagnostics](../../reference/diagnostics/) page lists them all.

## Namespaces

The Baun package imports its namespaces automatically, so a build never needs using directives for baun itself:

| Namespace | Contains |
| --- | --- |
| `Baun` | Steps, parameters, hooks, paths, assertions and running tools |
| `Baun.CI` and its sub-namespaces | CI providers, GitHub Actions, GitHub releases and changelogs |
| `Baun.Logging` | `Log` and `LogLevel` |
| `Baun.Tools.DotNet` | The `DotNet` tool, `Solution` and `Project` |
| `Baun.Tools.Git` | The `Git` tool and `GitRepository` |

## Custom Entry Point

You don't write an entry point: when a build has no top-level statements and no `Main` method, the source generator adds one that runs the build class. To run code before or after the build, write the entry point yourself with `BaunBuild.RunAsync`:

```csharp
Log.Information("Starting");
await BaunBuild.RunAsync<Build>();

[Entry(nameof(Test))]
partial class Build
{
    // ...
}
```

To run code at points of the build itself, such as when a step fails, use [hooks](../../guides/hooks/) instead.
