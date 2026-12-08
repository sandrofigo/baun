---
title: "Changelog"
description: "A changelog in the Keep a Changelog format, such as CHANGELOG.md."
editUrl: false
---

Namespace: `Baun.CI`

```csharp
public sealed class Changelog
```

A changelog in the [Keep a Changelog](https://keepachangelog.com/) format, such as `CHANGELOG.md`.

## Properties

### LatestRelease

```csharp
public ChangelogRelease? LatestRelease { get; }
```

Gets the release with the highest version, or `null` if the changelog has no releases.

### Releases

```csharp
public IReadOnlyList<ChangelogRelease> Releases { get; }
```

Gets the releases of the changelog in the order of the file, without the `[Unreleased]` section.

### Unreleased

```csharp
public ChangelogRelease? Unreleased { get; }
```

Gets the `[Unreleased]` section, or `null` if the changelog has none.

## Methods

### Format

```csharp
public static void Format(AbsolutePath? path = null)
```

Formats the changelog file at `path` as Keep a Changelog does, for example with blank lines around headings and categories in the order Added, Changed, Deprecated, Removed, Fixed and Security. An already formatted file is left untouched.

Parameters:

- `path`: The path of the file. Defaults to `CHANGELOG.md` in [`BaunBuild.RootDirectory`](../../baun/baunbuild/#rootdirectory).

Exceptions:

- `FileNotFoundException`: The file doesn't exist.
- [`ChangelogFormatException`](../../baun-ci/changelogformatexception/): The file isn't in the Keep a Changelog format.

### FormatText

```csharp
public static string FormatText(string text)
```

Formats the text of a changelog the same way [`Format`](#format) formats a file.

Returns: The formatted text, with the line endings of the current platform.

Exceptions:

- [`ChangelogFormatException`](../../baun-ci/changelogformatexception/): `text` isn't in the Keep a Changelog format.

### GetRelease

```csharp
public ChangelogRelease GetRelease(string version)
```

Gets the release with `version`, such as `1.2.3`.

Exceptions:

- `InvalidOperationException`: The changelog has no release with `version`.

### GetReleaseNotes

```csharp
public string GetReleaseNotes(string version)
```

Gets the notes of the release with `version`, such as `1.2.3`. The notes are the release's categories and entries as Markdown, without its `## [version] - date` heading, the same as [`ChangelogRelease.Notes`](../../baun-ci/changelogrelease/#notes).

Use them as the notes of a GitHub release, which shows its own title instead of the heading: `new GitHubRelease { Tag = tag, Notes = changelog.GetReleaseNotes("1.2.3") }`.

Exceptions:

- `InvalidOperationException`: The changelog has no release with `version`.

### IsFormatted

```csharp
public static bool IsFormatted(AbsolutePath? path = null)
```

Checks whether the changelog file at `path` is valid and already formatted, meaning [`Format`](#format) wouldn't change it. Line endings are ignored.

Parameters:

- `path`: The path of the file. Defaults to `CHANGELOG.md` in [`BaunBuild.RootDirectory`](../../baun/baunbuild/#rootdirectory).

Returns: `false` if the file isn't formatted or isn't in the Keep a Changelog format.

Exceptions:

- `FileNotFoundException`: The file doesn't exist.

### IsFormattedText

```csharp
public static bool IsFormattedText(string text)
```

Checks whether the text of a changelog is valid and already formatted, meaning [`FormatText`](#formattext) wouldn't change it. Line endings are ignored.

Returns: `false` if the text isn't formatted or isn't in the Keep a Changelog format.

### IsValid

```csharp
public static bool IsValid(AbsolutePath? path = null)
```

Checks whether the changelog file at `path` is in the Keep a Changelog format, meaning [`Read`](#read) won't throw a [`ChangelogFormatException`](../../baun-ci/changelogformatexception/).

Parameters:

- `path`: The path of the file. Defaults to `CHANGELOG.md` in [`BaunBuild.RootDirectory`](../../baun/baunbuild/#rootdirectory).

Exceptions:

- `FileNotFoundException`: The file doesn't exist.

### IsValidText

```csharp
public static bool IsValidText(string text)
```

Checks whether the text of a changelog is in the Keep a Changelog format, meaning [`Parse`](#parse) won't throw a [`ChangelogFormatException`](../../baun-ci/changelogformatexception/).

### Parse

```csharp
public static Changelog Parse(string text)
```

Parses a changelog from its text.

Exceptions:

- [`ChangelogFormatException`](../../baun-ci/changelogformatexception/): `text` isn't in the Keep a Changelog format.

### Read

```csharp
public static Changelog Read(AbsolutePath? path = null)
```

Reads the changelog file at `path`.

Parameters:

- `path`: The path of the file. Defaults to `CHANGELOG.md` in [`BaunBuild.RootDirectory`](../../baun/baunbuild/#rootdirectory).

Exceptions:

- `FileNotFoundException`: The file doesn't exist.
- [`ChangelogFormatException`](../../baun-ci/changelogformatexception/): The file isn't in the Keep a Changelog format.

### TryGetRelease

```csharp
public bool TryGetRelease(string version, out ChangelogRelease? release)
```

Tries to get the release with `version`, such as `1.2.3`.

Returns: `true` if the changelog has a release with `version`.

## Fields

### DefaultFileName

```csharp
public const string DefaultFileName = "CHANGELOG.md";
```

The name of the changelog file that [`Read`](#read) reads by default.
