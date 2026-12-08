---
title: "DotNetToolRunSettings"
description: "The settings of dotnet tool run, run by DotNet.ToolRun."
editUrl: false
---

Namespace: `Baun.Tools.DotNet` · Inherits from [`ToolSettings<DotNetToolRunSettings>`](../../baun/toolsettings-1/)

```csharp
public sealed class DotNetToolRunSettings : ToolSettings<DotNetToolRunSettings>
```

The settings of `dotnet tool run`, run by [`DotNet.ToolRun`](../../baun-tools-dotnet/dotnet/#toolrundotnettoolrunsettings-cancellationtoken).

## Constructors

### DotNetToolRunSettings(string)

```csharp
public DotNetToolRunSettings(string command)
```

Creates settings of `dotnet tool run`.

Parameters:

- `command`: The command name of the tool, such as `dotnet-ef`.

## Methods

### AllowRollForward

```csharp
public DotNetToolRunSettings AllowRollForward()
```

Adds `--allow-roll-forward`, so the tool can run on a newer .NET runtime if the one it targets isn't installed.

### ToolArguments

```csharp
public DotNetToolRunSettings ToolArguments(params string[] arguments)
```

Adds `--` and `arguments`, which are passed to the tool. Call it last, since every argument after it goes to the tool.

Parameters:

- `arguments`: The arguments of the tool.
