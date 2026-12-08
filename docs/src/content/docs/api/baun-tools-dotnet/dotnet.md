---
title: "DotNet"
description: "Runs dotnet commands with typed settings, such as Build, Test and Pack."
editUrl: false
---

Namespace: `Baun.Tools.DotNet`

```csharp
public static class DotNet
```

Runs `dotnet` commands with typed settings, such as [`Build`](#buildfuncdotnetbuildsettings-dotnetbuildsettings-cancellationtoken), [`Test`](#testfuncdotnettestsettings-dotnettestsettings-cancellationtoken) and [`Pack`](#packfuncdotnetpacksettings-dotnetpacksettings-cancellationtoken). The output is written with [`Logger`](#logger), which logs MSBuild errors and warnings as errors and warnings.

Each command takes a lambda that configures its settings, or a settings object, and returns the result:

```csharp
await DotNet.PackAsync(s => s.Solution(Solution).Configuration("Release").Output(ArtifactsDirectory).Version("1.2.3"));
```

The settings have methods for the options of the command, such as `Configuration("Release")`. Methods that start with `With` are Baun's, such as `WithArguments` for any other argument and `WithAllowFailure`. For other commands, use [`Command`](#command).

## Properties

### Logger

```csharp
public static ToolLogger Logger { get; set; }
```

Gets or sets the logger that writes the output of `dotnet`, unless the settings of a command set one with `WithLogger`. Defaults to a [`DotNetLogger`](../../baun-tools-dotnet/dotnetlogger/). Set it to a class derived from [`DotNetLogger`](../../baun-tools-dotnet/dotnetlogger/) to change how the output of all `dotnet` commands is logged.

## Methods

### Build(DotNetBuildSettings, CancellationToken)

```csharp
public static ToolResult Build(DotNetBuildSettings settings, CancellationToken cancellationToken = default)
```

Runs `dotnet build` with `settings`, like [`BuildAsync`](#buildasyncdotnetbuildsettings-cancellationtoken), but waits for `dotnet` to exit.

Parameters:

- `settings`: The settings of the command.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### Build(Func\<DotNetBuildSettings, DotNetBuildSettings>?, CancellationToken)

```csharp
public static ToolResult Build(Func<DotNetBuildSettings, DotNetBuildSettings>? configure = null, CancellationToken cancellationToken = default)
```

Runs `dotnet build` with the settings that `configure` returns, like [`BuildAsync`](#buildasyncfuncdotnetbuildsettings-dotnetbuildsettings-cancellationtoken), but waits for `dotnet` to exit.

Parameters:

- `configure`: Configures the settings, such as `s => s.Configuration("Release")`, or `null` for none.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.
- `settings`: The settings of the command.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### BuildAsync(DotNetBuildSettings, CancellationToken)

```csharp
public static Task<ToolResult> BuildAsync(DotNetBuildSettings settings, CancellationToken cancellationToken = default)
```

Runs `dotnet build` with `settings`.

Parameters:

- `settings`: The settings of the command.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### BuildAsync(Func\<DotNetBuildSettings, DotNetBuildSettings>?, CancellationToken)

```csharp
public static Task<ToolResult> BuildAsync(Func<DotNetBuildSettings, DotNetBuildSettings>? configure = null, CancellationToken cancellationToken = default)
```

Runs `dotnet build` with the settings that `configure` returns.

Parameters:

- `configure`: Configures the settings, such as `s => s.Configuration("Release")`, or `null` for none.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.
- `settings`: The settings of the command.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### Clean(DotNetCleanSettings, CancellationToken)

```csharp
public static ToolResult Clean(DotNetCleanSettings settings, CancellationToken cancellationToken = default)
```

Runs `dotnet clean` with `settings`, like [`CleanAsync`](#cleanasyncdotnetcleansettings-cancellationtoken), but waits for `dotnet` to exit.

Parameters:

- `settings`: The settings of the command.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### Clean(Func\<DotNetCleanSettings, DotNetCleanSettings>?, CancellationToken)

```csharp
public static ToolResult Clean(Func<DotNetCleanSettings, DotNetCleanSettings>? configure = null, CancellationToken cancellationToken = default)
```

Runs `dotnet clean` with the settings that `configure` returns, like [`CleanAsync`](#cleanasyncfuncdotnetcleansettings-dotnetcleansettings-cancellationtoken), but waits for `dotnet` to exit.

Parameters:

- `configure`: Configures the settings, such as `s => s.Configuration("Release")`, or `null` for none.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.
- `settings`: The settings of the command.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### CleanAsync(DotNetCleanSettings, CancellationToken)

```csharp
public static Task<ToolResult> CleanAsync(DotNetCleanSettings settings, CancellationToken cancellationToken = default)
```

Runs `dotnet clean` with `settings`.

Parameters:

- `settings`: The settings of the command.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### CleanAsync(Func\<DotNetCleanSettings, DotNetCleanSettings>?, CancellationToken)

```csharp
public static Task<ToolResult> CleanAsync(Func<DotNetCleanSettings, DotNetCleanSettings>? configure = null, CancellationToken cancellationToken = default)
```

Runs `dotnet clean` with the settings that `configure` returns.

Parameters:

- `configure`: Configures the settings, such as `s => s.Configuration("Release")`, or `null` for none.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.
- `settings`: The settings of the command.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### Command

```csharp
public static ToolResult Command(Func<ToolSettings, ToolSettings> configure, CancellationToken cancellationToken = default)
```

Runs `dotnet` with the arguments that `configure` adds, such as `s => s.WithArguments("format", "--verify-no-changes")`, for commands without typed settings. Like [`CommandAsync`](#commandasync), but waits for `dotnet` to exit.

Parameters:

- `configure`: Configures the settings.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### CommandAsync

```csharp
public static Task<ToolResult> CommandAsync(Func<ToolSettings, ToolSettings> configure, CancellationToken cancellationToken = default)
```

Runs `dotnet` with the arguments that `configure` adds, such as `s => s.WithArguments("format", "--verify-no-changes")`, for commands without typed settings.

Parameters:

- `configure`: Configures the settings.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### NuGetPush(DotNetNuGetPushSettings, CancellationToken)

```csharp
public static ToolResult NuGetPush(DotNetNuGetPushSettings settings, CancellationToken cancellationToken = default)
```

Runs `dotnet nuget push` with `settings`, like [`NuGetPushAsync`](#nugetpushasyncdotnetnugetpushsettings-cancellationtoken), but waits for `dotnet` to exit.

Parameters:

- `settings`: The settings of the command.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### NuGetPush(string, Func\<DotNetNuGetPushSettings, DotNetNuGetPushSettings>?, CancellationToken)

```csharp
public static ToolResult NuGetPush(string package, Func<DotNetNuGetPushSettings, DotNetNuGetPushSettings>? configure = null, CancellationToken cancellationToken = default)
```

Runs `dotnet nuget push` with the settings that `configure` returns, like [`NuGetPushAsync`](#nugetpushasyncstring-funcdotnetnugetpushsettings-dotnetnugetpushsettings-cancellationtoken), but waits for `dotnet` to exit.

Parameters:

- `package`: The package to push, or a pattern such as `artifacts/*.nupkg`.
- `configure`: Configures the settings, such as `s => s.ApiKey(apiKey)`, or `null` for none.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.
- `settings`: The settings of the command.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### NuGetPushAsync(DotNetNuGetPushSettings, CancellationToken)

```csharp
public static Task<ToolResult> NuGetPushAsync(DotNetNuGetPushSettings settings, CancellationToken cancellationToken = default)
```

Runs `dotnet nuget push` with `settings`.

Parameters:

- `settings`: The settings of the command.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### NuGetPushAsync(string, Func\<DotNetNuGetPushSettings, DotNetNuGetPushSettings>?, CancellationToken)

```csharp
public static Task<ToolResult> NuGetPushAsync(string package, Func<DotNetNuGetPushSettings, DotNetNuGetPushSettings>? configure = null, CancellationToken cancellationToken = default)
```

Runs `dotnet nuget push` with the settings that `configure` returns.

Parameters:

- `package`: The package to push, or a pattern such as `artifacts/*.nupkg`.
- `configure`: Configures the settings, such as `s => s.ApiKey(apiKey)`, or `null` for none.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.
- `settings`: The settings of the command.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### Pack(DotNetPackSettings, CancellationToken)

```csharp
public static ToolResult Pack(DotNetPackSettings settings, CancellationToken cancellationToken = default)
```

Runs `dotnet pack` with `settings`, like [`PackAsync`](#packasyncdotnetpacksettings-cancellationtoken), but waits for `dotnet` to exit.

Parameters:

- `settings`: The settings of the command.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### Pack(Func\<DotNetPackSettings, DotNetPackSettings>?, CancellationToken)

```csharp
public static ToolResult Pack(Func<DotNetPackSettings, DotNetPackSettings>? configure = null, CancellationToken cancellationToken = default)
```

Runs `dotnet pack` with the settings that `configure` returns, like [`PackAsync`](#packasyncfuncdotnetpacksettings-dotnetpacksettings-cancellationtoken), but waits for `dotnet` to exit.

Parameters:

- `configure`: Configures the settings, such as `s => s.Configuration("Release")`, or `null` for none.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.
- `settings`: The settings of the command.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### PackAsync(DotNetPackSettings, CancellationToken)

```csharp
public static Task<ToolResult> PackAsync(DotNetPackSettings settings, CancellationToken cancellationToken = default)
```

Runs `dotnet pack` with `settings`.

Parameters:

- `settings`: The settings of the command.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### PackAsync(Func\<DotNetPackSettings, DotNetPackSettings>?, CancellationToken)

```csharp
public static Task<ToolResult> PackAsync(Func<DotNetPackSettings, DotNetPackSettings>? configure = null, CancellationToken cancellationToken = default)
```

Runs `dotnet pack` with the settings that `configure` returns.

Parameters:

- `configure`: Configures the settings, such as `s => s.Configuration("Release")`, or `null` for none.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.
- `settings`: The settings of the command.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### Publish(DotNetPublishSettings, CancellationToken)

```csharp
public static ToolResult Publish(DotNetPublishSettings settings, CancellationToken cancellationToken = default)
```

Runs `dotnet publish` with `settings`, like [`PublishAsync`](#publishasyncdotnetpublishsettings-cancellationtoken), but waits for `dotnet` to exit.

Parameters:

- `settings`: The settings of the command.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### Publish(Func\<DotNetPublishSettings, DotNetPublishSettings>?, CancellationToken)

```csharp
public static ToolResult Publish(Func<DotNetPublishSettings, DotNetPublishSettings>? configure = null, CancellationToken cancellationToken = default)
```

Runs `dotnet publish` with the settings that `configure` returns, like [`PublishAsync`](#publishasyncfuncdotnetpublishsettings-dotnetpublishsettings-cancellationtoken), but waits for `dotnet` to exit.

Parameters:

- `configure`: Configures the settings, such as `s => s.Configuration("Release")`, or `null` for none.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.
- `settings`: The settings of the command.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### PublishAsync(DotNetPublishSettings, CancellationToken)

```csharp
public static Task<ToolResult> PublishAsync(DotNetPublishSettings settings, CancellationToken cancellationToken = default)
```

Runs `dotnet publish` with `settings`.

Parameters:

- `settings`: The settings of the command.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### PublishAsync(Func\<DotNetPublishSettings, DotNetPublishSettings>?, CancellationToken)

```csharp
public static Task<ToolResult> PublishAsync(Func<DotNetPublishSettings, DotNetPublishSettings>? configure = null, CancellationToken cancellationToken = default)
```

Runs `dotnet publish` with the settings that `configure` returns.

Parameters:

- `configure`: Configures the settings, such as `s => s.Configuration("Release")`, or `null` for none.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.
- `settings`: The settings of the command.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### Restore(DotNetRestoreSettings, CancellationToken)

```csharp
public static ToolResult Restore(DotNetRestoreSettings settings, CancellationToken cancellationToken = default)
```

Runs `dotnet restore` with `settings`, like [`RestoreAsync`](#restoreasyncdotnetrestoresettings-cancellationtoken), but waits for `dotnet` to exit.

Parameters:

- `settings`: The settings of the command.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### Restore(Func\<DotNetRestoreSettings, DotNetRestoreSettings>?, CancellationToken)

```csharp
public static ToolResult Restore(Func<DotNetRestoreSettings, DotNetRestoreSettings>? configure = null, CancellationToken cancellationToken = default)
```

Runs `dotnet restore` with the settings that `configure` returns, like [`RestoreAsync`](#restoreasyncfuncdotnetrestoresettings-dotnetrestoresettings-cancellationtoken), but waits for `dotnet` to exit.

Parameters:

- `configure`: Configures the settings, such as `s => s.Solution(Solution)`, or `null` for none.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.
- `settings`: The settings of the command.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### RestoreAsync(DotNetRestoreSettings, CancellationToken)

```csharp
public static Task<ToolResult> RestoreAsync(DotNetRestoreSettings settings, CancellationToken cancellationToken = default)
```

Runs `dotnet restore` with `settings`.

Parameters:

- `settings`: The settings of the command.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### RestoreAsync(Func\<DotNetRestoreSettings, DotNetRestoreSettings>?, CancellationToken)

```csharp
public static Task<ToolResult> RestoreAsync(Func<DotNetRestoreSettings, DotNetRestoreSettings>? configure = null, CancellationToken cancellationToken = default)
```

Runs `dotnet restore` with the settings that `configure` returns.

Parameters:

- `configure`: Configures the settings, such as `s => s.Solution(Solution)`, or `null` for none.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.
- `settings`: The settings of the command.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### Run(DotNetRunSettings, CancellationToken)

```csharp
public static ToolResult Run(DotNetRunSettings settings, CancellationToken cancellationToken = default)
```

Runs `dotnet run` with `settings`, like [`RunAsync`](#runasyncdotnetrunsettings-cancellationtoken), but waits for `dotnet` to exit.

Parameters:

- `settings`: The settings of the command.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### Run(Func\<DotNetRunSettings, DotNetRunSettings>?, CancellationToken)

```csharp
public static ToolResult Run(Func<DotNetRunSettings, DotNetRunSettings>? configure = null, CancellationToken cancellationToken = default)
```

Runs `dotnet run` with the settings that `configure` returns, like [`RunAsync`](#runasyncfuncdotnetrunsettings-dotnetrunsettings-cancellationtoken), but waits for `dotnet` to exit.

Parameters:

- `configure`: Configures the settings, such as `s => s.Project(project).ApplicationArguments("--help")`, or `null` for none.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.
- `settings`: The settings of the command.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### RunAsync(DotNetRunSettings, CancellationToken)

```csharp
public static Task<ToolResult> RunAsync(DotNetRunSettings settings, CancellationToken cancellationToken = default)
```

Runs `dotnet run` with `settings`.

Parameters:

- `settings`: The settings of the command.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### RunAsync(Func\<DotNetRunSettings, DotNetRunSettings>?, CancellationToken)

```csharp
public static Task<ToolResult> RunAsync(Func<DotNetRunSettings, DotNetRunSettings>? configure = null, CancellationToken cancellationToken = default)
```

Runs `dotnet run` with the settings that `configure` returns.

Parameters:

- `configure`: Configures the settings, such as `s => s.Project(project).ApplicationArguments("--help")`, or `null` for none.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.
- `settings`: The settings of the command.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### Test(DotNetTestSettings, CancellationToken)

```csharp
public static ToolResult Test(DotNetTestSettings settings, CancellationToken cancellationToken = default)
```

Runs `dotnet test` with `settings`, like [`TestAsync`](#testasyncdotnettestsettings-cancellationtoken), but waits for `dotnet` to exit.

Parameters:

- `settings`: The settings of the command.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### Test(Func\<DotNetTestSettings, DotNetTestSettings>?, CancellationToken)

```csharp
public static ToolResult Test(Func<DotNetTestSettings, DotNetTestSettings>? configure = null, CancellationToken cancellationToken = default)
```

Runs `dotnet test` with the settings that `configure` returns, like [`TestAsync`](#testasyncfuncdotnettestsettings-dotnettestsettings-cancellationtoken), but waits for `dotnet` to exit.

Parameters:

- `configure`: Configures the settings, such as `s => s.Solution(Solution).NoBuild()`, or `null` for none.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.
- `settings`: The settings of the command.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### TestAsync(DotNetTestSettings, CancellationToken)

```csharp
public static Task<ToolResult> TestAsync(DotNetTestSettings settings, CancellationToken cancellationToken = default)
```

Runs `dotnet test` with `settings`.

Parameters:

- `settings`: The settings of the command.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### TestAsync(Func\<DotNetTestSettings, DotNetTestSettings>?, CancellationToken)

```csharp
public static Task<ToolResult> TestAsync(Func<DotNetTestSettings, DotNetTestSettings>? configure = null, CancellationToken cancellationToken = default)
```

Runs `dotnet test` with the settings that `configure` returns.

Parameters:

- `configure`: Configures the settings, such as `s => s.Solution(Solution).NoBuild()`, or `null` for none.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.
- `settings`: The settings of the command.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### ToolExecute(DotNetToolExecuteSettings, CancellationToken)

```csharp
public static ToolResult ToolExecute(DotNetToolExecuteSettings settings, CancellationToken cancellationToken = default)
```

Runs `dotnet tool execute` with `settings`, like [`ToolExecuteAsync`](#toolexecuteasyncdotnettoolexecutesettings-cancellationtoken), but waits for `dotnet` to exit.

Parameters:

- `settings`: The settings of the command.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### ToolExecute(string, Func\<DotNetToolExecuteSettings, DotNetToolExecuteSettings>?, CancellationToken)

```csharp
public static ToolResult ToolExecute(string package, Func<DotNetToolExecuteSettings, DotNetToolExecuteSettings>? configure = null, CancellationToken cancellationToken = default)
```

Runs `dotnet tool execute` with the settings that `configure` returns, like [`ToolExecuteAsync`](#toolexecuteasyncstring-funcdotnettoolexecutesettings-dotnettoolexecutesettings-cancellationtoken), but waits for `dotnet` to exit.

Parameters:

- `package`: The package of the tool, such as `dotnetsay` or `dotnetsay@3.0.3`.
- `configure`: Configures the settings, such as `s => s.ToolArguments("--help")`, or `null` for none.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.
- `settings`: The settings of the command.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### ToolExecuteAsync(DotNetToolExecuteSettings, CancellationToken)

```csharp
public static Task<ToolResult> ToolExecuteAsync(DotNetToolExecuteSettings settings, CancellationToken cancellationToken = default)
```

Runs `dotnet tool execute` with `settings`.

Parameters:

- `settings`: The settings of the command.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### ToolExecuteAsync(string, Func\<DotNetToolExecuteSettings, DotNetToolExecuteSettings>?, CancellationToken)

```csharp
public static Task<ToolResult> ToolExecuteAsync(string package, Func<DotNetToolExecuteSettings, DotNetToolExecuteSettings>? configure = null, CancellationToken cancellationToken = default)
```

Runs `dotnet tool execute` with the settings that `configure` returns.

Parameters:

- `package`: The package of the tool, such as `dotnetsay` or `dotnetsay@3.0.3`.
- `configure`: Configures the settings, such as `s => s.ToolArguments("--help")`, or `null` for none.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.
- `settings`: The settings of the command.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### ToolInstall(DotNetToolInstallSettings, CancellationToken)

```csharp
public static ToolResult ToolInstall(DotNetToolInstallSettings settings, CancellationToken cancellationToken = default)
```

Runs `dotnet tool install` with `settings`, like [`ToolInstallAsync`](#toolinstallasyncdotnettoolinstallsettings-cancellationtoken), but waits for `dotnet` to exit.

Parameters:

- `settings`: The settings of the command.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### ToolInstall(string, Func\<DotNetToolInstallSettings, DotNetToolInstallSettings>?, CancellationToken)

```csharp
public static ToolResult ToolInstall(string package, Func<DotNetToolInstallSettings, DotNetToolInstallSettings>? configure = null, CancellationToken cancellationToken = default)
```

Runs `dotnet tool install` with the settings that `configure` returns, like [`ToolInstallAsync`](#toolinstallasyncstring-funcdotnettoolinstallsettings-dotnettoolinstallsettings-cancellationtoken), but waits for `dotnet` to exit.

Parameters:

- `package`: The package of the tool, such as `dotnetsay` or `dotnetsay@3.0.3`.
- `configure`: Configures the settings, such as `s => s.Global()`, or `null` for none.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.
- `settings`: The settings of the command.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### ToolInstallAsync(DotNetToolInstallSettings, CancellationToken)

```csharp
public static Task<ToolResult> ToolInstallAsync(DotNetToolInstallSettings settings, CancellationToken cancellationToken = default)
```

Runs `dotnet tool install` with `settings`.

Parameters:

- `settings`: The settings of the command.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### ToolInstallAsync(string, Func\<DotNetToolInstallSettings, DotNetToolInstallSettings>?, CancellationToken)

```csharp
public static Task<ToolResult> ToolInstallAsync(string package, Func<DotNetToolInstallSettings, DotNetToolInstallSettings>? configure = null, CancellationToken cancellationToken = default)
```

Runs `dotnet tool install` with the settings that `configure` returns.

Parameters:

- `package`: The package of the tool, such as `dotnetsay` or `dotnetsay@3.0.3`.
- `configure`: Configures the settings, such as `s => s.Global()`, or `null` for none.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.
- `settings`: The settings of the command.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### ToolList(DotNetToolListSettings, CancellationToken)

```csharp
public static ToolResult ToolList(DotNetToolListSettings settings, CancellationToken cancellationToken = default)
```

Runs `dotnet tool list` with `settings`, like [`ToolListAsync`](#toollistasyncdotnettoollistsettings-cancellationtoken), but waits for `dotnet` to exit.

Parameters:

- `settings`: The settings of the command.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### ToolList(Func\<DotNetToolListSettings, DotNetToolListSettings>?, CancellationToken)

```csharp
public static ToolResult ToolList(Func<DotNetToolListSettings, DotNetToolListSettings>? configure = null, CancellationToken cancellationToken = default)
```

Runs `dotnet tool list` with the settings that `configure` returns, like [`ToolListAsync`](#toollistasyncfuncdotnettoollistsettings-dotnettoollistsettings-cancellationtoken), but waits for `dotnet` to exit.

Parameters:

- `configure`: Configures the settings, such as `s => s.Global()`, or `null` for none.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.
- `settings`: The settings of the command.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### ToolListAsync(DotNetToolListSettings, CancellationToken)

```csharp
public static Task<ToolResult> ToolListAsync(DotNetToolListSettings settings, CancellationToken cancellationToken = default)
```

Runs `dotnet tool list` with `settings`.

Parameters:

- `settings`: The settings of the command.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### ToolListAsync(Func\<DotNetToolListSettings, DotNetToolListSettings>?, CancellationToken)

```csharp
public static Task<ToolResult> ToolListAsync(Func<DotNetToolListSettings, DotNetToolListSettings>? configure = null, CancellationToken cancellationToken = default)
```

Runs `dotnet tool list` with the settings that `configure` returns.

Parameters:

- `configure`: Configures the settings, such as `s => s.Global()`, or `null` for none.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.
- `settings`: The settings of the command.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### ToolRestore(DotNetToolRestoreSettings, CancellationToken)

```csharp
public static ToolResult ToolRestore(DotNetToolRestoreSettings settings, CancellationToken cancellationToken = default)
```

Runs `dotnet tool restore` with `settings`, like [`ToolRestoreAsync`](#toolrestoreasyncdotnettoolrestoresettings-cancellationtoken), but waits for `dotnet` to exit.

Parameters:

- `settings`: The settings of the command.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### ToolRestore(Func\<DotNetToolRestoreSettings, DotNetToolRestoreSettings>?, CancellationToken)

```csharp
public static ToolResult ToolRestore(Func<DotNetToolRestoreSettings, DotNetToolRestoreSettings>? configure = null, CancellationToken cancellationToken = default)
```

Runs `dotnet tool restore` with the settings that `configure` returns, like [`ToolRestoreAsync`](#toolrestoreasyncfuncdotnettoolrestoresettings-dotnettoolrestoresettings-cancellationtoken), but waits for `dotnet` to exit.

Parameters:

- `configure`: Configures the settings, such as `s => s.ToolManifest(manifest)`, or `null` for none.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.
- `settings`: The settings of the command.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### ToolRestoreAsync(DotNetToolRestoreSettings, CancellationToken)

```csharp
public static Task<ToolResult> ToolRestoreAsync(DotNetToolRestoreSettings settings, CancellationToken cancellationToken = default)
```

Runs `dotnet tool restore` with `settings`.

Parameters:

- `settings`: The settings of the command.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### ToolRestoreAsync(Func\<DotNetToolRestoreSettings, DotNetToolRestoreSettings>?, CancellationToken)

```csharp
public static Task<ToolResult> ToolRestoreAsync(Func<DotNetToolRestoreSettings, DotNetToolRestoreSettings>? configure = null, CancellationToken cancellationToken = default)
```

Runs `dotnet tool restore` with the settings that `configure` returns.

Parameters:

- `configure`: Configures the settings, such as `s => s.ToolManifest(manifest)`, or `null` for none.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.
- `settings`: The settings of the command.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### ToolRun(DotNetToolRunSettings, CancellationToken)

```csharp
public static ToolResult ToolRun(DotNetToolRunSettings settings, CancellationToken cancellationToken = default)
```

Runs `dotnet tool run` with `settings`, like [`ToolRunAsync`](#toolrunasyncdotnettoolrunsettings-cancellationtoken), but waits for `dotnet` to exit.

Parameters:

- `settings`: The settings of the command.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### ToolRun(string, Func\<DotNetToolRunSettings, DotNetToolRunSettings>?, CancellationToken)

```csharp
public static ToolResult ToolRun(string command, Func<DotNetToolRunSettings, DotNetToolRunSettings>? configure = null, CancellationToken cancellationToken = default)
```

Runs `dotnet tool run` with the settings that `configure` returns, like [`ToolRunAsync`](#toolrunasyncstring-funcdotnettoolrunsettings-dotnettoolrunsettings-cancellationtoken), but waits for `dotnet` to exit.

Parameters:

- `command`: The command name of the tool, such as `dotnet-ef`.
- `configure`: Configures the settings, such as `s => s.ToolArguments("database", "update")`, or `null` for none.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.
- `settings`: The settings of the command.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### ToolRunAsync(DotNetToolRunSettings, CancellationToken)

```csharp
public static Task<ToolResult> ToolRunAsync(DotNetToolRunSettings settings, CancellationToken cancellationToken = default)
```

Runs `dotnet tool run` with `settings`.

Parameters:

- `settings`: The settings of the command.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### ToolRunAsync(string, Func\<DotNetToolRunSettings, DotNetToolRunSettings>?, CancellationToken)

```csharp
public static Task<ToolResult> ToolRunAsync(string command, Func<DotNetToolRunSettings, DotNetToolRunSettings>? configure = null, CancellationToken cancellationToken = default)
```

Runs `dotnet tool run` with the settings that `configure` returns.

Parameters:

- `command`: The command name of the tool, such as `dotnet-ef`.
- `configure`: Configures the settings, such as `s => s.ToolArguments("database", "update")`, or `null` for none.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.
- `settings`: The settings of the command.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### ToolSearch(DotNetToolSearchSettings, CancellationToken)

```csharp
public static ToolResult ToolSearch(DotNetToolSearchSettings settings, CancellationToken cancellationToken = default)
```

Runs `dotnet tool search` with `settings`, like [`ToolSearchAsync`](#toolsearchasyncdotnettoolsearchsettings-cancellationtoken), but waits for `dotnet` to exit.

Parameters:

- `settings`: The settings of the command.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### ToolSearch(string, Func\<DotNetToolSearchSettings, DotNetToolSearchSettings>?, CancellationToken)

```csharp
public static ToolResult ToolSearch(string searchTerm, Func<DotNetToolSearchSettings, DotNetToolSearchSettings>? configure = null, CancellationToken cancellationToken = default)
```

Runs `dotnet tool search` with the settings that `configure` returns, like [`ToolSearchAsync`](#toolsearchasyncstring-funcdotnettoolsearchsettings-dotnettoolsearchsettings-cancellationtoken), but waits for `dotnet` to exit.

Parameters:

- `searchTerm`: The text to search for in the package IDs and descriptions.
- `configure`: Configures the settings, such as `s => s.Take(10)`, or `null` for none.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.
- `settings`: The settings of the command.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### ToolSearchAsync(DotNetToolSearchSettings, CancellationToken)

```csharp
public static Task<ToolResult> ToolSearchAsync(DotNetToolSearchSettings settings, CancellationToken cancellationToken = default)
```

Runs `dotnet tool search` with `settings`.

Parameters:

- `settings`: The settings of the command.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### ToolSearchAsync(string, Func\<DotNetToolSearchSettings, DotNetToolSearchSettings>?, CancellationToken)

```csharp
public static Task<ToolResult> ToolSearchAsync(string searchTerm, Func<DotNetToolSearchSettings, DotNetToolSearchSettings>? configure = null, CancellationToken cancellationToken = default)
```

Runs `dotnet tool search` with the settings that `configure` returns.

Parameters:

- `searchTerm`: The text to search for in the package IDs and descriptions.
- `configure`: Configures the settings, such as `s => s.Take(10)`, or `null` for none.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.
- `settings`: The settings of the command.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### ToolUninstall(DotNetToolUninstallSettings, CancellationToken)

```csharp
public static ToolResult ToolUninstall(DotNetToolUninstallSettings settings, CancellationToken cancellationToken = default)
```

Runs `dotnet tool uninstall` with `settings`, like [`ToolUninstallAsync`](#tooluninstallasyncdotnettooluninstallsettings-cancellationtoken), but waits for `dotnet` to exit.

Parameters:

- `settings`: The settings of the command.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### ToolUninstall(string, Func\<DotNetToolUninstallSettings, DotNetToolUninstallSettings>?, CancellationToken)

```csharp
public static ToolResult ToolUninstall(string package, Func<DotNetToolUninstallSettings, DotNetToolUninstallSettings>? configure = null, CancellationToken cancellationToken = default)
```

Runs `dotnet tool uninstall` with the settings that `configure` returns, like [`ToolUninstallAsync`](#tooluninstallasyncstring-funcdotnettooluninstallsettings-dotnettooluninstallsettings-cancellationtoken), but waits for `dotnet` to exit.

Parameters:

- `package`: The package of the tool.
- `configure`: Configures the settings, such as `s => s.Global()`, or `null` for none.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.
- `settings`: The settings of the command.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### ToolUninstallAsync(DotNetToolUninstallSettings, CancellationToken)

```csharp
public static Task<ToolResult> ToolUninstallAsync(DotNetToolUninstallSettings settings, CancellationToken cancellationToken = default)
```

Runs `dotnet tool uninstall` with `settings`.

Parameters:

- `settings`: The settings of the command.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### ToolUninstallAsync(string, Func\<DotNetToolUninstallSettings, DotNetToolUninstallSettings>?, CancellationToken)

```csharp
public static Task<ToolResult> ToolUninstallAsync(string package, Func<DotNetToolUninstallSettings, DotNetToolUninstallSettings>? configure = null, CancellationToken cancellationToken = default)
```

Runs `dotnet tool uninstall` with the settings that `configure` returns.

Parameters:

- `package`: The package of the tool.
- `configure`: Configures the settings, such as `s => s.Global()`, or `null` for none.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.
- `settings`: The settings of the command.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### ToolUpdate(DotNetToolUpdateSettings, CancellationToken)

```csharp
public static ToolResult ToolUpdate(DotNetToolUpdateSettings settings, CancellationToken cancellationToken = default)
```

Runs `dotnet tool update` with `settings`, like [`ToolUpdateAsync`](#toolupdateasyncdotnettoolupdatesettings-cancellationtoken), but waits for `dotnet` to exit.

Parameters:

- `settings`: The settings of the command.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### ToolUpdate(Func\<DotNetToolUpdateSettings, DotNetToolUpdateSettings>?, CancellationToken)

```csharp
public static ToolResult ToolUpdate(Func<DotNetToolUpdateSettings, DotNetToolUpdateSettings>? configure = null, CancellationToken cancellationToken = default)
```

Runs `dotnet tool update` with the settings that `configure` returns, like [`ToolUpdateAsync`](#toolupdateasyncfuncdotnettoolupdatesettings-dotnettoolupdatesettings-cancellationtoken), but waits for `dotnet` to exit.

Parameters:

- `configure`: Configures the settings, such as `s => s.All()`, or `null` for none.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.
- `settings`: The settings of the command.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### ToolUpdateAsync(DotNetToolUpdateSettings, CancellationToken)

```csharp
public static Task<ToolResult> ToolUpdateAsync(DotNetToolUpdateSettings settings, CancellationToken cancellationToken = default)
```

Runs `dotnet tool update` with `settings`.

Parameters:

- `settings`: The settings of the command.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

### ToolUpdateAsync(Func\<DotNetToolUpdateSettings, DotNetToolUpdateSettings>?, CancellationToken)

```csharp
public static Task<ToolResult> ToolUpdateAsync(Func<DotNetToolUpdateSettings, DotNetToolUpdateSettings>? configure = null, CancellationToken cancellationToken = default)
```

Runs `dotnet tool update` with the settings that `configure` returns.

Parameters:

- `configure`: Configures the settings, such as `s => s.All()`, or `null` for none.
- `cancellationToken`: Stops `dotnet` and the processes it started when canceled.
- `settings`: The settings of the command.

Returns: The exit code and output of `dotnet`. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): `dotnet` exited with a code other than 0, and failure isn't allowed.

## Fields

### FileName

```csharp
public const string FileName = "dotnet";
```

The file name of the tool, `dotnet`.
