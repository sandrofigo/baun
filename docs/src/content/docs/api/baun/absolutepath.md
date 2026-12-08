---
title: "AbsolutePath"
description: "An absolute path of a file or directory, such as BaunBuild.RootDirectory."
editUrl: false
---

Namespace: `Baun`

```csharp
public sealed class AbsolutePath : IEquatable<AbsolutePath>
```

An absolute path of a file or directory, such as `BaunBuild.RootDirectory`.

Combine a path with a relative one using `/`, for example `RootDirectory / "artifacts" / "packages"`. An absolute path converts to a `string` implicitly, so it can be passed to `File`, `Directory` and `Path` methods. A string converts to an absolute path with an explicit cast: `(AbsolutePath)"/tmp/output"`. Paths are compared case-insensitively on Windows and macOS.

## Properties

### DirectoryExists

```csharp
public bool DirectoryExists { get; }
```

Gets whether a directory exists at this path.

### Exists

```csharp
public bool Exists { get; }
```

Gets whether a file or a directory exists at this path.

### Extension

```csharp
public string Extension { get; }
```

Gets the extension of the file, including the period, such as `.cs`, or an empty string if it has none.

### FileExists

```csharp
public bool FileExists { get; }
```

Gets whether a file exists at this path.

### Name

```csharp
public string Name { get; }
```

Gets the name of the file or directory, with its extension, or an empty string for a root such as `C:\`.

### NameWithoutExtension

```csharp
public string NameWithoutExtension { get; }
```

Gets the name of the file or directory without its extension, such as `App` for `App.cs`.

### Parent

```csharp
public AbsolutePath? Parent { get; }
```

Gets the directory that contains this path, or `null` for a root such as `C:\` or `/`.

## Methods

### AppendAllLines

```csharp
public AbsolutePath AppendAllLines(IEnumerable<string> lines)
```

Appends `lines` to the file at this path as UTF-8, each followed by a line break. Creates the file and its parent directories if they don't exist.

Parameters:

- `lines`: The lines to append.

Returns: This path.

### AppendAllText

```csharp
public AbsolutePath AppendAllText(string content)
```

Appends `content` to the file at this path as UTF-8, creating the file and its parent directories if they don't exist.

Parameters:

- `content`: The text to append.

Returns: This path.

### CopyTo

```csharp
public AbsolutePath CopyTo(AbsolutePath target, bool overwrite = false)
```

Copies the file or directory at this path, including everything in the directory, to `target`. Creates the parent directories of `target` if needed. If the target directory already exists, the copied files are merged into it.

Parameters:

- `target`: The path of the copy, not the directory to copy into. To copy into a directory, pass `directory / path.Name`.
- `overwrite`: Whether to overwrite existing files. Otherwise an existing file throws.

Returns: `target`.

Exceptions:

- `FileNotFoundException`: Neither a file nor a directory exists at this path.
- `IOException`: A file exists at the target and `overwrite` is `false`, or the target is this path or inside it.

### CreateDirectory

```csharp
public AbsolutePath CreateDirectory()
```

Creates the directory at this path, with its parents, unless it already exists.

Returns: This path.

### CreateOrCleanDirectory

```csharp
public AbsolutePath CreateOrCleanDirectory()
```

Creates the directory at this path, or empties it if it already exists. Use it, for example, to start a build with an empty output directory.

Returns: This path.

### Delete

```csharp
public void Delete()
```

Deletes the file or directory at this path, including everything in the directory. Does nothing if neither exists.

Read-only files and directories, such as those in a `.git` folder, are deleted too.

### GlobDirectories

```csharp
public IReadOnlyList<AbsolutePath> GlobDirectories(params string[] patterns)
```

Returns the directories in this directory and its subdirectories that match `patterns`, sorted by path.

The patterns work as in [`GlobFiles`](#globfiles).

Parameters:

- `patterns`: The patterns to match, such as `**/bin`.

### GlobFiles

```csharp
public IReadOnlyList<AbsolutePath> GlobFiles(params string[] patterns)
```

Returns the files in this directory and its subdirectories that match `patterns`, sorted by path.

Patterns are relative to this directory and use `/` as the separator. `*` matches any characters in a name, and `**` matches any number of directories, as in `**/*.csproj`. A pattern that starts with `!` excludes what it matches, as in `!**/bin/**`. A directory that doesn't exist has no files, and subdirectories that can't be read are skipped.

Parameters:

- `patterns`: The patterns to match, such as `src/**/*.cs`.

### MoveTo

```csharp
public AbsolutePath MoveTo(AbsolutePath target, bool overwrite = false)
```

Moves the file or directory at this path to `target`. Creates the parent directories of `target` if needed.

Parameters:

- `target`: The new path, not the directory to move into. To move into a directory, pass `directory / path.Name`.
- `overwrite`: Whether to replace an existing file or directory at `target`. Otherwise an existing one throws.

Returns: `target`.

Exceptions:

- `FileNotFoundException`: Neither a file nor a directory exists at this path.
- `IOException`: The target exists and `overwrite` is `false`, or the target is a directory that contains this path.

### ReadAllLines

```csharp
public string[] ReadAllLines()
```

Reads the lines of the file at this path.

Exceptions:

- `FileNotFoundException`: The file doesn't exist.

### ReadAllText

```csharp
public string ReadAllText()
```

Reads the file at this path as one string.

Exceptions:

- `FileNotFoundException`: The file doesn't exist.

### ReadJson\<T>

```csharp
public T? ReadJson<T>(JsonSerializerOptions? options = null)
```

Reads the JSON in the file at this path as a `T`.

By default, property names are matched case-insensitively, and comments and trailing commas are allowed. `options` replace these defaults.

Parameters:

- `options`: The options to deserialize with instead of the defaults.

Returns: The value, or `null` if the file contains the JSON `null`.

Exceptions:

- `FileNotFoundException`: The file doesn't exist.
- `JsonException`: The file isn't valid JSON for `T`.

### ToString

```csharp
public override string ToString()
```

Returns the path as a string.

### UnzipTo

```csharp
public AbsolutePath UnzipTo(AbsolutePath directory, bool overwrite = false)
```

Extracts the zip archive at this path into `directory`. Creates the directory if it doesn't exist, or merges the extracted files into it if it does.

Parameters:

- `directory`: The directory to extract into.
- `overwrite`: Whether to overwrite existing files. Otherwise an existing file throws.

Returns: `directory`.

Exceptions:

- `FileNotFoundException`: The archive doesn't exist.
- `IOException`: A file in the archive exists in `directory` and `overwrite` is `false`.

### WriteAllLines

```csharp
public AbsolutePath WriteAllLines(IEnumerable<string> lines)
```

Writes `lines` to the file at this path as UTF-8, each followed by a line break. Replaces the file if it exists and creates its parent directories if needed.

Parameters:

- `lines`: The lines to write.

Returns: This path.

### WriteAllText

```csharp
public AbsolutePath WriteAllText(string content)
```

Writes `content` to the file at this path as UTF-8. Replaces the file if it exists and creates its parent directories if needed.

Parameters:

- `content`: The text to write.

Returns: This path.

### WriteJson\<T>

```csharp
public AbsolutePath WriteJson<T>(T? value, bool indented = true, JsonSerializerOptions? options = null)
```

Writes `value` as JSON to the file at this path. Replaces the file if it exists and creates its parent directories if needed.

Properties keep the names they have in C#, unless `options` sets a naming policy, such as `JsonNamingPolicy.CamelCase`.

Parameters:

- `value`: The value to write.
- `indented`: Whether to format the JSON with line breaks and indentation, or write it on one line.
- `options`: The options to serialize with instead of the defaults. `indented` overrides their `JsonSerializerOptions.WriteIndented`.

Returns: This path.

### ZipTo

```csharp
public AbsolutePath ZipTo(AbsolutePath archive, CompressionLevel compressionLevel = CompressionLevel.Optimal, bool overwrite = false)
```

Zips the file or directory at this path into `archive`, creating the archive's parent directories if needed. For a directory, its files and subdirectories go to the root of the archive, without the directory itself. A file becomes the archive's only entry.

Parameters:

- `archive`: The path of the archive, such as `artifacts / "app.zip"`.
- `compressionLevel`: How much to compress the files.
- `overwrite`: Whether to replace an existing archive. Otherwise an existing one throws.

Returns: `archive`.

Exceptions:

- `FileNotFoundException`: Neither a file nor a directory exists at this path.
- `IOException`: The archive exists and `overwrite` is `false`, or the archive is this path or inside it.

## Operators

### operator /(AbsolutePath, string)

```csharp
public static AbsolutePath operator /(AbsolutePath left, string right)
```

Combines `left` with the relative path `right`, which may contain several segments and `..`, such as `"src/app"` or `"../other"`.

Exceptions:

- `ArgumentException`: `right` is rooted.

### operator ==(AbsolutePath?, AbsolutePath?)

```csharp
public static bool operator ==(AbsolutePath? left, AbsolutePath? right)
```

Returns whether `left` and `right` are the same path.

### explicit operator AbsolutePath(string)

```csharp
public static explicit operator AbsolutePath(string path)
```

Converts `path` to an absolute path.

Exceptions:

- `ArgumentException`: `path` isn't an absolute path.

### implicit operator string(AbsolutePath)

```csharp
public static implicit operator string(AbsolutePath path)
```

Converts `path` to a `string`.

### operator !=(AbsolutePath?, AbsolutePath?)

```csharp
public static bool operator !=(AbsolutePath? left, AbsolutePath? right)
```

Returns whether `left` and `right` are different paths.
