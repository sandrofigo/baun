using System.Text.RegularExpressions;

partial class Build
{
    /// <summary>
    /// Gets the version from the tag of the current commit, for example 1.2.3 from v1.2.3.
    /// </summary>
    string GetVersionFromTag()
    {
        string tag = Assert.NotNull(Repository.GetCurrentTag(), "This step only runs on a commit with a release tag, such as v1.2.3.");
        Assert.True(Regex.IsMatch(tag, @"^v[0-9]+\.[0-9]+\.[0-9]+(-[0-9A-Za-z.-]+)?$"), $"The tag '{tag}' is not a version such as v1.2.3 or v1.2.3-preview.1.");

        return tag[1..];
    }

    /// <summary>
    /// Gets the version from the tag of the current commit, or <see langword="null"/> if the commit has no tag.
    /// </summary>
    string? ReleaseVersion => Repository.GetCurrentTag() is null ? null : GetVersionFromTag();
}
