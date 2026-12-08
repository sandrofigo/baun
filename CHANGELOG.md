# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Added

- A warning (`BAUN023`) for private parameters the build never uses, which the IDE shows faded like other unused members. baun sets every parameter, so the IDE's own unused member rules never report one.

### Changed

- `baun --version` in a build shows the version of the tool before the version of baun the build uses.

## [0.14.0] - 2026-12-08

### Added

- `DotNet.Run` runs `dotnet run` with typed settings, with `ApplicationArguments` for the arguments of the app.
- `DotNet.ToolInstall`, `ToolUninstall`, `ToolUpdate`, `ToolList`, `ToolRun`, `ToolRestore`, `ToolSearch` and `ToolExecute` run the `dotnet tool` commands with typed settings.
- `AbsolutePath.NameWithoutExtension` returns the name of a file without its extension.
- Ctrl+C cancels the build: `Executes` can take a cancellation token, such as `.Executes(ct => DotNet.Build(cancellationToken: ct))`, which is canceled on Ctrl+C or `SIGTERM`, and no further step runs. The summary shows the running step as `Canceled`, a new `StepStatus`, and ends with `Build canceled`. `BuildSummaryContext.Canceled` tells custom summaries. A second Ctrl+C stops the build at once.

### Changed

- Tools run with typed settings, configured in a lambda or passed as an object, instead of commands: `DotNet.Pack(Solution).NoBuild().Run()` is now `DotNet.Pack(s => s.Solution(Solution).NoBuild())`, and each command has an async counterpart, such as `DotNet.PackAsync`. `DotNet.NuGetPush` takes the package and the lambda. The project or solution of Build, Pack, Publish, Restore and Clean is set with `Project` or `Solution`, and the project of Run with `Project`.
- Methods of the settings that start with `With` are baun's, so all other names are free for options of the tool: `Arguments`, `Secret`, `WorkingDirectory`, `EnvironmentVariable`, `SecretEnvironmentVariable`, `Logger` and `AllowFailure` are now `WithArguments`, `WithSecret` and so on, and the arguments are added in the order of the calls.
- `ToolCommand` and `ToolCommand<TSelf>` are now `ToolSettings` and `ToolSettings<TSelf>`, and the typed commands, such as `DotNetPackCommand`, are now settings, such as `DotNetPackSettings`. Typed settings of other tools run with `Tool.Run(settings)`.
- `Tool.Run(fileName, arguments)` is now `Tool.Run(fileName, s => s.WithArguments(arguments))`, which replaces `Tool.Command(fileName)` too, and `DotNet.Command` and `Git.Command` take a lambda, such as `DotNet.Command(s => s.WithArguments("format"))`.
- The tool's logger, such as `DotNet.Logger`, is read when the command runs, not when its settings are created.

### Removed

- `DotNet.Run`, `DotNet.RunAsync`, `Git.Run` and `Git.RunAsync` with raw arguments, since `DotNet.Run` now means `dotnet run`. Run other commands with `DotNet.Command` and `Git.Command`, such as `DotNet.Command(s => s.WithArguments("format"))`.
- The project or solution argument of `DotNet.Test`. Use `Project` or `Solution` with Microsoft.Testing.Platform, or `WithArguments` with VSTest.

## [0.13.0] - 2026-12-08

### Added

- `IConfigureBuild` configures a build with a `BaunConfiguration`, which can be shared between builds as extension methods.
- `BaunConfiguration.Logging` sets the default minimum level, the output template of log lines, the step headings and further Serilog settings, such as sinks.
- Step headings can be customized with `StepHeader`, with the built-in `StepHeaders.Box`, `StepHeaders.Underline` and `StepHeaders.Line` or a method that writes the heading itself.
- The summary and the result line at the end of a run can be customized with `Summary` and `ResultLine`, which get the result of each step, or left out.
- Hooks can be added in the configuration with `OnStepFailed`, `OnBuildFailed` and the other `On...` methods, next to the hook interfaces.
- Modules share steps, parameters and their dependencies between builds: a `[Module]` class is plugged into a build with `[Uses<T>]`, its steps and parameters are named with its prefix, such as `baun DotNet.Test --dotnet.configuration Release`, and `[Link]` passes the value of a build parameter to module parameters. `[Entry]` on the build class can name a step of a module, such as `[Entry(nameof(DotNetSteps.Test))]`. Mistakes with modules are reported as BAUN015 to BAUN022.

### Changed

- Step headings and the Errors and Warnings heading in the console are written in a box with rounded corners, so they stand out in the log.

## [0.12.2] - 2026-11-30

### Changed

- `baun init` excludes the build project from the build of the solution it adds it to, so a step that builds the solution doesn't rebuild the build that runs it, which fails on Windows while the build's files are in use.

## [0.12.1] - 2026-11-30

### Changed

- `baun init` turns off the suggestion of ReSharper and Rider to make private members static in project builds, since steps must be instance properties. In an existing build, run `baun init` to update its IDE settings.

## [0.12.0] - 2026-11-30

### Added

- A static step is the error BAUN014, instead of being ignored.

### Changed

- Steps no longer get the suggestion CA1822 to mark them as static, since steps must be instance properties.

## [0.11.0] - 2026-11-30

### Added

- Added synchronous counterparts of `Tool.RunAsync`, `DotNet.RunAsync`, the `RunAsync` of tool commands and typed commands, and the methods of `GitHubReleases`, such as `Tool.Run`, `DotNet.Build().Run()` and `GitHubReleases.Get`, which wait for them to finish, for code that doesn't otherwise need to be async.
- Added `Format`, `IsFormatted` and `IsValid` to `Changelog`, which format a changelog file as Keep a Changelog does and check whether it is formatted or valid, and `FormatText`, `IsFormattedText` and `IsValidText`, which do the same for text.

### Changed

- Steps are properties instead of methods, such as `Step Compile => _ => _`. A method that returns a `Step` is the error BAUN013. `DependsOn`, `After`, `Before`, `Triggers` and `TriggeredBy` take `Step` values. To migrate, remove the `()` after each step's name.
- The bootstrap scripts install the .NET SDK into `.baun/dotnet` instead of `.dotnet`, and `baun init` ignores it in `.baun/.gitignore` instead of adding `.dotnet/` to `.gitignore`. In an existing build, run `baun init`, then delete the `.dotnet` folder and its line in `.gitignore`.

## [0.10.0] - 2026-11-30

### Added

- Builds repeat their warnings and errors before the summary, so failures are easy to find in long logs. The warnings come first and the errors last, each with the step that wrote it. Identical messages of a step are repeated once, exceptions only with their type and message, and on CI they're written in a log group named Errors and Warnings.
- Added `SetOutput`, `SetEnvironmentVariable` and `AppendStepSummary` to `GitHubActions`, which write to `GITHUB_OUTPUT`, `GITHUB_ENV` and `GITHUB_STEP_SUMMARY`, with values of several lines, and the paths `OutputFile` and `EnvironmentFile`. They throw an `InvalidOperationException` outside GitHub Actions.
- Added `Assert` with `True`/`False`, `NotNull`/`Null`, `NotNullOrWhiteSpace`/`NullOrWhiteSpace` for text, `NotNullOrEmpty`/`NullOrEmpty` and `NotEmpty`/`Empty` for text and collections, `FileExists`/`FileDoesNotExist`, `DirectoryExists`/`DirectoryDoesNotExist` and `Fail`, which fail the step with a message and no stack trace. The default message names the checked expression. Empty means no characters or items, and `NotEmpty`/`Empty` are for values that can't be `null`.
- Added the extension methods `IsNullOrWhiteSpace`, `IsNullOrEmpty` and `IsEmpty` on text, and `IsNullOrEmpty` and `IsEmpty` on collections, which return whether the check holds. Their counterparts `NotNullOrWhiteSpace`, `NotNullOrEmpty` and `NotEmpty` return the checked value and fail the step like the `Assert` checks of the same name.
- Added `EnvironmentVariable` and `SecretEnvironmentVariable` to tool commands, which set an environment variable for the tool, or remove an inherited one with `null`. A secret value is written to the log as `***` in the output of the tool. They work on typed commands too.
- Added `ContinuousIntegrationBuild` to the `DotNet` commands that run MSBuild, which sets `-p:ContinuousIntegrationBuild=true` for deterministic builds, such as for a release.
- Added `FileVersion`, `AssemblyVersion`, `InformationalVersion`, `Copyright` and `Deterministic` to the `DotNet` commands that run MSBuild, which set the MSBuild properties of the same name.
- Added `SelfContained` to the `DotNet` command `Build`, like on `Publish`.
- Added `Output` to the `DotNet` command `Clean`, the directory with the built files to clean.
- Added `ReadAllText`, `ReadAllLines`, `WriteAllText`, `WriteAllLines`, `AppendAllText` and `AppendAllLines` to `AbsolutePath`, which create the parent directories when writing.
- Added `WriteJson` and `ReadJson` to `AbsolutePath`, with indented or minimized output, C# property names and case-insensitive reading by default, and optional `JsonSerializerOptions`.
- Added `ZipTo` and `UnzipTo` to `AbsolutePath`, which zip a file or directory and extract an archive.
- Added `CIProvider.Current`, the CI provider the build runs on as a `CIProviderType`, and `CIProvider.IsRunning`, whether the build runs on any CI provider.
- Added `IsLocalBuild` and `IsCIBuild` to build classes, which the source generator adds unless the class already has a member with that name, like `RootDirectory`. They return whether the build runs locally or on a CI provider, based on `CIProvider.IsRunning`.
- Added `AzurePipelines.IsRunning`, `GitLabCI.IsRunning` and `TeamCityBuild.IsRunning`, like `GitHubActions.IsRunning`.
- Added `Enumeration<TSelf, TValue>`, a base class for enum-like types whose items map to a value of any type, such as `Status.Block` to `"blocked"`, with an implicit conversion to the value. Enumerations can be parameters, set by the name of an item.
- Added `Git.GetDefaultBranchAsync`, which returns the default branch of a remote, such as `main`, from its `origin/HEAD` ref or else by asking the remote.
- Added `Git.GetBranchesAsync`, which returns the local branches sorted by name, and `Git.GetRemoteBranchesAsync`, which returns the remote-tracking branches of a remote without its name, such as `main` for `origin/main`.
- Added `GitRepository`, a repository read through a directory in it, with `GitRepository.Current` for the repository of the build at `RootDirectory`. Its `GetCurrentTagAsync`, `GetCurrentTagsAsync`, `GetDefaultBranchAsync`, `GetCurrentBranchAsync`, `GetBranchesAsync` and `GetRemoteBranchesAsync` run their counterparts on `Git` in that directory, so it isn't passed each time.
- Added `EnvironmentVariables`, which reads environment variables as text, booleans or numbers and treats an empty variable as not set.
- Added synchronous counterparts of the methods of `Git` and `GitRepository`, such as `Git.Run`, `Git.GetCurrentTag` and `GitRepository.GetCurrentBranch`, which wait for git to exit, for code that doesn't otherwise need to be async.

### Changed

- `Version` is available on all `DotNet` commands that run MSBuild, not only `Pack`, so a build can compile the assemblies with the version that `Pack --no-build` then packages.
- A step without `Executes` is a group that only runs its dependencies: it doesn't print a header, start a log group, run step hooks or add a row to the summary unless it fails, and `--help` lists the steps it runs.
- The build summary colors each whole row in the color of the step's status.
- The build summary shows a step that would have run but didn't because of a failure as `Not run` in the warning color, so it stands out from steps skipped with `--skip` or a false condition.
- The errors and warnings of `baun init` and of `baun` without a build start with `✗ Error:` and `! Warning:`, capitalized like the errors of invalid arguments.
- The `baun` CLI writes unexpected errors in the theme's colors, like the build does.

### Removed

- Removed the options that `dotnet` rejects from the `DotNet` commands, which now only have the options that their `dotnet` command accepts: `Configuration`, `Framework` and `NoRestore` from `Restore`, `NoRestore` from `Clean` and `Framework` from `Pack`.

## [0.9.1] - 2026-11-24

### Fixed

- Fixed `--plan` failing when a requirement of a step isn't met, such as a missing required parameter. The plan no longer checks the requirements.

## [0.9.0] - 2026-11-23

### Added

- Added `OnlyWhen` to steps, which runs a step only when a condition is true, checked right before the step starts. A skipped step's dependents still run, and its requirements are checked only when it's about to run.
- Added `After` and `Before` to steps, which order steps that run together without adding them to the run.
- Added `Triggers` and `TriggeredBy` to steps, which add steps to the run after a step whenever it runs.
- Added `ProceedAfterFailure` to steps, which lets the build go on when the step fails and skips only the steps that depend on it.
- Added `AlwaysRuns` to steps, which runs a step even after an earlier step failed, such as to clean up.
- Added `--skip`, which skips steps of a run, such as `baun Pack --skip Test`. Without a step, it skips all steps but the named ones.
- The help lists the conditions and triggers of each step, and the plan page shows triggers, orders, conditions and skipped steps. Its lines show a dependency as solid, an order as dashed and a trigger as dotted, and hovering a step highlights its whole flow, including the steps it triggers. The page places the steps so that their lines cross as little as possible.
- Added `GitHubReleases`, which gets, saves and deletes GitHub releases. `GitHubReleases.GetAsync(tag)` gets an existing release, also a draft unless `includeDrafts` is `false`.
- Added `GitHubReleases.CreateOrUpdateAsync(release)`, which saves a `GitHubRelease`: it creates the release, or updates it by its ID or, for a new release, by its tag.
- Added `GitHubReleases.DeleteAsync(release)`, which deletes a release and keeps its tag.
- Added draft releases with `GitHubRelease.Draft`. Setting it to `false` publishes a draft.
- Added release assets. `GitHubRelease.AddAsset` and `AddAssets` add files to upload, which replace attached assets with the same name, and `RemoveAsset` deletes an attached asset. A release with added files that is to be published is kept a draft until the uploads are done.
- Added `Draft`, `Repository`, `Assets`, `AddedAssets` and `RemovedAssets` to `GitHubRelease`, with `GitHubReleaseAsset` for each attached file.
- Added `Git.GetCurrentTagsAsync`, which returns all tags of the current commit with the highest version first.

### Changed

- Renamed `GitHub` to `GitHubActions`, such as `GitHubActions.Tag`, and `GitHub.IsActions` to `GitHubActions.IsRunning`.
- Moved `GitHubActions`, `GitHubRelease`, `GitHubReleaseAsset`, `GitHubRepository` and `GitHubRefType` to the new `Baun.CI.GitHub` namespace, which builds import automatically. Code outside a build that uses them needs `using Baun.CI.GitHub;`.
- Moved the `DotNet` tool, `Solution` and `Project` from `Baun.DotNet` to `Baun.Tools.DotNet`, and the `Git` tool from `Baun.Git` to `Baun.Tools.Git`. Builds import the new namespaces automatically. Code outside a build that uses them needs the new using directives.
- `GitHubRelease` is now a class whose values can be changed, such as `new GitHubRelease { Tag = "v1.2.3", Notes = notes }`, and that's sent to GitHub when it's saved. `Id` and `Url` are null until then.
- Saving a release keeps the title and notes of an existing release when they're null, instead of resetting the title to the tag.
- Saving a new release also finds an existing draft for the tag, instead of creating a second release.

### Removed

- Removed `GitHub.CreateOrUpdateRelease(tag, notes, ...)`. Use `GitHubReleases.CreateOrUpdateAsync(new GitHubRelease { Tag = tag, Notes = notes })` instead.

## [0.8.0] - 2026-11-22

### Added

- Added `--plan`, which opens the steps a run would execute in the browser without running them, such as `baun Pack --plan`. The page graphs all steps and their dependencies and numbers the ones that run in order.
- The plan page is written to `.baun/temp/plan.html`. baun prints its path when the browser can't open, such as on a CI server.
- Added `temp/` to the `.baun/.gitignore` that `baun init` writes, also in an existing build.
- Added the prefix `--baun-` to all built-in options, such as `--baun-plan`, so scripts can use them even when a parameter takes one over.
- Added `ToolLogger`, which picks the level of each line a tool writes. Override `GetLevel`, or `Write` to skip or change lines.
- Added `ToolCommand.Logger` to set a logger for one command, and `Tool.Logger` for every command.
- Added `DotNet`, which runs the .NET CLI with typed commands (`Build`, `Test`, `Pack`, `Publish`, `Restore`, `Clean`, `NuGetPush`) and methods for their options, such as `Configuration`, `Output`, `Property`, `Version` and `ApiKey`.
- Typed commands still take `Arguments`, `Secret`, `WorkingDirectory` and `Logger`. `DotNet.Command` and `DotNet.RunAsync` run any other command.
- Added `DotNetLogger`, the default logger of `DotNet`, which writes MSBuild and NuGet errors and warnings, such as `error CS1002`, as `Error` and `Warning`. Change it with `DotNet.Logger`.
- Added `Git`, which runs git, in the new `Baun.Git` namespace that builds import automatically. `GetCurrentTagAsync` returns the tag of the current commit and `GetCurrentBranchAsync` the current branch.
- Added `GitLogger`, the default logger of `Git`, which writes `fatal:` and `error:` lines as `Error`, `warning:` lines as `Warning`, and progress on the standard error as `Debug` instead of `Warning`. Change it with `Git.Logger`.
- Added `ToolCommand<TSelf>` as the base for typed commands of other tools.
- Added `AllowFailure`, which returns the result for any exit code instead of throwing a `ToolException`, for tools that answer with their exit code, such as `Tool.Command("git").Arguments("diff", "--quiet").AllowFailure()`. It works on typed commands too.
- Added `TempDirectory`, which returns `.baun/temp`, or `baun` in the system temp directory without a `.baun` folder. Build classes get it as a property, like `RootDirectory`, and `BaunBuild.TempDirectory` works anywhere.
- Added `BaunBuild.CreateTempFile` and `BaunBuild.CreateTempDirectory`, which create an empty file or directory with a unique name in the temp directory, such as `BaunBuild.CreateTempFile(".json")`.
- Added hooks, which run code when the build is created, initialized, succeeds, fails or completes, and when each step starts, succeeds, fails or completes. A build class implements one interface per hook, such as `IOnBuildFailed` with `OnBuildFailedAsync()`.
- Added `.baun/parameters.json` to project builds, in a `.baun` folder of the project, so the parameter values can be opened from the IDE.

### Changed

- Changed the exception of a tool that can't start from the `Win32Exception` of `Process.Start` to an `InvalidOperationException` that names the tool and the reason, such as `Couldn't start gh. Make sure it's installed and in the PATH.`, a missing file or working directory, or `Permission denied`.
- `[Parameter]` fields can be `readonly`, such as `[Parameter] readonly string Configuration = "Debug";`. Before, they were a build error (`BAUN008`).
- Rider and ReSharper no longer report `[Parameter]` fields as never assigned.
- Changed parameters named after `--plan`, `--step` or `--verbosity` to take over the option instead of failing the build, with the new warning `BAUN012`. The option stays available with the prefix `--baun-`.
- Parameters named after `--help` or `--version`, or starting with `Baun`, are a build error (`BAUN011`).

### Fixed

- Fixed project builds from `baun init` importing the `Directory.Build.props` and `Directory.Build.targets` of the repository, so its settings, such as `TreatWarningsAsErrors`, could break them. `baun init` creates empty ones in the `build` folder.
- Fixed project builds from `baun init` failing to restore with `NU1008` in repositories with central package management.
- Fixed `dotnet pack` of a solution packing the project build from `baun init`, which is no longer packable.
- Fixed `baun init` only adding `.dotnet/` to the `.gitignore` of a project build, so build output could end up in git. It now adds `bin/` and `obj/` too, also with `--no-bootstrap`.
- Fixed the bootstrap scripts accepting any installed .NET 10 SDK even when `global.json` selected another one, so `dotnet run` could fail. They now check the SDK that `dotnet` picks for their folder and install the version `global.json` sets. Run `baun init` to update the scripts of an existing build.
- Fixed `Requires` treating `false` as set, so a boolean requirement, such as `.Requires(() => Sign)`, never failed the build.

## [0.7.0] - 2026-11-17

### Added

- Parameters of a non-nullable reference type without an initial value, such as `Solution Solution;`, are required. A missing value is an error before any step runs, and `--help` marks them as required. They don't need `= null!`, because baun suppresses the nullable warning `CS8618` for parameters.
- `Requires` declares a value that a step needs, such as `.Requires(() => NuGetApiKey)`. baun checks the requirements of all steps it is going to run before the first one starts, so a missing value can't stop a build halfway. `--help` lists what each step requires.
- `Log` writes messages from steps with `Log.Verbose`, `Debug`, `Information`, `Warning`, `Error` and `Fatal`. Each line starts with the time and the level, such as `14:03:52 INF Building App`. Messages are message templates, such as `Log.Information("Building {Project}", project.Name)`, whose values are highlighted.
- `--verbosity <level>` sets the lowest level of messages a build writes, such as `--verbosity information`. Without it, baun reads `BAUN_VERBOSITY`. The default is `Debug`.
- `Tool.RunAsync` runs a tool such as `dotnet` and writes the command to the log as an `Information` message, such as `INF › dotnet test`, followed by its output: its standard output as `Debug` messages and its standard error as warnings. It returns the exit code and the output, and throws a `ToolException` if the tool fails.
- `Tool.Command` builds a tool command with `Arguments`, `Secret` and `WorkingDirectory`, and runs it with `RunAsync`. A secret, such as an API key, is written to the log as `***`, both in the command and in the output of the tool.

### Changed

- A parameter of a non-nullable reference type without an initial value, such as `string Configuration;`, is now required, so a build fails if nothing sets it. Before, it kept `null` despite its type. Give it an initial value or make it nullable to keep it optional.
- Outside CI, a step's name is underlined instead of starting with `▸`.
- Build durations are rounded down to whole seconds, such as `12s`, both in the summary and in the line that reports the result. Durations under one second show as `< 1s`.
- baun's errors, such as an unknown step, and the exception of a failing step are written as `Error` messages with the time and level, instead of starting with `✗ error:`.
- The build that `baun init` creates and the examples write with `Log.Information` instead of `Console.WriteLine`.
- A build can't have a parameter named `Verbosity`, because `--verbosity` is now an option of baun.

## [0.6.0] - 2026-11-17

### Added

- `Solution` reads a `.sln` or `.slnx` file with `Solution.Read`. `GetProjects` returns its projects, `GetProject` and `TryGetProject` get a project by name, and `GlobProjects` returns the projects whose name matches patterns such as `*.Tests` and `!*.Integration.Tests`.
- `Project` reads a project file with `Project.Read`. `Solution` and `Project` have the absolute `Path` of their file, its `Directory` and a `Name`, and they are in the new `Baun.DotNet` namespace, which builds import automatically.
- `[Parameter]` fields and properties can be `Solution` and `Project`. A relative value is relative to `RootDirectory`, and a missing or invalid file is an error before any step runs.

### Changed

- `baun init` creates a project build when it can't ask which kind of build to create, such as in a script. Pass `--single-file` for a single-file build.

### Removed

- `LogGroup.Begin`. Builds run their code in steps, which are already log groups, and groups don't nest, so a group opened in a step was only written as a plain line.

### Fixed

- Durations are written with a `.` as the decimal separator in every culture, such as `6.3s` instead of `6,3s`.

## [0.5.0] - 2026-11-16

### Added

- `ChangelogRelease.Link` returns the link of a release at the end of the changelog, such as `[1.2.3]: https://github.com/sandrofigo/baun/compare/v1.2.2...v1.2.3`, or `null` if it has none.
- `AbsolutePath` holds an absolute path of a file or directory. The `/` operator combines it with a relative path, as in `RootDirectory / "artifacts"`, and it converts to a `string` implicitly.
- `[Parameter]` fields and properties can be `AbsolutePath`. A relative value is relative to `RootDirectory`. An empty value is `null`.
- `AbsolutePath` has file system helpers: `Exists`, `FileExists`, `DirectoryExists`, `CreateDirectory`, `CreateOrCleanDirectory`, `Delete`, `CopyTo` and `MoveTo` for files and directories, and `GlobFiles` and `GlobDirectories` with `*`, `**` and `!` exclusion patterns.

### Changed

- `RootDirectory` and `BaunBuild.RootDirectory` are an `AbsolutePath` instead of a `string`.
- `Changelog.Read` takes an `AbsolutePath` instead of a `string`.
- `GitHub.EventPath`, `GitHub.Workspace`, `GitHub.StepSummary`, `GitHub.RunnerTemp` and `GitHub.RunnerToolCache` are an `AbsolutePath` instead of a `string`.
- The build summary shows a step's status as text only, such as `Succeeded`, without a symbol in front.

### Fixed

- Rider no longer rewrites the `build/_build.csproj.DotSettings` from `baun init --project` when it opens the project.

## [0.4.0] - 2026-11-15

### Added

- `GitHub`, in the new `Baun.CI` namespace that builds import automatically, reads the GitHub Actions run the build runs in, such as `GitHub.Tag`, `GitHub.RefName`, `GitHub.RefType`, `GitHub.Repository`, `GitHub.Sha` and `GitHub.Token`.
- `GitHub.CreateOrUpdateRelease` creates the GitHub release for a tag, or updates it if it already exists.
- `GitHubRepository` holds the owner and name of a GitHub repository. `GitHub.Repository` returns it, and `GitHubRepository.Parse` reads `owner/name`.
- `Changelog` in `Baun.CI` reads a [Keep a Changelog](https://keepachangelog.com/) file, such as `Changelog.Read()` for `CHANGELOG.md` in the root directory. It has the unreleased section and the releases, and `Changelog.GetReleaseNotes` (or `ChangelogRelease.Notes`) gives a release's entries as Markdown, for example for `GitHub.CreateOrUpdateRelease`.
- On GitHub Actions, Azure Pipelines, GitLab CI/CD and TeamCity, each step is written in a collapsible log group, and `LogGroup.Begin` in `Baun.CI` opens a group from a build. Groups don't nest: a group inside another one is written as a plain line.

### Changed

- The name of each step is written with an empty line before and after it, separating it from the output of the steps.
- `baun init --project` also writes `build/_build.csproj.DotSettings` with the settings of `build/.editorconfig` for Rider and ReSharper, and both files let private fields be PascalCase, so `[Parameter]` fields such as `NuGetApiKey` aren't flagged by the naming check.
- Project builds no longer list `*.csproj.DotSettings`, `.editorconfig`, `Directory.Build.props` and `Directory.Build.targets` as project items.

## [0.3.0] - 2026-11-15

### Added

- `baun init --project` asks whether to add the build project to a solution (`.sln` or `.slnx`) in the current folder or its subfolders.
- The `Baun` and `Baun.Cli` packages are published with symbol packages to the nuget.org symbol server, with Source Link to the source on GitHub.
- `baun --help` (or `-h`) in a build lists its steps and options, and `baun --version` (or `-v`) shows the version of baun the build uses, instead of failing with "Unknown option".
- `[Parameter]` fields and properties on the build class are set from the command line (`--configuration Release`), environment variables (`CONFIGURATION`) or `.baun/parameters.json` in the nearest `.baun` folder of the current folder or its parents, in that order of precedence. Supports strings, booleans, numbers, enums, `Guid`, `Uri`, `TimeSpan`, nullables and arrays of these. New diagnostics `BAUN008` to `BAUN011` report parameters baun can't set.
- Build classes have a `RootDirectory` property, added by the source generator, with the nearest folder that contains `.baun`. `BaunBuild.RootDirectory` returns the same folder outside the build class.
- `baun init` creates an empty `.baun/parameters.json` if it doesn't exist, in the nearest `.baun` folder or in the current folder.

### Changed

- `baun init --project` names the build project `build/_build.csproj` instead of `build/Build.csproj`, and the bootstrap scripts run `build/_build.csproj`.
- The build summary shows step durations under one second as `<1s` instead of milliseconds.
- Durations are written without a space before the unit, such as `1.2s` and `350ms`.
- Redesigned the console output of builds and the `baun` tool: a blue-purple accent color for commands and prompt selections, ✓/✗ status symbols, a borderless build summary, and themed prompts, help and exceptions. Build configuration errors, such as an unknown step, are shown as a single error line instead of an exception.

## [0.2.0] - 2026-11-15

### Changed

- `baun init` always overwrites existing bootstrap scripts.

### Removed

- The version stamp in the bootstrap scripts and the warning about outdated scripts when running a build.

### Fixed

- The `Baun` and `Baun.Cli` packages include the README.
- Project builds created by `baun init` set an empty `RootNamespace`, so IDEs no longer warn that the namespace of the `Build` class doesn't match its folder.
- Project builds created by `baun init` include a `.editorconfig`, so IDEs no longer warn about steps without the `private` modifier or about using the `_` parameter in `_ => _`. Like the bootstrap scripts, `baun init` always overwrites it, also in an existing project build.

## [0.1.0] - 2026-11-14

### Added

- Build pipeline steps are methods on a `partial` build class that return a `Step`, with `DependsOn`, sync or async `Executes`, and an `[Entry]` default step.
- Steps run in dependency order, each at most once, stopping at the first failure. Step names are case-insensitive, and `--step <name>` runs any step by name.
- Source generator that registers steps, adds the entry point and reports mistakes as compiler diagnostics (`BAUN001`, `BAUN002`, ...). `BaunBuild.RunAsync<TBuild>()` supports a hand-written entry point.
- Single-file (`Build.cs`) and project (`build/Build.csproj`) builds, with Spectre.Console output.
- `baun` tool (`Baun.Cli`) that runs builds and creates or updates them with `baun init`, including bootstrap scripts that install the .NET SDK locally when it's missing.

[Unreleased]: https://github.com/sandrofigo/baun/compare/v0.14.0...HEAD
[0.14.0]: https://github.com/sandrofigo/baun/compare/v0.13.0...v0.14.0
[0.13.0]: https://github.com/sandrofigo/baun/compare/v0.12.2...v0.13.0
[0.12.2]: https://github.com/sandrofigo/baun/compare/v0.12.1...v0.12.2
[0.12.1]: https://github.com/sandrofigo/baun/compare/v0.12.0...v0.12.1
[0.12.0]: https://github.com/sandrofigo/baun/compare/v0.11.0...v0.12.0
[0.11.0]: https://github.com/sandrofigo/baun/compare/v0.10.0...v0.11.0
[0.10.0]: https://github.com/sandrofigo/baun/compare/v0.9.1...v0.10.0
[0.9.1]: https://github.com/sandrofigo/baun/compare/v0.9.0...v0.9.1
[0.9.0]: https://github.com/sandrofigo/baun/compare/v0.8.0...v0.9.0
[0.8.0]: https://github.com/sandrofigo/baun/compare/v0.7.0...v0.8.0
[0.7.0]: https://github.com/sandrofigo/baun/compare/v0.6.0...v0.7.0
[0.6.0]: https://github.com/sandrofigo/baun/compare/v0.5.0...v0.6.0
[0.5.0]: https://github.com/sandrofigo/baun/compare/v0.4.0...v0.5.0
[0.4.0]: https://github.com/sandrofigo/baun/compare/v0.3.0...v0.4.0
[0.3.0]: https://github.com/sandrofigo/baun/compare/v0.2.0...v0.3.0
[0.2.0]: https://github.com/sandrofigo/baun/compare/v0.1.0...v0.2.0
[0.1.0]: https://github.com/sandrofigo/baun/releases/tag/v0.1.0
