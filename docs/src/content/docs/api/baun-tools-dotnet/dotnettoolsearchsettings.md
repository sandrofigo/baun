---
title: "DotNetToolSearchSettings"
description: "The settings of dotnet tool search, run by DotNet.ToolSearch."
editUrl: false
---

Namespace: `Baun.Tools.DotNet` · Inherits from [`ToolSettings<DotNetToolSearchSettings>`](../../baun/toolsettings-1/)

```csharp
public sealed class DotNetToolSearchSettings : ToolSettings<DotNetToolSearchSettings>
```

The settings of `dotnet tool search`, run by [`DotNet.ToolSearch`](../../baun-tools-dotnet/dotnet/#toolsearchdotnettoolsearchsettings-cancellationtoken).

## Constructors

### DotNetToolSearchSettings(string)

```csharp
public DotNetToolSearchSettings(string searchTerm)
```

Creates settings of `dotnet tool search`.

Parameters:

- `searchTerm`: The text to search for in the package IDs and descriptions.

## Methods

### Detail

```csharp
public DotNetToolSearchSettings Detail()
```

Adds `--detail`, so the results show details.

### Prerelease

```csharp
public DotNetToolSearchSettings Prerelease()
```

Adds `--prerelease`, so prerelease packages are included.

### Skip

```csharp
public DotNetToolSearchSettings Skip(int count)
```

Adds `--skip`, the number of results to skip.

Parameters:

- `count`: The number of results.

### Take

```csharp
public DotNetToolSearchSettings Take(int count)
```

Adds `--take`, the number of results to return.

Parameters:

- `count`: The number of results.
