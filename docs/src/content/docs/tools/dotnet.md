---
title: dotnet
description: Run the .NET CLI from steps with typed settings.
---

`DotNet` runs the .NET CLI with typed settings: Build, Test, Pack, Publish, Restore, Clean, Run and NuGetPush. Each takes a lambda that configures the settings of the command, with a method for each option, and NuGetPush also takes the package to push:

```csharp
DotNet.Pack(s => s
    .Solution(Solution)
    .Configuration(Configuration)
    .Output(ArtifactsDirectory)
    .Version("1.2.3")
    .ContinuousIntegrationBuild());

DotNet.NuGetPush(package, s => s
    .ApiKey(NuGetApiKey)
    .Source("https://api.nuget.org/v3/index.json")
    .SkipDuplicate()
    .WithArguments("--timeout", "600"));
```

Each waits for dotnet to exit. For async code, use the async counterpart, such as `PackAsync`. Without `Project` or `Solution`, a command uses the project or solution in the working directory.

## Options

| Commands | Methods |
| --- | --- |
| `Build`, `Pack`, `Publish`, `Restore`, `Clean` | `Project`, `Solution` |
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

Each command only has the options that its `dotnet` command accepts, so `DotNet.Restore(s => s.Configuration("Release"))` doesn't compile, since `dotnet restore` has no `--configuration`.

## Building Once

To restore and build only once, give each step one job and skip that job in the steps after it with `NoRestore` and `NoBuild`:

```csharp
Step Restore => _ => _
    .Executes(() => DotNet.Restore(s => s.Solution(Solution)));

Step Compile => _ => _
    .DependsOn(Restore)
    .Executes(() => DotNet.Build(s => s
        .Solution(Solution)
        .Configuration(Configuration)
        .NoRestore()
        .Version(Version)));

Step Test => _ => _
    .DependsOn(Compile)
    .Executes(() => DotNet.Test(s => s.Solution(Solution).Configuration(Configuration).NoBuild()));

Step Pack => _ => _
    .DependsOn(Compile, Test)
    .Executes(() => DotNet.Pack(s => s
        .Solution(Solution)
        .Configuration(Configuration)
        .Output(ArtifactsDirectory)
        .NoBuild()
        .Version(Version)));
```

The tests then run against the same assemblies that are packed. With `NoBuild`, Pack doesn't compile, so properties that end up in the assemblies, such as `Version`, `FileVersion`, `AssemblyVersion`, `InformationalVersion`, `Copyright`, `Deterministic` and `ContinuousIntegrationBuild`, go on Compile. Pack still needs `Version` for the version of the packages.

Besides the options, the settings have baun's `With` methods, such as `WithArguments` for options without a method of their own and `WithAllowFailure` (see [Running Tools](../../guides/tools/#settings)). Instead of a lambda, each command also takes a settings object, such as `new DotNetPackSettings()`, which can be the base of others.

## Running an App

`DotNet.Run` runs a project with `dotnet run`, such as a tool in your repository that generates files. `Project` takes the project file or its directory, passed as `--project`, since `dotnet run` treats other arguments as the app's own. Pass those with `ApplicationArguments`:

```csharp
Step GenerateDocs => _ => _
    .Executes(() => DotNet.Run(s => s
        .Project(RootDirectory / "tools" / "DocsGenerator")
        .Configuration(Configuration)
        .Environment("DOCS_THEME", "dark")
        .ApplicationArguments("--output", RootDirectory / "docs")));
```

`ApplicationArguments` adds `--` and the arguments after it, so call it last: everything added after it goes to the app, not to `dotnet run`. To run a file-based app, such as `scripts/release.cs`, use `DotNet.Run(s => s.File("scripts/release.cs"))`.

## .NET Tools

`DotNet` has typed settings for the `dotnet tool` commands too: ToolInstall, ToolUninstall, ToolUpdate, ToolList, ToolRun, ToolRestore, ToolSearch and ToolExecute. ToolInstall, ToolUninstall and ToolExecute take the package, ToolRun the command of the tool and ToolSearch the search term. For example, to restore the tools of the local tool manifest and run one:

```csharp
Step Migrate => _ => _
    .Executes(() =>
    {
        DotNet.ToolRestore();
        DotNet.ToolRun("dotnet-ef", s => s.ToolArguments("database", "update"));
    });
```

Like `ApplicationArguments`, `ToolArguments` on ToolRun and ToolExecute adds `--` and the arguments of the tool, so call it last.

| Commands | Methods |
| --- | --- |
| `ToolInstall`, `ToolUninstall`, `ToolUpdate`, `ToolList` | `Global`, `Local`, `ToolPath` |
| `ToolInstall`, `ToolUninstall`, `ToolUpdate`, `ToolRestore` | `ToolManifest` |
| `ToolInstall`, `ToolUpdate`, `ToolExecute` | `Version`, `Source`, `Prerelease` |
| `ToolInstall`, `ToolUpdate`, `ToolRestore`, `ToolExecute` | `ConfigFile`, `AddSource`, `Verbosity`, `DisableParallel`, `IgnoreFailedSources`, `NoHttpCache`, `Interactive` |
| `ToolInstall`, `ToolUpdate` | `Framework`, `AllowDowngrade` |
| `ToolInstall`, `ToolRun`, `ToolExecute` | `AllowRollForward` |
| `ToolInstall` | `Arch`, `CreateManifestIfNeeded` |
| `ToolUpdate` | `Package`, `All` |
| `ToolList` | `Package`, `Format` (`DotNetToolListFormat.Table` or `Json`) |
| `ToolSearch` | `Detail`, `Skip`, `Take`, `Prerelease` |
| `ToolRun`, `ToolExecute` | `ToolArguments` |

## Other Commands

For commands without typed settings, `DotNet.Command` takes any arguments:

```csharp
DotNet.Command(s => s.WithArguments("format", "--verify-no-changes"));
```

## Output

All of them write the output with `DotNet.Logger`, a `DotNetLogger` by default. It writes MSBuild diagnostics as errors and warnings, such as `Program.cs(3,1): error CS1002: ; expected` and `warning NETSDK1138: ...`, and does the same for NuGet's error and warning lines. To change that, see [Tool Loggers](../../guides/tools/#tool-loggers).
