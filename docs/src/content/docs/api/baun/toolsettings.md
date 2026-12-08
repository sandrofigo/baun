---
title: "ToolSettings"
description: "The settings of a tool without typed settings, run by Tool.Run."
editUrl: false
---

Namespace: `Baun` · Inherits from [`ToolSettings<ToolSettings>`](../../baun/toolsettings-1/)

```csharp
public sealed class ToolSettings : ToolSettings<ToolSettings>
```

The settings of a tool without typed settings, run by [`Tool.Run`](../../baun/tool/#runstring-functoolsettings-toolsettings-cancellationtoken). Add its arguments with [`ToolSettings<TSelf>.WithArguments`](../../baun/toolsettings-1/#withargumentsstring).

## Constructors

### ToolSettings(string)

```csharp
public ToolSettings(string fileName)
```

Creates settings that run `fileName`.

Parameters:

- `fileName`: The tool to run, such as `gh`. It's searched in the `PATH`.
