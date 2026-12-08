---
title: "GitHubReleases"
description: "Gets, saves and deletes the releases of a GitHub repository."
editUrl: false
---

Namespace: `Baun.CI.GitHub`

```csharp
public static class GitHubReleases
```

Gets, saves and deletes the releases of a GitHub repository. Get an existing release with [`GetAsync`](#getasync) or create a new one, such as `new GitHubRelease { Tag = "v1.2.3" }`. Then change it and save it with [`CreateOrUpdateAsync`](#createorupdateasync).

The repository defaults to [`GitHubActions.Repository`](../../baun-ci-github/githubactions/#repository), the token to [`GitHubActions.Token`](../../baun-ci-github/githubactions/#token) and the API URL is [`GitHubActions.ApiUrl`](../../baun-ci-github/githubactions/#apiurl).

## Methods

### CreateOrUpdate

```csharp
public static GitHubRelease CreateOrUpdate(GitHubRelease release, string? token = null, CancellationToken cancellationToken = default)
```

Saves `release` to GitHub. Like [`CreateOrUpdateAsync`](#createorupdateasync), but waits until the release is saved and the uploads are done.

Parameters:

- `release`: The release to save.
- `token`: A token that may write releases of the repository. Defaults to [`GitHubActions.Token`](../../baun-ci-github/githubactions/#token).
- `cancellationToken`: A token to cancel the operation.

Returns: `release`, with the values from GitHub.

Exceptions:

- `ArgumentException`: The tag of `release` or `token` is empty.
- `FileNotFoundException`: An added asset doesn't exist.
- `InvalidOperationException`: [`GitHubRelease.Repository`](../../baun-ci-github/githubrelease/#repository) and [`GitHubActions.Repository`](../../baun-ci-github/githubactions/#repository) are `null`, or `token` isn't passed and [`GitHubActions.Token`](../../baun-ci-github/githubactions/#token) is `null`.

### CreateOrUpdateAsync

```csharp
public static Task<GitHubRelease> CreateOrUpdateAsync(GitHubRelease release, string? token = null, CancellationToken cancellationToken = default)
```

Saves `release` to GitHub. Creates the release, or updates it if it already exists, even as a draft, so a step that calls this can safely run again. Then uploads the added assets and deletes the removed ones.

A release from [`GetAsync`](#getasync) or an earlier save is updated by its ID. A new release is matched to an existing one by its tag. The title and notes of an existing release are kept if they're `null`, and the draft and prerelease flags are set as they are on `release`.

An added asset replaces an attached asset with the same name. If the release is to be published and has added assets, it stays a draft until the uploads finish, so it's never visible without them. If the tag doesn't exist, GitHub creates it when the release is published.

Afterwards, `release` has the values from GitHub, such as its ID, URL and assets.

```csharp
var release = new GitHubRelease { Tag = "v1.2.3", Notes = notes };
release.AddAsset(RootDirectory / "artifacts" / "app.zip");
await GitHubReleases.CreateOrUpdateAsync(release);
```

Parameters:

- `release`: The release to save.
- `token`: A token that may write releases of the repository, such as `secrets.GITHUB_TOKEN` of a workflow with `contents: write`. Defaults to [`GitHubActions.Token`](../../baun-ci-github/githubactions/#token).
- `cancellationToken`: A token to cancel the operation.

Returns: `release`, with the values from GitHub.

Exceptions:

- `ArgumentException`: The tag of `release` or `token` is empty.
- `FileNotFoundException`: An added asset doesn't exist.
- `InvalidOperationException`: [`GitHubRelease.Repository`](../../baun-ci-github/githubrelease/#repository) and [`GitHubActions.Repository`](../../baun-ci-github/githubactions/#repository) are `null`, or `token` isn't passed and [`GitHubActions.Token`](../../baun-ci-github/githubactions/#token) is `null`.

### Delete

```csharp
public static void Delete(GitHubRelease release, string? token = null, CancellationToken cancellationToken = default)
```

Deletes `release` from GitHub but keeps its tag. Like [`DeleteAsync`](#deleteasync), but waits for GitHub to answer.

Parameters:

- `release`: The release to delete, from [`Get`](#get) or [`CreateOrUpdate`](#createorupdate).
- `token`: A token that may write releases of the repository. Defaults to [`GitHubActions.Token`](../../baun-ci-github/githubactions/#token).
- `cancellationToken`: A token to cancel the operation.

Exceptions:

- `ArgumentException`: `token` is empty.
- `InvalidOperationException`: `release` isn't on GitHub, or `token` isn't passed and [`GitHubActions.Token`](../../baun-ci-github/githubactions/#token) is `null`.

### DeleteAsync

```csharp
public static Task DeleteAsync(GitHubRelease release, string? token = null, CancellationToken cancellationToken = default)
```

Deletes `release` from GitHub but keeps its tag. Afterwards, saving `release` creates it again as a new release.

Parameters:

- `release`: The release to delete, from [`GetAsync`](#getasync) or [`CreateOrUpdateAsync`](#createorupdateasync).
- `token`: A token that may write releases of the repository. Defaults to [`GitHubActions.Token`](../../baun-ci-github/githubactions/#token).
- `cancellationToken`: A token to cancel the operation.

Exceptions:

- `ArgumentException`: `token` is empty.
- `InvalidOperationException`: `release` isn't on GitHub, or `token` isn't passed and [`GitHubActions.Token`](../../baun-ci-github/githubactions/#token) is `null`.

### Get

```csharp
public static GitHubRelease? Get(string tag, bool includeDrafts = true, GitHubRepository? repository = null, string? token = null, CancellationToken cancellationToken = default)
```

Gets the release for `tag`, or `null` if there's none. Like [`GetAsync`](#getasync), but waits for GitHub to answer.

Parameters:

- `tag`: The tag of the release, such as `v1.2.3`.
- `includeDrafts`: Whether to also find a draft release for `tag`.
- `repository`: The repository of the release. Defaults to [`GitHubActions.Repository`](../../baun-ci-github/githubactions/#repository).
- `token`: A token that may read releases of the repository. Defaults to [`GitHubActions.Token`](../../baun-ci-github/githubactions/#token).
- `cancellationToken`: A token to cancel the operation.

Returns: The release, or `null`.

Exceptions:

- `ArgumentException`: `tag` or `token` is empty.
- `InvalidOperationException`: `repository` isn't passed and [`GitHubActions.Repository`](../../baun-ci-github/githubactions/#repository) is `null`, or `token` isn't passed and [`GitHubActions.Token`](../../baun-ci-github/githubactions/#token) is `null`.

### GetAsync

```csharp
public static Task<GitHubRelease?> GetAsync(string tag, bool includeDrafts = true, GitHubRepository? repository = null, string? token = null, CancellationToken cancellationToken = default)
```

Gets the release for `tag`, or `null` if there's none. Change the returned release, then save the changes with [`CreateOrUpdateAsync`](#createorupdateasync).

```csharp
GitHubRelease? release = await GitHubReleases.GetAsync("v1.2.3");
release!.Name = "Version 1.2.3";
await GitHubReleases.CreateOrUpdateAsync(release);
```

Parameters:

- `tag`: The tag of the release, such as `v1.2.3`.
- `includeDrafts`: Whether to also find a draft release for `tag`.
- `repository`: The repository of the release. Defaults to [`GitHubActions.Repository`](../../baun-ci-github/githubactions/#repository).
- `token`: A token that may read releases of the repository. Defaults to [`GitHubActions.Token`](../../baun-ci-github/githubactions/#token).
- `cancellationToken`: A token to cancel the operation.

Returns: The release, or `null`.

Exceptions:

- `ArgumentException`: `tag` or `token` is empty.
- `InvalidOperationException`: `repository` isn't passed and [`GitHubActions.Repository`](../../baun-ci-github/githubactions/#repository) is `null`, or `token` isn't passed and [`GitHubActions.Token`](../../baun-ci-github/githubactions/#token) is `null`.
