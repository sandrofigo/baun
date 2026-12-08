---
title: "DotNetToolListSettings"
description: "The settings of dotnet tool list, run by DotNet.ToolList."
editUrl: false
---

Namespace: `Baun.Tools.DotNet` · Inherits from [`ToolSettings<DotNetToolListSettings>`](../../baun/toolsettings-1/)

```csharp
public sealed class DotNetToolListSettings : ToolSettings<DotNetToolListSettings>
```

The settings of `dotnet tool list`, run by [`DotNet.ToolList`](../../baun-tools-dotnet/dotnet/#toollistdotnettoollistsettings-cancellationtoken).

## Constructors

### DotNetToolListSettings()

```csharp
public DotNetToolListSettings()
```

Creates settings of `dotnet tool list`.

## Methods

### Format

```csharp
public DotNetToolListSettings Format(DotNetToolListFormat format)
```

Adds `--format`, the output format of the list.

Parameters:

- `format`: The output format.

### Global

```csharp
public DotNetToolListSettings Global()
```

Adds `--global`, so the tools installed for the current user are listed.

### Local

```csharp
public DotNetToolListSettings Local()
```

Adds `--local`, so the tools of the local tool manifest are listed.

### Package

```csharp
public DotNetToolListSettings Package(string package)
```

Adds the package of the tool to list instead of all tools.

Parameters:

- `package`: The package of the tool.

### ToolPath

```csharp
public DotNetToolListSettings ToolPath(string directory)
```

Adds `--tool-path`, the directory that contains the tools.

Parameters:

- `directory`: The directory.
