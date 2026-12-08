---
title: Running Tools
description: Run command-line tools such as dotnet and git from steps.
---

`Tool.Run` runs a command-line tool, writes it and its output to the log, and fails the step if the tool fails. A lambda configures its settings:

```csharp
Step Release => _ => _
    .DependsOn(Pack)
    .Executes(() =>
    {
        Tool.Run("gh", s => s.WithArguments("release", "create", Tag, "--generate-notes"));
    });
```

Every method on this page has an async counterpart, such as `Tool.RunAsync`, for async code.

For [dotnet](../../tools/dotnet/) and [git](../../tools/git/), baun has typed settings with a method for each option.

## Settings

Methods that start with `With` are baun's. Every other method of typed settings adds an argument of the tool, so their names never clash:

| Method | Purpose |
| --- | --- |
| `WithArguments` | Adds arguments, in place |
| `WithSecret` | Adds an argument that is logged as `***` (see [Secrets](#secrets)) |
| `WithWorkingDirectory` | The directory to run the tool in |
| `WithEnvironmentVariable`, `WithSecretEnvironmentVariable` | See [Environment Variables](#environment-variables) |
| `WithAllowFailure` | See [Exit Codes](#exit-codes) |
| `WithLogger` | See [Tool Loggers](#tool-loggers) |

The arguments are added in the order of the calls. Settings are immutable: each method returns a copy, so instead of a lambda, you can pass a settings object, and use one as the base of others:

```csharp
ToolSettings gh = new ToolSettings("gh").WithWorkingDirectory(RootDirectory);

Tool.Run(gh.WithArguments("release", "view", tag));
Tool.Run(gh.WithArguments("release", "upload", tag, package));
```

`ToString` returns the command as it's logged.

## Output

baun writes the command as an Information message, followed by the output of the tool: each line of its standard output as a Debug message, and each line of its standard error as a warning, because many tools write progress there:

```text
14:03:52 INF › gh release view v1.2.3
```

To change the level of the lines, use a [tool logger](#tool-loggers).

## Arguments and Results

Each argument is passed as it is, so an argument with spaces, such as a path, doesn't need quotes. Each method also takes a cancellation token, such as the one of the [step](../../guides/concept/#cancellation), which stops the tool along with the processes it started.

The result has the exit code and the lines of the standard output and standard error, so you can use what a tool writes:

```csharp
ToolResult result = Git.Command(s => s.WithArguments("rev-parse", "HEAD"));
string commit = result.StandardOutput[0];
```

## Secrets

`WithSecret` adds an argument, such as an API key, that is passed to the tool as it is, but written to the log as `***`, both in the command and in the output of the tool:

```csharp
Tool.Run("dotnet", s => s
    .WithArguments("nuget", "push", package, "--api-key")
    .WithSecret(NuGetApiKey));
// 14:03:52 INF › dotnet nuget push App.1.0.0.nupkg --api-key ***
```

The result still has the output as the tool wrote it, including secrets. For a secret in an environment variable, use [`WithSecretEnvironmentVariable`](#environment-variables).

## Environment Variables

`WithEnvironmentVariable` sets an environment variable for the tool, on top of the variables it inherits from the build. Setting the same variable again replaces its value, and `null` removes a variable the tool would inherit. `WithSecretEnvironmentVariable` sets a secret, such as a token, that is written to the log as `***` in the output of the tool:

```csharp
Tool.Run("gh", s => s
    .WithArguments("release", "create", tag)
    .WithEnvironmentVariable("GH_PROMPT_DISABLED", "1")
    .WithSecretEnvironmentVariable("GH_TOKEN", GitHubToken));
```

Environment variables aren't written to the log with the command.

## Exit Codes

If the tool exits with a code other than 0, it throws a `ToolException`, which fails the step. Its message names the tool and the exit code, such as "dotnet failed with exit code 1.", and its `Result` has what the tool wrote.

Some tools answer with their exit code. For example, `git diff --quiet` exits with 1 when there are unstaged changes. `WithAllowFailure` returns the result for any exit code instead of throwing:

```csharp
ToolResult diff = Git.Command(s => s.WithArguments("diff", "--quiet").WithAllowFailure());
bool hasUnstagedChanges = diff.ExitCode != 0;
```

## Tools That Can't Start

A tool that can't be started, such as one that isn't in the PATH, throws an `InvalidOperationException` that says why, also with `WithAllowFailure`.

## Tool Loggers

Each line a tool writes goes to a `ToolLogger`, which picks its level. The default one writes the standard output as Debug and the standard error as Warning. The [dotnet](../../tools/dotnet/#output) and [git](../../tools/git/#output) tools come with loggers of their own that write errors and warnings of the tool as Error and Warning messages.

To change how a tool's output is logged, derive from `ToolLogger`, or from a tool's logger such as `DotNetLogger`, and override `GetLevel`. Call the base method for the lines you don't handle. To skip or change lines, override `Write` instead:

```csharp
class TestLogger : DotNetLogger
{
    protected override LogLevel GetLevel(ToolOutputLine line) =>
        line.Text.StartsWith("failed ") ? LogLevel.Error : base.GetLevel(line);
}
```

Use it for one command with `WithLogger`, or for every command of a tool with its `Logger` property, such as `DotNet.Logger`, `Git.Logger` or `Tool.Logger`:

```csharp
DotNet.Test(s => s.Solution(Solution).WithLogger(new TestLogger()));

DotNet.Logger = new TestLogger();
```

Each line has the stream it comes from, standard output or standard error, and its text, with secrets as `***`. The two streams are read at the same time, so a logger can be called from two threads at once: keep it without state, or make it thread-safe.

## Typed Settings for Other Tools

To give another tool typed settings like [`DotNet`](../../tools/dotnet/), derive from `ToolSettings<TSelf>`, with your settings as the type argument. Pass the tool and its command to the base constructor, add methods that call `WithArguments`, and run the settings with `Tool.Run`:

```csharp
class GhReleaseCreateSettings(string tag) : ToolSettings<GhReleaseCreateSettings>("gh", "release", "create", tag)
{
    public GhReleaseCreateSettings Title(string title) => WithArguments("--title", title);

    public GhReleaseCreateSettings Draft() => WithArguments("--draft");
}

static class Gh
{
    public static ToolResult ReleaseCreate(string tag, Func<GhReleaseCreateSettings, GhReleaseCreateSettings> configure) =>
        Tool.Run(configure(new GhReleaseCreateSettings(tag)));
}
```

```csharp
Gh.ReleaseCreate("v1.2.3", s => s.Title("1.2.3").Draft());
```

Your settings get the `With` methods from the base class. These are the only names it takes, so your methods can be named after any command or option of the tool, such as `Run` or `Logger`.
