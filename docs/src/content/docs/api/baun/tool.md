---
title: "Tool"
description: "Runs command-line tools, such as gh, and writes their output to the log."
editUrl: false
---

Namespace: `Baun`

```csharp
public static class Tool
```

Runs command-line tools, such as `gh`, and writes their output to the log. Tools with typed settings, such as `DotNet` and `Git`, have their own class.

Each run first logs the command as [`LogLevel.Information`](../../baun-logging/loglevel/), such as `› gh release view`. Arguments added with [`ToolSettings<TSelf>.WithSecret`](../../baun/toolsettings-1/#withsecret) are logged as `***`, including in the tool's output.

Each line the tool writes goes to a [`ToolLogger`](../../baun/toollogger/), which picks its level. The default one, [`Logger`](#logger), logs each line of the standard output as [`LogLevel.Debug`](../../baun-logging/loglevel/), and each line of the standard error as [`LogLevel.Warning`](../../baun-logging/loglevel/), since many tools write progress there. The lines are logged as they are, so braces in them don't count as message template properties.

## Properties

### Logger

```csharp
public static ToolLogger Logger { get; set; }
```

Gets or sets the logger that writes the output of the tools that [`Run`](#runstring-functoolsettings-toolsettings-cancellationtoken) runs, unless their settings set one with [`ToolSettings<TSelf>.WithLogger`](../../baun/toolsettings-1/#withlogger). Defaults to [`ToolLogger.Default`](../../baun/toollogger/#default).

## Methods

### Run(string, Func\<ToolSettings, ToolSettings>?, CancellationToken)

```csharp
public static ToolResult Run(string fileName, Func<ToolSettings, ToolSettings>? configure = null, CancellationToken cancellationToken = default)
```

Runs `fileName` with the settings that `configure` returns, and throws if it fails. Like [`RunAsync`](#runasyncstring-functoolsettings-toolsettings-cancellationtoken), but waits for the tool to exit.

Parameters:

- `fileName`: The tool to run, such as `gh`. It's searched in the `PATH`.
- `configure`: Configures the settings, such as `s => s.WithArguments("release", "view")`, or `null` to run the tool without arguments.
- `cancellationToken`: Stops the tool and the processes it started when canceled.

Returns: The exit code and output of the tool. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): The tool exited with a code other than 0, and failure isn't allowed.

### Run\<TSettings>(TSettings, CancellationToken)

```csharp
public static ToolResult Run<TSettings>(TSettings settings, CancellationToken cancellationToken = default)
    where TSettings : ToolSettings<TSettings>
```

Runs the tool of `settings`, and throws if it fails. Like [`RunAsync`](#runasynctsettingstsettings-cancellationtoken), but waits for the tool to exit.

Type parameters:

- `TSettings`: The type of the settings, such as [`ToolSettings`](../../baun/toolsettings/).

Parameters:

- `settings`: The tool, its arguments and how to run it.
- `cancellationToken`: Stops the tool and the processes it started when canceled.

Returns: The exit code and output of the tool. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): The tool exited with a code other than 0, and failure isn't allowed.

### RunAsync(string, Func\<ToolSettings, ToolSettings>?, CancellationToken)

```csharp
public static Task<ToolResult> RunAsync(string fileName, Func<ToolSettings, ToolSettings>? configure = null, CancellationToken cancellationToken = default)
```

Runs `fileName` with the settings that `configure` returns, and throws if it fails, unless they allow it with [`ToolSettings<TSelf>.WithAllowFailure`](../../baun/toolsettings-1/#withallowfailure).

Parameters:

- `fileName`: The tool to run, such as `gh`. It's searched in the `PATH`.
- `configure`: Configures the settings, such as `s => s.WithArguments("release", "view")`, or `null` to run the tool without arguments.
- `cancellationToken`: Stops the tool and the processes it started when canceled.

Returns: The exit code and output of the tool. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): The tool exited with a code other than 0, and failure isn't allowed.
- `InvalidOperationException`: The tool couldn't be started, for example because it isn't installed or the working directory doesn't exist.

### RunAsync\<TSettings>(TSettings, CancellationToken)

```csharp
public static Task<ToolResult> RunAsync<TSettings>(TSettings settings, CancellationToken cancellationToken = default)
    where TSettings : ToolSettings<TSettings>
```

Runs the tool of `settings`, and throws if it fails, unless they allow it with [`ToolSettings<TSelf>.WithAllowFailure`](../../baun/toolsettings-1/#withallowfailure). It also runs the typed settings of other tools, which derive from [`ToolSettings<TSelf>`](../../baun/toolsettings-1/).

Type parameters:

- `TSettings`: The type of the settings, such as [`ToolSettings`](../../baun/toolsettings/).

Parameters:

- `settings`: The tool, its arguments and how to run it.
- `cancellationToken`: Stops the tool and the processes it started when canceled.

Returns: The exit code and output of the tool. The output isn't masked, so it includes secrets.

Exceptions:

- [`ToolException`](../../baun/toolexception/): The tool exited with a code other than 0, and failure isn't allowed.
- `InvalidOperationException`: The tool couldn't be started, for example because it isn't installed or the working directory doesn't exist.
