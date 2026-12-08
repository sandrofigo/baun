---
title: Migrating from NUKE
description: Move a NUKE build to baun, with a mapping of the NUKE API to its baun counterparts.
---

baun follows the same idea as [NUKE](https://github.com/nuke-build/nuke), so most targets translate one to one. Code that baun doesn't cover, such as calls to third-party tools without a baun counterpart, keeps working as plain C#, or runs through [`Tool`](../../guides/tools/).

## Set Up baun

1. Install the baun CLI:

   ```shell
   dotnet tool install --global Baun.Cli
   ```

2. `baun init` never overwrites existing build files, so move the NUKE build out of the way. Keep a copy to port your targets from:

   ```shell
   cp -r build build.cmd build.ps1 build.sh .nuke ../nuke-backup/
   git rm -r build build.cmd build.ps1 build.sh .nuke
   ```

3. Create a project build:

   ```shell
   baun init --project
   ```

   This creates `build/_build.csproj` and `build/Build.cs`, the [bootstrap scripts](../../reference/cli/#running-without-the-net-sdk) and `.baun/parameters.json`, which replaces `.nuke/parameters.json`.

4. Add the packages your build needs to `build/_build.csproj`, but not `Nuke.Common`.

## Port the Build Class

baun imports its namespaces, so the `using Nuke.*` lines go away. The build class has no base class and no `Main` method, and an attribute sets the [entry step](../../guides/concept/):

```csharp
// NUKE
class Build : NukeBuild
{
    public static int Main() => Execute<Build>(x => x.Test);

    Target Compile => _ => _
        .DependsOn(Restore)
        .Executes(() => { /* ... */ });
}

// baun
[Entry(nameof(Test))]
partial class Build
{
    Step Compile => _ => _
        .DependsOn(Restore)
        .Executes(() => { /* ... */ });
}
```

`DependsOn`, `After`, `Before`, `Triggers`, `TriggeredBy`, `OnlyWhen`, `Requires`, `ProceedAfterFailure` and `AlwaysRuns` work like in NUKE, see [Control Flow](../../guides/control-flow/).

## API Mapping

| NUKE | baun |
| --- | --- |
| `Target X => _ => _` | `Step X => _ => _` |
| `Execute<Build>(x => x.Test)` | `[Entry(nameof(Test))]` on the class |
| Build components (`interface IPack : INukeBuild`) | [Modules](../../guides/modules/): `[Module] partial class PackSteps`, used with `[Uses<PackSteps>]` |
| `[Parameter] readonly string X;` | `[Parameter] string? X;`, see [Required Parameters](../../guides/parameters/#required-parameters) |
| `[Secret]` | Not needed. Pass secrets as environment variables, never in `parameters.json` |
| `[Solution] readonly Solution Solution;` | `[Parameter] Solution Solution;` with `"Solution": "App.slnx"` in `.baun/parameters.json` |
| `[GitRepository] GitRepository Repo;` | `Git` or `GitRepository.Current`, see [git](../../tools/git/) |
| `GitRepository.Tags` | `Git.GetCurrentTags()`, `Git.GetCurrentTag()` |
| `class Configuration : Enumeration` | `sealed class Configuration(string value) : Enumeration<Configuration, string>(value)`, see [Enumerations](../../guides/enumerations/) |
| `IsServerBuild` | `IsCIBuild` |
| `Serilog.Log.Information(...)` | `Log.Information(...)`, with the same message templates |
| `DotNetBuild(s => s.SetProjectFile(x).SetConfiguration(c).EnableNoRestore())` | `DotNet.Build(s => s.Project(x).Configuration(c).NoRestore())`, see [dotnet](../../tools/dotnet/) |
| `.EnableDeterministic()`, `.SetVersion(v)` | `.Deterministic()`, `.Version(v)` |
| `DotNetRun(s => s.SetProjectFile(x).SetApplicationArguments(a))` | `DotNet.Run(s => s.Project(x).ApplicationArguments(a))` |
| Other `dotnet` commands | `DotNet.Command(s => s.WithArguments("format", "--verify-no-changes"))` |
| `GitHubActions.Instance.Token` | `GitHubActions.Token` |
| Octokit releases and asset uploads | `GitHubReleases.CreateOrUpdate(...)`, see [GitHub Releases](../../guides/ci/#github-releases) |
| Keep a Changelog parsing | `Changelog.Read().GetReleaseNotes(version)`, see [Changelog](../../guides/ci/#changelog) |

`RootDirectory`, `IsLocalBuild`, `Assert`, and paths with `/`, `CreateOrCleanDirectory()` and `GlobFiles()` keep their names.

Parameters are read from the command line, environment variables and `.baun/parameters.json`, with names that ignore case, dashes and underscores, so the environment variables of an existing CI setup usually keep working. See [Parameters](../../guides/parameters/).

On the command line, options and parameters take two dashes. NUKE also accepts one, but baun fails with `Unknown option` before any step runs. Adding the second dash is enough, as names ignore case and dashes, so `--SkipTests` works like `--skip-tests`:

| NUKE | baun |
| --- | --- |
| `build.cmd -Configuration Release` | `build.cmd --configuration Release` |
| `build.cmd -SkipTests` | `build.cmd --skip-tests` |
| `build.cmd --target Pack` | `build.cmd Pack` |

baun has no semantic version type. To parse versions from git tags, keep a package such as `NuGet.Versioning` in the build project.

## Clean Up

- **Solution:** if the solution contains the build project, keep it there, but don't build it with the solution. Otherwise, a step that builds the solution also rebuilds the build that runs it, which fails on Windows because its files are in use. In a `.slnx`, add `<Build Project="false" />` to the build project. In a `.sln`, remove the `Build.0` lines of the build project.
- **`.gitignore`:** remove `.nuke/temp/`. `.baun/.gitignore` covers the folders baun creates.
- **CI:** run `./build.sh <Step>` on Linux and macOS. Unlike NUKE's, the `build.cmd` of baun only runs on Windows.
- **Callers of the build:** search CI workflows, scripts and code that start the build for arguments with one dash, such as `-SkipTests`, and change them to two, such as `--skip-tests`.
- **GitHub token:** GitHub Actions doesn't pass `GITHUB_TOKEN` to the build by itself. Set it on the step that runs the build when the build needs it, for example for releases:

  ```yaml
  - run: ./build.sh Publish
    env:
      GITHUB_TOKEN: ${{ secrets.GITHUB_TOKEN }}
      NuGetApiKey: ${{ secrets.NUGET_API_KEY }}
  ```

## Verify

From the root of the repository, check that the steps, parameters and order are as expected, then run the build:

```shell
baun --help       # lists steps, parameters and requirements
baun --plan       # shows the steps that would run
./build.sh        # or ./build.cmd on Windows
```
