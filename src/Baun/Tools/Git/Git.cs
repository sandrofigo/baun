namespace Baun.Tools.Git;

/// <summary>
/// Runs <c>git</c> and reads information about the repository, such as <see cref="GetCurrentTagAsync"/>,
/// <see cref="GetCurrentTagsAsync"/>, <see cref="GetCurrentBranchAsync"/>, <see cref="GetBranchesAsync"/>, <see cref="GetRemoteBranchesAsync"/> and <see cref="GetDefaultBranchAsync"/>. It writes the output of git with <see cref="Logger"/>, which logs its errors and
/// warnings as such.
/// </summary>
public static class Git
{
    /// <summary>
    /// The file name of the tool, <c>git</c>.
    /// </summary>
    public const string FileName = "git";

    /// <summary>
    /// The name of the remote that <see cref="GetDefaultBranchAsync"/> reads by default, <c>origin</c>.
    /// </summary>
    public const string DefaultRemote = "origin";

    private const string BranchRefPrefix = "ref: refs/heads/";

    private static ToolLogger logger = new GitLogger();

    /// <summary>
    /// Gets or sets the logger of the commands created from now on. Defaults to a <see cref="GitLogger"/>. Set it to a
    /// class derived from <see cref="GitLogger"/> to change how the output of all <c>git</c> commands is logged, or use
    /// <see cref="ToolCommand.Logger"/> to change it for one command only.
    /// </summary>
    public static ToolLogger Logger
    {
        get => logger;
        set => logger = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Returns a command that runs <c>git</c> with <paramref name="arguments"/>, to add more arguments to and run with
    /// <see cref="ToolCommand.RunAsync"/>.
    /// </summary>
    /// <param name="arguments">The arguments, each passed as it is, so an argument with spaces doesn't need quotes.</param>
    public static ToolCommand Command(params string[] arguments) =>
        Tool.Command(FileName).Logger(Logger).Arguments(arguments);

    /// <summary>
    /// Runs <c>git</c> with <paramref name="arguments"/> in the current directory, and throws if it fails.
    /// </summary>
    /// <param name="arguments">The arguments, each passed as it is, so an argument with spaces doesn't need quotes.</param>
    /// <returns>What git wrote.</returns>
    /// <exception cref="ToolException">git exited with a code other than 0.</exception>
    public static Task<ToolResult> RunAsync(params string[] arguments) => Command(arguments).RunAsync();

    /// <summary>
    /// Runs <c>git</c> with <paramref name="arguments"/>, and throws if it fails.
    /// </summary>
    /// <param name="arguments">The arguments, each passed as it is, so an argument with spaces doesn't need quotes.</param>
    /// <param name="workingDirectory">The directory to run in, or <see langword="null"/> for the current one.</param>
    /// <param name="cancellationToken">Stops git when it's canceled.</param>
    /// <returns>What git wrote.</returns>
    /// <exception cref="ToolException">git exited with a code other than 0.</exception>
    public static Task<ToolResult> RunAsync(IEnumerable<string> arguments, AbsolutePath? workingDirectory = null, CancellationToken cancellationToken = default) =>
        Command().Arguments(arguments).WorkingDirectory(workingDirectory).RunAsync(cancellationToken);

    /// <summary>
    /// Returns the tag of the commit that is checked out, such as <c>v1.2.3</c>, or <see langword="null"/> if it has no
    /// tag. If it has several, it returns the one with the highest version.
    /// </summary>
    /// <param name="workingDirectory">A directory in the repository, or <see langword="null"/> for the current one.</param>
    /// <param name="cancellationToken">Stops git when it's canceled.</param>
    /// <exception cref="ToolException">git failed, for example outside a repository.</exception>
    public static async Task<string?> GetCurrentTagAsync(AbsolutePath? workingDirectory = null, CancellationToken cancellationToken = default) =>
        (await GetCurrentTagsAsync(workingDirectory, cancellationToken).ConfigureAwait(false)).FirstOrDefault();

    /// <summary>
    /// Returns all tags of the commit that is checked out, such as <c>v1.2.3</c> and <c>latest</c>, sorted by version
    /// with the highest first, or an empty list if it has no tag.
    /// </summary>
    /// <param name="workingDirectory">A directory in the repository, or <see langword="null"/> for the current one.</param>
    /// <param name="cancellationToken">Stops git when it's canceled.</param>
    /// <exception cref="ToolException">git failed, for example outside a repository.</exception>
    public static async Task<IReadOnlyList<string>> GetCurrentTagsAsync(AbsolutePath? workingDirectory = null, CancellationToken cancellationToken = default)
    {
        ToolResult result = await RunAsync(["tag", "--points-at", "HEAD", "--sort=-version:refname"], workingDirectory, cancellationToken).ConfigureAwait(false);

        return [.. Lines(result)];
    }

    /// <summary>
    /// Returns the branch that is checked out, such as <c>main</c>, or <see langword="null"/> if no branch is checked out,
    /// such as when a CI server checks out a tag or a pull request.
    /// </summary>
    /// <param name="workingDirectory">A directory in the repository, or <see langword="null"/> for the current one.</param>
    /// <param name="cancellationToken">Stops git when it's canceled.</param>
    /// <exception cref="ToolException">git failed, for example outside a repository.</exception>
    public static async Task<string?> GetCurrentBranchAsync(AbsolutePath? workingDirectory = null, CancellationToken cancellationToken = default)
    {
        ToolResult result = await RunAsync(["branch", "--show-current"], workingDirectory, cancellationToken).ConfigureAwait(false);

        return FirstLine(result);
    }

    /// <summary>
    /// Returns the local branches of the repository, such as <c>main</c> and <c>feature/login</c>, sorted by name, or an
    /// empty list if it has none, such as before the first commit.
    /// </summary>
    /// <param name="workingDirectory">A directory in the repository, or <see langword="null"/> for the current one.</param>
    /// <param name="cancellationToken">Stops git when it's canceled.</param>
    /// <exception cref="ToolException">git failed, for example outside a repository.</exception>
    public static async Task<IReadOnlyList<string>> GetBranchesAsync(AbsolutePath? workingDirectory = null, CancellationToken cancellationToken = default)
    {
        ToolResult result = await RunAsync(["for-each-ref", "--format=%(refname:short)", "refs/heads"], workingDirectory, cancellationToken).ConfigureAwait(false);

        return [.. Lines(result)];
    }

    /// <summary>
    /// Returns the branches of <paramref name="remote"/> without its name, such as <c>main</c> for <c>origin/main</c>,
    /// sorted by name, or an empty list if the repository has no such remote. It reads the remote-tracking branches,
    /// which <c>git fetch</c> updates, so it doesn't contact the remote.
    /// </summary>
    /// <param name="workingDirectory">A directory in the repository, or <see langword="null"/> for the current one.</param>
    /// <param name="remote">The remote whose branches to return. Defaults to <c>origin</c>.</param>
    /// <param name="cancellationToken">Stops git when it's canceled.</param>
    /// <exception cref="ToolException">git failed, for example outside a repository.</exception>
    public static async Task<IReadOnlyList<string>> GetRemoteBranchesAsync(
        AbsolutePath? workingDirectory = null, string remote = DefaultRemote, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(remote);

        string prefix = $"refs/remotes/{remote}/";

        // The full ref name, since the short name of refs/remotes/origin/HEAD is just "origin" in newer versions of git.
        ToolResult result = await RunAsync(["for-each-ref", "--format=%(refname)", prefix], workingDirectory, cancellationToken).ConfigureAwait(false);

        return [.. Lines(result)
            .Where(reference => reference.StartsWith(prefix, StringComparison.Ordinal))
            .Select(reference => reference[prefix.Length..])
            .Where(branch => branch != "HEAD")];
    }

    /// <summary>
    /// Returns the default branch of <paramref name="remote"/>, such as <c>main</c>, or <see langword="null"/> if the
    /// repository has no such remote or the remote has no default branch. It reads the local <c>origin/HEAD</c> ref,
    /// which <c>git clone</c> sets, and asks the remote if that ref is missing, as in many CI checkouts.
    /// </summary>
    /// <param name="workingDirectory">A directory in the repository, or <see langword="null"/> for the current one.</param>
    /// <param name="remote">The remote whose default branch to return. Defaults to <c>origin</c>.</param>
    /// <param name="cancellationToken">Stops git when it's canceled.</param>
    /// <exception cref="ToolException">
    /// git failed, for example outside a repository or because the remote couldn't be reached.
    /// </exception>
    public static async Task<string?> GetDefaultBranchAsync(
        AbsolutePath? workingDirectory = null, string remote = DefaultRemote, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(remote);

        // --quiet makes git exit with 1 and write nothing when the ref is missing, instead of an error.
        ToolResult local = await Command("symbolic-ref", "--quiet", "--short", $"refs/remotes/{remote}/HEAD")
            .WorkingDirectory(workingDirectory)
            .AllowFailure()
            .RunAsync(cancellationToken)
            .ConfigureAwait(false);

        if (local.ExitCode == 0 && FirstLine(local) is { } reference)
        {
            string prefix = remote + "/";

            return reference.StartsWith(prefix, StringComparison.Ordinal) ? reference[prefix.Length..] : reference;
        }

        if (local.ExitCode != 1)
        {
            throw new ToolException(FileName, local);
        }

        ToolResult remotes = await RunAsync(["remote"], workingDirectory, cancellationToken).ConfigureAwait(false);

        if (!Lines(remotes).Contains(remote, StringComparer.Ordinal))
        {
            return null;
        }

        ToolResult symbolicRefs = await RunAsync(["ls-remote", "--symref", remote, "HEAD"], workingDirectory, cancellationToken).ConfigureAwait(false);

        foreach (string line in Lines(symbolicRefs))
        {
            // The line of the default branch is "ref: refs/heads/main<TAB>HEAD".
            string[] parts = line.Split('\t');

            if (parts is [string target, "HEAD"] && target.StartsWith(BranchRefPrefix, StringComparison.Ordinal))
            {
                return target[BranchRefPrefix.Length..];
            }
        }

        return null;
    }

    /// <summary>
    /// Runs <c>git</c> with <paramref name="arguments"/> in the current directory, and throws if it fails. Like
    /// <see cref="RunAsync(string[])"/>, but waits for git to exit.
    /// </summary>
    /// <param name="arguments">The arguments, each passed as it is, so an argument with spaces doesn't need quotes.</param>
    /// <returns>What git wrote.</returns>
    /// <exception cref="ToolException">git exited with a code other than 0.</exception>
    public static ToolResult Run(params string[] arguments) => RunAsync(arguments).GetAwaiter().GetResult();

    /// <summary>
    /// Runs <c>git</c> with <paramref name="arguments"/>, and throws if it fails. Like
    /// <see cref="RunAsync(IEnumerable{string}, AbsolutePath?, CancellationToken)"/>, but waits for git to exit.
    /// </summary>
    /// <param name="arguments">The arguments, each passed as it is, so an argument with spaces doesn't need quotes.</param>
    /// <param name="workingDirectory">The directory to run in, or <see langword="null"/> for the current one.</param>
    /// <param name="cancellationToken">Stops git when it's canceled.</param>
    /// <returns>What git wrote.</returns>
    /// <exception cref="ToolException">git exited with a code other than 0.</exception>
    public static ToolResult Run(IEnumerable<string> arguments, AbsolutePath? workingDirectory = null, CancellationToken cancellationToken = default) =>
        RunAsync(arguments, workingDirectory, cancellationToken).GetAwaiter().GetResult();

    /// <summary>
    /// Returns the tag of the commit that is checked out, like <see cref="GetCurrentTagAsync"/>, but waits for git to exit.
    /// </summary>
    /// <param name="workingDirectory">A directory in the repository, or <see langword="null"/> for the current one.</param>
    /// <param name="cancellationToken">Stops git when it's canceled.</param>
    /// <exception cref="ToolException">git failed, for example outside a repository.</exception>
    public static string? GetCurrentTag(AbsolutePath? workingDirectory = null, CancellationToken cancellationToken = default) =>
        GetCurrentTagAsync(workingDirectory, cancellationToken).GetAwaiter().GetResult();

    /// <summary>
    /// Returns all tags of the commit that is checked out, like <see cref="GetCurrentTagsAsync"/>, but waits for git to exit.
    /// </summary>
    /// <param name="workingDirectory">A directory in the repository, or <see langword="null"/> for the current one.</param>
    /// <param name="cancellationToken">Stops git when it's canceled.</param>
    /// <exception cref="ToolException">git failed, for example outside a repository.</exception>
    public static IReadOnlyList<string> GetCurrentTags(AbsolutePath? workingDirectory = null, CancellationToken cancellationToken = default) =>
        GetCurrentTagsAsync(workingDirectory, cancellationToken).GetAwaiter().GetResult();

    /// <summary>
    /// Returns the branch that is checked out, like <see cref="GetCurrentBranchAsync"/>, but waits for git to exit.
    /// </summary>
    /// <param name="workingDirectory">A directory in the repository, or <see langword="null"/> for the current one.</param>
    /// <param name="cancellationToken">Stops git when it's canceled.</param>
    /// <exception cref="ToolException">git failed, for example outside a repository.</exception>
    public static string? GetCurrentBranch(AbsolutePath? workingDirectory = null, CancellationToken cancellationToken = default) =>
        GetCurrentBranchAsync(workingDirectory, cancellationToken).GetAwaiter().GetResult();

    /// <summary>
    /// Returns the local branches of the repository, like <see cref="GetBranchesAsync"/>, but waits for git to exit.
    /// </summary>
    /// <param name="workingDirectory">A directory in the repository, or <see langword="null"/> for the current one.</param>
    /// <param name="cancellationToken">Stops git when it's canceled.</param>
    /// <exception cref="ToolException">git failed, for example outside a repository.</exception>
    public static IReadOnlyList<string> GetBranches(AbsolutePath? workingDirectory = null, CancellationToken cancellationToken = default) =>
        GetBranchesAsync(workingDirectory, cancellationToken).GetAwaiter().GetResult();

    /// <summary>
    /// Returns the branches of <paramref name="remote"/> without its name, like <see cref="GetRemoteBranchesAsync"/>, but
    /// waits for git to exit.
    /// </summary>
    /// <param name="workingDirectory">A directory in the repository, or <see langword="null"/> for the current one.</param>
    /// <param name="remote">The remote whose branches to return. Defaults to <c>origin</c>.</param>
    /// <param name="cancellationToken">Stops git when it's canceled.</param>
    /// <exception cref="ToolException">git failed, for example outside a repository.</exception>
    public static IReadOnlyList<string> GetRemoteBranches(
        AbsolutePath? workingDirectory = null, string remote = DefaultRemote, CancellationToken cancellationToken = default) =>
        GetRemoteBranchesAsync(workingDirectory, remote, cancellationToken).GetAwaiter().GetResult();

    /// <summary>
    /// Returns the default branch of <paramref name="remote"/>, like <see cref="GetDefaultBranchAsync"/>, but waits for git
    /// to exit.
    /// </summary>
    /// <param name="workingDirectory">A directory in the repository, or <see langword="null"/> for the current one.</param>
    /// <param name="remote">The remote whose default branch to return. Defaults to <c>origin</c>.</param>
    /// <param name="cancellationToken">Stops git when it's canceled.</param>
    /// <exception cref="ToolException">
    /// git failed, for example outside a repository or because the remote couldn't be reached.
    /// </exception>
    public static string? GetDefaultBranch(
        AbsolutePath? workingDirectory = null, string remote = DefaultRemote, CancellationToken cancellationToken = default) =>
        GetDefaultBranchAsync(workingDirectory, remote, cancellationToken).GetAwaiter().GetResult();

    private static string? FirstLine(ToolResult result) => Lines(result).FirstOrDefault();

    private static IEnumerable<string> Lines(ToolResult result) => result.StandardOutput.Select(line => line.Trim()).Where(line => line.Length > 0);
}
