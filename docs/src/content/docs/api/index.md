---
title: API Reference
description: Every public type of the Baun package with its members, generated from the XML documentation of the code.
editUrl: false
---

The public types of the [Baun](https://www.nuget.org/packages/Baun) package by namespace. The [guides](../guides/concept/) show how they fit together in a build.

## Baun

- [`AbsolutePath`](baun/absolutepath/): An absolute path of a file or directory, such as BaunBuild.RootDirectory.
- [`Assert`](baun/assert/): Checks values in a build and fails the step when a check doesn't hold.
- [`AssertionException`](baun/assertionexception/): The exception that Assert throws when a check fails or a build calls Assert.Fail.
- [`BaunBuild`](baun/baunbuild/): Runs baun builds.
- [`BaunConfiguration`](baun/baunconfiguration/): The configuration of a build, which IConfigureBuild.Configure changes.
- [`CollectionExtensions`](baun/collectionextensions/): Checks collections inline.
- [`EntryAttribute`](baun/entryattribute/): Names the step that runs when no step is named on the command line.
- [`Enumeration<TSelf, TValue>`](baun/enumeration-2/): The base class of an enumeration whose items can have values of any type, such as strings, unlike a C# enum.
- [`EnvironmentVariables`](baun/environmentvariables/): Reads environment variables.
- [`IConfigureBuild`](baun/iconfigurebuild/): Configures a build, such as its logging and hooks.
- [`IOnBuildCompleted`](baun/ionbuildcompleted/): Runs code when a build completes.
- [`IOnBuildCreated`](baun/ionbuildcreated/): Runs code when a build is created.
- [`IOnBuildFailed`](baun/ionbuildfailed/): Runs code when a build fails.
- [`IOnBuildInitialized`](baun/ionbuildinitialized/): Runs code when a build is initialized.
- [`IOnBuildSucceeded`](baun/ionbuildsucceeded/): Runs code when a build succeeds.
- [`IOnStepCompleted`](baun/ionstepcompleted/): Runs code when a step completes.
- [`IOnStepFailed`](baun/ionstepfailed/): Runs code when a step fails.
- [`IOnStepStarted`](baun/ionstepstarted/): Runs code when a step starts.
- [`IOnStepSucceeded`](baun/ionstepsucceeded/): Runs code when a step succeeds.
- [`LinkAttribute`](baun/linkattribute/): Passes the value of a parameter to parameters of the modules its class uses.
- [`ModuleAttribute`](baun/moduleattribute/): Marks a class as a module: a set of steps and parameters that builds plug in with UsesAttribute\<TModule>.
- [`ParameterAttribute`](baun/parameterattribute/): Marks a field or property of the build class as a parameter, which baun sets before it runs any step.
- [`Step`](baun/step/): Defines a step of a build.
- [`StepBuilder`](baun/stepbuilder/): Configures a Step.
- [`StringExtensions`](baun/stringextensions/): Checks text inline.
- [`Tool`](baun/tool/): Runs command-line tools, such as gh, and writes their output to the log.
- [`ToolException`](baun/toolexception/): The exception that Tool throws when a tool exits with a code other than 0.
- [`ToolLogger`](baun/toollogger/): Writes the output of a tool to the log, line by line, and picks the level of each line.
- [`ToolOutputLine`](baun/tooloutputline/): A line that a tool wrote.
- [`ToolResult`](baun/toolresult/): The exit code and output of a tool that Tool ran.
- [`ToolSettings`](baun/toolsettings/): The settings of a tool without typed settings, run by Tool.Run.
- [`ToolSettings<TSelf>`](baun/toolsettings-1/): The base class of the settings of a tool's commands, such as DotNetPackSettings.
- [`ToolStream`](baun/toolstream/): The output stream of a tool that a line came from.
- [`UsesAttribute<TModule>`](baun/usesattribute-1/): Plugs the module TModule into a build class or another module, so its steps and parameters become part of the build.

## Baun.CI

- [`Changelog`](baun-ci/changelog/): A changelog in the Keep a Changelog format, such as CHANGELOG.md.
- [`ChangelogCategory`](baun-ci/changelogcategory/): A category of changes in a release of a changelog, such as Added or Fixed.
- [`ChangelogFormatException`](baun-ci/changelogformatexception/): The exception that is thrown when a changelog isn't in the Keep a Changelog format.
- [`ChangelogRelease`](baun-ci/changelogrelease/): A release in a changelog, or its \[Unreleased\] section.
- [`CIProvider`](baun-ci/ciprovider/): Information about the CI provider the build runs on, read from the environment variables each CI provider sets.
- [`CIProviderType`](baun-ci/ciprovidertype/): A CI provider that baun detects, for example to write log groups.

## Baun.CI.AzureDevOps

- [`AzurePipelines`](baun-ci-azuredevops/azurepipelines/): Information about the Azure Pipelines run that the build runs in, read from the predefined variables that Azure Pipelines sets.

## Baun.CI.GitHub

- [`GitHubActions`](baun-ci-github/githubactions/): Information about the GitHub Actions workflow run the build runs in, read from the default environment variables that GitHub Actions sets.
- [`GitHubRefType`](baun-ci-github/githubreftype/): The type of the ref a GitHub Actions workflow runs for.
- [`GitHubRelease`](baun-ci-github/githubrelease/): A release of a GitHub repository.
- [`GitHubReleaseAsset`](baun-ci-github/githubreleaseasset/): A file attached to a GitHub release.
- [`GitHubReleases`](baun-ci-github/githubreleases/): Gets, saves and deletes the releases of a GitHub repository.
- [`GitHubRepository`](baun-ci-github/githubrepository/): A GitHub repository, identified by its owner and name, such as octocat/Hello-World.

## Baun.CI.GitLab

- [`GitLabCI`](baun-ci-gitlab/gitlabci/): Information about the GitLab CI/CD job the build runs in, read from the predefined variables that GitLab CI/CD sets.

## Baun.CI.TeamCity

- [`TeamCityBuild`](baun-ci-teamcity/teamcitybuild/): Information about the TeamCity build the build runs in, read from the predefined build parameters that TeamCity sets as environment variables.

## Baun.Logging

- [`BuildSummaryContext`](baun-logging/buildsummarycontext/): The result of a run, passed to LoggingConfiguration.Summary and LoggingConfiguration.ResultLine.
- [`Log`](baun-logging/log/): Writes log messages, each on a line that starts with the time and the level, such as 14:03:52 INF Restoring.
- [`LoggingConfiguration`](baun-logging/loggingconfiguration/): How a build writes log messages and step headings.
- [`LogLevel`](baun-logging/loglevel/): The level of a log message, from the most detailed to the most severe.
- [`StepHeaderContext`](baun-logging/stepheadercontext/): The heading to write, passed to LoggingConfiguration.StepHeader.
- [`StepHeaders`](baun-logging/stepheaders/): The built-in step headings, to pass to LoggingConfiguration.StepHeader.
- [`StepResult`](baun-logging/stepresult/): The result of a step in a run, as listed by BuildSummaryContext.
- [`StepStatus`](baun-logging/stepstatus/): How a step of a run ended.
- [`Summaries`](baun-logging/summaries/): The built-in summary and result line, to pass to LoggingConfiguration.Summary and LoggingConfiguration.ResultLine.

## Baun.Tools.DotNet

- [`DotNet`](baun-tools-dotnet/dotnet/): Runs dotnet commands with typed settings, such as Build, Test and Pack.
- [`DotNetBuildSettings`](baun-tools-dotnet/dotnetbuildsettings/): The settings of dotnet build, run by DotNet.Build.
- [`DotNetCleanSettings`](baun-tools-dotnet/dotnetcleansettings/): The settings of dotnet clean, run by DotNet.Clean.
- [`DotNetLogger`](baun-tools-dotnet/dotnetlogger/): Writes the output of dotnet to the log, and logs MSBuild and NuGet errors and warnings as LogLevel.Error and LogLevel.Warning.
- [`DotNetMSBuildSettings<TSelf>`](baun-tools-dotnet/dotnetmsbuildsettings-1/): The base class of the settings of dotnet commands that run MSBuild, such as dotnet build.
- [`DotNetNuGetPushSettings`](baun-tools-dotnet/dotnetnugetpushsettings/): The settings of dotnet nuget push, run by DotNet.NuGetPush.
- [`DotNetPackSettings`](baun-tools-dotnet/dotnetpacksettings/): The settings of dotnet pack, run by DotNet.Pack.
- [`DotNetPublishSettings`](baun-tools-dotnet/dotnetpublishsettings/): The settings of dotnet publish, run by DotNet.Publish.
- [`DotNetRestoreSettings`](baun-tools-dotnet/dotnetrestoresettings/): The settings of dotnet restore, run by DotNet.Restore.
- [`DotNetRunSettings`](baun-tools-dotnet/dotnetrunsettings/): The settings of dotnet run, run by DotNet.Run.
- [`DotNetTestSettings`](baun-tools-dotnet/dotnettestsettings/): The settings of dotnet test, run by DotNet.Test.
- [`DotNetToolExecuteSettings`](baun-tools-dotnet/dotnettoolexecutesettings/): The settings of dotnet tool execute, run by DotNet.ToolExecute.
- [`DotNetToolInstallSettings`](baun-tools-dotnet/dotnettoolinstallsettings/): The settings of dotnet tool install, run by DotNet.ToolInstall.
- [`DotNetToolListFormat`](baun-tools-dotnet/dotnettoollistformat/): The output format of dotnet tool list, set with DotNetToolListSettings.Format.
- [`DotNetToolListSettings`](baun-tools-dotnet/dotnettoollistsettings/): The settings of dotnet tool list, run by DotNet.ToolList.
- [`DotNetToolRestoreSettings`](baun-tools-dotnet/dotnettoolrestoresettings/): The settings of dotnet tool restore, run by DotNet.ToolRestore.
- [`DotNetToolRunSettings`](baun-tools-dotnet/dotnettoolrunsettings/): The settings of dotnet tool run, run by DotNet.ToolRun.
- [`DotNetToolSearchSettings`](baun-tools-dotnet/dotnettoolsearchsettings/): The settings of dotnet tool search, run by DotNet.ToolSearch.
- [`DotNetToolUninstallSettings`](baun-tools-dotnet/dotnettooluninstallsettings/): The settings of dotnet tool uninstall, run by DotNet.ToolUninstall.
- [`DotNetToolUpdateSettings`](baun-tools-dotnet/dotnettoolupdatesettings/): The settings of dotnet tool update, run by DotNet.ToolUpdate.
- [`DotNetVerbosity`](baun-tools-dotnet/dotnetverbosity/): The verbosity of MSBuild, set with the --verbosity option of commands such as dotnet build.
- [`Project`](baun-tools-dotnet/project/): A .NET project file, such as src/App/App.csproj.
- [`Solution`](baun-tools-dotnet/solution/): A .NET solution file in the .sln or .slnx format, with its projects.
- [`SolutionFormatException`](baun-tools-dotnet/solutionformatexception/): The exception that is thrown when a solution file isn't a valid .sln or .slnx file.

## Baun.Tools.Git

- [`Git`](baun-tools-git/git/): Runs git and reads information about the repository, such as GetCurrentTagAsync, GetCurrentTagsAsync, GetCurrentBranchAsync, GetBranchesAsync, GetRemoteBranchesAsync and GetDefaultBranchAsync.
- [`GitLogger`](baun-tools-git/gitlogger/): Writes the output of git to the log, and logs git's errors and warnings as LogLevel.Error and LogLevel.Warning.
- [`GitRepository`](baun-tools-git/gitrepository/): A git repository, accessed through a directory in it.
