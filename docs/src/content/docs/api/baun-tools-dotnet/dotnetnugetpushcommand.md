---
title: "DotNetNuGetPushCommand"
description: "A dotnet nuget push command, which DotNet.NuGetPush creates."
editUrl: false
---

Namespace: `Baun.Tools.DotNet` · Inherits from [`ToolCommand<DotNetNuGetPushCommand>`](../../baun/toolcommand-1/)

```csharp
public sealed class DotNetNuGetPushCommand : ToolCommand<DotNetNuGetPushCommand>
```

A `dotnet nuget push` command, which [`DotNet.NuGetPush`](../../baun-tools-dotnet/dotnet/#nugetpush) creates.

## Methods

### ApiKey

```csharp
public DotNetNuGetPushCommand ApiKey(string apiKey)
```

Adds `--api-key` with `apiKey` as a secret, so it's logged as `***`.

Parameters:

- `apiKey`: The API key of the package source.

### SkipDuplicate

```csharp
public DotNetNuGetPushCommand SkipDuplicate()
```

Adds `--skip-duplicate`, so a package whose version already exists is skipped instead of failing the push.

### Source

```csharp
public DotNetNuGetPushCommand Source(string source)
```

Adds `--source`, the package source to push to, such as `https://api.nuget.org/v3/index.json`.

Parameters:

- `source`: The URL or name of the package source.
