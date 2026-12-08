---
title: dotnet
description: Run the .NET CLI from steps with typed commands.
---

`DotNet` runs the .NET CLI with typed commands: Build, Test, Pack, Publish, Restore, Clean, Run and NuGetPush. They take an optional project or solution, Run only a project (see [Running an App](#running-an-app)) and NuGetPush the package to push, and have methods for their options:

```csharp
DotNet.Pack(Solution)
    .Configuration(Configuration)
    .Output(ArtifactsDirectory)
    .Version("1.2.3")
    .ContinuousIntegrationBuild()
    .Run();

DotNet.NuGetPush(package)
    .ApiKey(NuGetApiKey)
    .Source("https://api.nuget.org/v3/index.json")
    .SkipDuplicate()
    .Arguments("--timeout", "600")
    .Run();
```

`Run` waits for dotnet to exit. For async code, use `RunAsync` instead.

## Options

| Commands | Methods |
| --- | --- |
| All except `NuGetPush` | `Runtime`, `Property` (`-p:Name=Value`), `Version` (`-p:Version=...`), `FileVersion`, `AssemblyVersion`, `InformationalVersion`, `Copyright`, `Deterministic`, `ContinuousIntegrationBuild`, `Verbosity` |
| All except `Restore` and `NuGetPush` | `Configuration` |
| `Build`, `Test`, `Publish`, `Clean`, `Run` | `Framework` |
| `Build`, `Test`, `Pack`, `Publish`, `Run` | `NoRestore` |
| `Build`, `Pack`, `Publish`, `Clean` | `Output` |
| `Test`, `Pack`, `Publish`, `Run` | `NoBuild` |
| `Test` | `Solution`, `Project` (with Microsoft.Testing.Platform) |
| `Build`, `Publish`, `Run` | `SelfContained` (`--self-contained` or, with `false`, `--no-self-contained`) |
| `Run` | `Project`, `File`, `LaunchProfile`, `NoLaunchProfile`, `Device`, `ListDevices`, `Interactive`, `NoCache`, `Arch`, `Os`, `DisableBuildServers`, `ArtifactsPath`, `Environment` (`--environment Name=Value`), `ApplicationArguments` (`--` and the arguments of the app) |
| `NuGetPush` | `ApiKey`, `Source`, `SkipDuplicate` |

`Verbosity` takes a `DotNetVerbosity`: Quiet, Minimal, Normal, Detailed or Diagnostic. The version methods, `Copyright`, `Deterministic` and `ContinuousIntegrationBuild` set the MSBuild property of the same name; use the last two for deterministic release builds. `ApiKey` adds the key as a [secret](../../guides/tools/#secrets).

Each command only has the options that its `dotnet` command accepts, so `DotNet.Restore().Configuration("Release")` doesn't compile, since `dotnet restore` has no `--configuration`.

## Building Once

To restore and build only once, give each step one job and skip that job in the steps after it with `NoRestore` and `NoBuild`:

```csharp
Step Restore => _ => _
    .Executes(() => DotNet.Restore(Solution).Run());

Step Compile => _ => _
    .DependsOn(Restore)
    .Executes(() => DotNet.Build(Solution)
        .Configuration(Configuration)
        .NoRestore()
        .Version(Version)
        .Run());

Step Test => _ => _
    .DependsOn(Compile)
    .Executes(() => DotNet.Test().Solution(Solution).Configuration(Configuration).NoBuild().Run());

Step Pack => _ => _
    .DependsOn(Compile, Test)
    .Executes(() => DotNet.Pack(Solution)
        .Configuration(Configuration)
        .Output(ArtifactsDirectory)
        .NoBuild()
        .Version(Version)
        .Run());
```

The tests then run against the same assemblies that are packed. With `NoBuild`, Pack doesn't compile, so properties that end up in the assemblies, such as `Version`, `FileVersion`, `AssemblyVersion`, `InformationalVersion`, `Copyright`, `Deterministic` and `ContinuousIntegrationBuild`, go on Compile. Pack still needs `Version` for the version of the packages.

Like with `Tool.Command`, each method returns a new command. The general methods, such as `Arguments`, `Secret` and `AllowFailure`, work on typed commands too, for options without a method of their own (see [Running Tools](../../guides/tools/)).

## Running an App

`DotNet.Run` runs a project with `dotnet run`, such as a tool in your repository that generates files. It takes the project file or its directory, passed as `--project`, since `dotnet run` treats other arguments as the app's own. Pass those with `ApplicationArguments`:

```csharp
Step GenerateDocs => _ => _
    .Executes(() => DotNet.Run(RootDirectory / "tools" / "DocsGenerator")
        .Configuration(Configuration)
        .Environment("DOCS_THEME", "dark")
        .ApplicationArguments("--output", RootDirectory / "docs")
        .Run());
```

`ApplicationArguments` adds `--` and the arguments after it, so call it last: everything added after it goes to the app, not to `dotnet run`. To run a file-based app, such as `scripts/release.cs`, use `DotNet.Run().File("scripts/release.cs")`.

## Other Commands

For commands without a typed counterpart, `DotNet.Command` returns a plain command, like `Tool.Command`, that takes any arguments:

```csharp
DotNet.Command("format", "--verify-no-changes").Run();
```

## Output

All of them write the output with `DotNet.Logger`, a `DotNetLogger` by default. It writes MSBuild diagnostics as errors and warnings, such as `Program.cs(3,1): error CS1002: ; expected` and `warning NETSDK1138: ...`, and does the same for NuGet's error and warning lines. To change that, see [Tool Loggers](../../guides/tools/#tool-loggers).
