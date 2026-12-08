---
title: "DotNetNuGetPushSettings"
description: "The settings of dotnet nuget push, run by DotNet.NuGetPush."
editUrl: false
---

Namespace: `Baun.Tools.DotNet` · Inherits from [`ToolSettings<DotNetNuGetPushSettings>`](../../baun/toolsettings-1/)

```csharp
public sealed class DotNetNuGetPushSettings : ToolSettings<DotNetNuGetPushSettings>
```

The settings of `dotnet nuget push`, run by [`DotNet.NuGetPush`](../../baun-tools-dotnet/dotnet/#nugetpushdotnetnugetpushsettings-cancellationtoken).

## Constructors

### DotNetNuGetPushSettings(string)

```csharp
public DotNetNuGetPushSettings(string package)
```

Creates settings of `dotnet nuget push`.

Parameters:

- `package`: The package to push, or a pattern such as `artifacts/*.nupkg`.

## Methods

### ApiKey

```csharp
public DotNetNuGetPushSettings ApiKey(string apiKey)
```

Adds `--api-key` with `apiKey` as a secret, so it's logged as `***`.

Parameters:

- `apiKey`: The API key of the package source.

### SkipDuplicate

```csharp
public DotNetNuGetPushSettings SkipDuplicate()
```

Adds `--skip-duplicate`, so a package whose version already exists is skipped instead of failing the push.

### Source

```csharp
public DotNetNuGetPushSettings Source(string source)
```

Adds `--source`, the package source to push to, such as `https://api.nuget.org/v3/index.json`.

Parameters:

- `source`: The URL or name of the package source.
