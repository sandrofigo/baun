---
title: "GitHubReleaseAsset"
description: "A file attached to a GitHub release."
editUrl: false
---

Namespace: `Baun.CI.GitHub`

```csharp
public sealed record GitHubReleaseAsset
```

A file attached to a GitHub release.

## Constructors

### GitHubReleaseAsset(long, string, long, Uri)

```csharp
public GitHubReleaseAsset(long Id, string Name, long Size, Uri DownloadUrl)
```

A file attached to a GitHub release.

Parameters:

- `Id`: The ID of the asset.
- `Name`: The file name of the asset.
- `Size`: The size of the asset, in bytes.
- `DownloadUrl`: The URL to download the asset from.

## Properties

### DownloadUrl

```csharp
public Uri DownloadUrl { get; init; }
```

The URL to download the asset from.

### Id

```csharp
public long Id { get; init; }
```

The ID of the asset.

### Name

```csharp
public string Name { get; init; }
```

The file name of the asset.

### Size

```csharp
public long Size { get; init; }
```

The size of the asset, in bytes.
