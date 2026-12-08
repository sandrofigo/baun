using System.Diagnostics.CodeAnalysis;
using KeepAChangelog.IO;
using ParsedChangelog = KeepAChangelog.IO.Changelog;

namespace Baun.CI;

/// <summary>
/// A changelog in the <see href="https://keepachangelog.com/">Keep a Changelog</see> format, such as <c>CHANGELOG.md</c>.
/// </summary>
public sealed class Changelog
{
    /// <summary>
    /// The name of the changelog file that <see cref="Read"/> reads by default.
    /// </summary>
    public const string DefaultFileName = "CHANGELOG.md";

    private Changelog(ChangelogRelease? unreleased, IReadOnlyList<ChangelogRelease> releases, ChangelogRelease? latestRelease)
    {
        Unreleased = unreleased;
        Releases = releases;
        LatestRelease = latestRelease;
    }

    /// <summary>
    /// Gets the <c>[Unreleased]</c> section, or <see langword="null"/> if the changelog has none.
    /// </summary>
    public ChangelogRelease? Unreleased { get; }

    /// <summary>
    /// Gets the releases of the changelog in the order of the file, without the <c>[Unreleased]</c> section.
    /// </summary>
    public IReadOnlyList<ChangelogRelease> Releases { get; }

    /// <summary>
    /// Gets the release with the highest version, or <see langword="null"/> if the changelog has no releases.
    /// </summary>
    public ChangelogRelease? LatestRelease { get; }

    /// <summary>
    /// Reads the changelog file at <paramref name="path"/>.
    /// </summary>
    /// <param name="path">The path of the file. Defaults to <c>CHANGELOG.md</c> in <see cref="BaunBuild.RootDirectory"/>.</param>
    /// <exception cref="FileNotFoundException">The file doesn't exist.</exception>
    /// <exception cref="ChangelogFormatException">The file isn't in the Keep a Changelog format.</exception>
    public static Changelog Read(AbsolutePath? path = null)
    {
        path = ResolveExisting(path);
        return InFile(path, () => Parse(File.ReadAllText(path)));
    }

    /// <summary>
    /// Formats the changelog file at <paramref name="path"/> as Keep a Changelog does, for example with blank lines
    /// around headings and categories in the order Added, Changed, Deprecated, Removed, Fixed and Security. An already
    /// formatted file is left untouched.
    /// </summary>
    /// <param name="path">The path of the file. Defaults to <c>CHANGELOG.md</c> in <see cref="BaunBuild.RootDirectory"/>.</param>
    /// <exception cref="FileNotFoundException">The file doesn't exist.</exception>
    /// <exception cref="ChangelogFormatException">The file isn't in the Keep a Changelog format.</exception>
    public static void Format(AbsolutePath? path = null)
    {
        path = ResolveExisting(path);

        if (ParsedChangelog.IsFormattedFile(path))
        {
            return;
        }

        InFile(path, () =>
        {
            ParsedChangelog.FormatFile(path);
            return true;
        });
    }

    /// <summary>
    /// Formats the text of a changelog the same way <see cref="Format"/> formats a file.
    /// </summary>
    /// <returns>The formatted text, with the line endings of the current platform.</returns>
    /// <exception cref="ChangelogFormatException"><paramref name="text"/> isn't in the Keep a Changelog format.</exception>
    public static string FormatText(string text) => ParseRaw(text).ToString();

    /// <summary>
    /// Checks whether the changelog file at <paramref name="path"/> is valid and already formatted, meaning
    /// <see cref="Format"/> wouldn't change it. Line endings are ignored.
    /// </summary>
    /// <param name="path">The path of the file. Defaults to <c>CHANGELOG.md</c> in <see cref="BaunBuild.RootDirectory"/>.</param>
    /// <returns><see langword="false"/> if the file isn't formatted or isn't in the Keep a Changelog format.</returns>
    /// <exception cref="FileNotFoundException">The file doesn't exist.</exception>
    public static bool IsFormatted(AbsolutePath? path = null) => ParsedChangelog.IsFormattedFile(ResolveExisting(path));

    /// <summary>
    /// Checks whether the text of a changelog is valid and already formatted, meaning <see cref="FormatText"/>
    /// wouldn't change it. Line endings are ignored.
    /// </summary>
    /// <returns><see langword="false"/> if the text isn't formatted or isn't in the Keep a Changelog format.</returns>
    public static bool IsFormattedText(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        return ParsedChangelog.IsFormatted(text);
    }

    /// <summary>
    /// Checks whether the changelog file at <paramref name="path"/> is in the Keep a Changelog format, meaning
    /// <see cref="Read"/> won't throw a <see cref="ChangelogFormatException"/>.
    /// </summary>
    /// <param name="path">The path of the file. Defaults to <c>CHANGELOG.md</c> in <see cref="BaunBuild.RootDirectory"/>.</param>
    /// <exception cref="FileNotFoundException">The file doesn't exist.</exception>
    public static bool IsValid(AbsolutePath? path = null) => ParsedChangelog.IsValidFile(ResolveExisting(path));

    /// <summary>
    /// Checks whether the text of a changelog is in the Keep a Changelog format, meaning <see cref="Parse"/> won't
    /// throw a <see cref="ChangelogFormatException"/>.
    /// </summary>
    public static bool IsValidText(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        return ParsedChangelog.IsValid(text);
    }

    /// <summary>
    /// Parses a changelog from its text.
    /// </summary>
    /// <exception cref="ChangelogFormatException"><paramref name="text"/> isn't in the Keep a Changelog format.</exception>
    public static Changelog Parse(string text)
    {
        ParsedChangelog parsed = ParseRaw(text);

        Release? unreleased = parsed.GetUnreleased();
        Release? latest = parsed.GetLatestRelease();

        List<Release> released = parsed.Releases.Where(release => release != unreleased).ToList();
        ChangelogRelease[] releases = released.Select(release => Map(release, parsed.VersionLinks)).ToArray();

        return new Changelog(
            unreleased is null ? null : Map(unreleased, parsed.VersionLinks),
            releases,
            latest is null ? null : releases[released.IndexOf(latest)]);
    }

    /// <summary>
    /// Gets the release with <paramref name="version"/>, such as <c>1.2.3</c>.
    /// </summary>
    /// <exception cref="InvalidOperationException">The changelog has no release with <paramref name="version"/>.</exception>
    public ChangelogRelease GetRelease(string version) =>
        TryGetRelease(version, out ChangelogRelease? release)
            ? release
            : throw new InvalidOperationException(
                $"The changelog has no section for version {version}. Rename [Unreleased] to [{version}] with the release date and add a new, empty [Unreleased] section above it.");

    /// <summary>
    /// Gets the notes of the release with <paramref name="version"/>, such as <c>1.2.3</c>. The notes are the release's
    /// categories and entries as Markdown, without its <c>## [version] - date</c> heading, the same as
    /// <see cref="ChangelogRelease.Notes"/>.
    /// </summary>
    /// <remarks>
    /// Use them as the notes of a GitHub release, which shows its own title instead of the heading:
    /// <c>new GitHubRelease { Tag = tag, Notes = changelog.GetReleaseNotes("1.2.3") }</c>.
    /// </remarks>
    /// <exception cref="InvalidOperationException">The changelog has no release with <paramref name="version"/>.</exception>
    public string GetReleaseNotes(string version) => GetRelease(version).Notes;

    /// <summary>
    /// Tries to get the release with <paramref name="version"/>, such as <c>1.2.3</c>.
    /// </summary>
    /// <returns><see langword="true"/> if the changelog has a release with <paramref name="version"/>.</returns>
    public bool TryGetRelease(string version, [NotNullWhen(true)] out ChangelogRelease? release)
    {
        ArgumentNullException.ThrowIfNull(version);

        release = Releases.FirstOrDefault(candidate => candidate.Version == version);
        return release is not null;
    }

    private static AbsolutePath ResolveExisting(AbsolutePath? path)
    {
        path ??= BaunBuild.RootDirectory / DefaultFileName;

        return path.FileExists ? path : throw new FileNotFoundException($"The changelog {path} doesn't exist.", path);
    }

    private static ParsedChangelog ParseRaw(string text)
    {
        ArgumentNullException.ThrowIfNull(text);

        try
        {
            return ParsedChangelog.Parse(text);
        }
        catch (ChangelogParseException exception)
        {
            throw new ChangelogFormatException(exception.Message, exception.LineNumber, exception);
        }
    }

    private static T InFile<T>(AbsolutePath path, Func<T> action)
    {
        try
        {
            return action();
        }
        catch (ChangelogFormatException exception)
        {
            throw InvalidFile(path, exception.Message, exception.LineNumber, exception);
        }
        catch (ChangelogParseException exception)
        {
            throw InvalidFile(path, exception.Message, exception.LineNumber, exception);
        }
    }

    private static ChangelogFormatException InvalidFile(AbsolutePath path, string message, int lineNumber, Exception innerException) =>
        new($"{path} isn't a valid Keep a Changelog file. {message}", lineNumber, innerException);

    private static ChangelogRelease Map(Release release, List<VersionLink> links) =>
        new(
            release.Version,
            release.ReleaseDate?.ToDateOnly(),
            release.IsYanked,
            release.Categories
                .OrderBy(category => category.Type)
                .Select(category => new ChangelogCategory(
                    category.Type.ToString(), category.Entries.Select(entry => entry.Text.ReplaceLineEndings("\n")).ToArray()))
                .ToArray())
        {
            Link = links.FirstOrDefault(link => string.Equals(link.Version, release.Version, StringComparison.OrdinalIgnoreCase))?.Url,
        };
}
