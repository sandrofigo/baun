---
title: "GitHubRelease"
description: "A release of a GitHub repository."
editUrl: false
---

Namespace: `Baun.CI.GitHub`

```csharp
public sealed class GitHubRelease
```

A release of a GitHub repository. Get an existing release with [`GitHubReleases.GetAsync`](../../baun-ci-github/githubreleases/#getasync) or create a new one, such as `new GitHubRelease { Tag = "v1.2.3" }`. Then change it and save it with [`GitHubReleases.CreateOrUpdateAsync`](../../baun-ci-github/githubreleases/#createorupdateasync).

Changing a release doesn't call GitHub. All changes, including added and removed assets, are sent when the release is saved.

## Constructors

### GitHubRelease()

```csharp
public GitHubRelease()
```

Creates a new release. Set at least its [`Tag`](#tag).

## Properties

### AddedAssets

```csharp
public IReadOnlyList<AbsolutePath> AddedAssets { get; }
```

Gets the files that are uploaded when the release is saved.

### Assets

```csharp
public IReadOnlyList<GitHubReleaseAsset> Assets { get; }
```

Gets the files attached to the release on GitHub, not including unsaved changes.

### Draft

```csharp
public bool Draft { get; set; }
```

Gets or sets whether the release is a draft, which only people with write access to the repository see. Setting it to `false` publishes a draft when the release is saved.

### Id

```csharp
public long? Id { get; }
```

Gets the ID of the release, or `null` if it isn't saved yet.

### Name

```csharp
public string? Name { get; set; }
```

Gets or sets the title of the release. If it's `null`, a new release is titled after its tag and an existing release keeps its title.

### Notes

```csharp
public string? Notes { get; set; }
```

Gets or sets the release notes, in Markdown, such as the notes from [`Changelog.GetReleaseNotes`](../../baun-ci/changelog/#getreleasenotes). If they're `null`, an existing release keeps its notes.

### Prerelease

```csharp
public bool Prerelease { get; set; }
```

Gets or sets whether the release is marked as a prerelease.

### RemovedAssets

```csharp
public IReadOnlyList<GitHubReleaseAsset> RemovedAssets { get; }
```

Gets the attached assets that are deleted when the release is saved.

### Repository

```csharp
public GitHubRepository? Repository { get; set; }
```

Gets or sets the repository of the release. If it's `null`, the release is saved to [`GitHubActions.Repository`](../../baun-ci-github/githubactions/#repository).

### Tag

```csharp
public required string Tag { get; set; }
```

Gets or sets the tag of the release, such as `v1.2.3`. If the tag doesn't exist, GitHub creates it when the release is published.

### Url

```csharp
public Uri? Url { get; }
```

Gets the URL of the release page on GitHub, or `null` if it isn't saved yet.

## Methods

### AddAsset

```csharp
public GitHubRelease AddAsset(AbsolutePath file)
```

Adds a file to upload as an asset when the release is saved. The asset is named after the file and replaces an attached asset with the same name.

Parameters:

- `file`: The file to attach.

Returns: This release.

Exceptions:

- `ArgumentException`: An added file has the same name.

### AddAssets

```csharp
public GitHubRelease AddAssets(IEnumerable<AbsolutePath> files)
```

Adds files to upload as assets when the release is saved. Each asset is named after its file and replaces an attached asset with the same name.

Parameters:

- `files`: The files to attach.

Returns: This release.

Exceptions:

- `ArgumentException`: Two files have the same name.

### RemoveAsset

```csharp
public bool RemoveAsset(string name)
```

Removes the asset named `name`. An added file won't be uploaded, and an attached asset is deleted when the release is saved.

Parameters:

- `name`: The file name of the asset, ignoring case.

Returns: Whether an asset with the name was added or attached.
