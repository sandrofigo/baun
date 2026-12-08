namespace Baun.Tools.Git;

/// <summary>
/// A git repository, accessed through a directory in it. Its methods, such as <see cref="GetCurrentTagAsync"/> and
/// <see cref="GetCurrentBranchAsync"/>, run git in <see cref="Directory"/> and work like their counterparts on
/// <see cref="Git"/>.
/// </summary>
/// <remarks>
/// Use <see cref="Current"/> for the repository of the build, or create one for another repository, such as
/// <c>new GitRepository(RootDirectory / "external" / "lib")</c>. Creating one doesn't run git.
/// </remarks>
public sealed class GitRepository
{
    private static readonly Lazy<GitRepository> current = new(() => new GitRepository(BaunBuild.RootDirectory));

    /// <summary>
    /// Creates a repository that runs git in <paramref name="directory"/>.
    /// </summary>
    /// <param name="directory">A directory in the repository.</param>
    /// <exception cref="ArgumentNullException"><paramref name="directory"/> is <see langword="null"/>.</exception>
    public GitRepository(AbsolutePath directory)
    {
        ArgumentNullException.ThrowIfNull(directory);
        Directory = directory;
    }

    /// <summary>
    /// Gets the repository of the build: the one at <see cref="BaunBuild.RootDirectory"/>.
    /// </summary>
    public static GitRepository Current => current.Value;

    /// <summary>
    /// Gets the directory in the repository that git runs in.
    /// </summary>
    public AbsolutePath Directory { get; }

    /// <summary>
    /// Returns the tag of the commit that is checked out, such as <c>v1.2.3</c>, or <see langword="null"/> if it has no
    /// tag. If it has several, it returns the one with the highest version. It's the same as
    /// <see cref="Git.GetCurrentTagAsync"/>.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the operation, which stops git.</param>
    /// <exception cref="ToolException">git failed, for example because <see cref="Directory"/> isn't in a repository.</exception>
    public Task<string?> GetCurrentTagAsync(CancellationToken cancellationToken = default) =>
        Git.GetCurrentTagAsync(Directory, cancellationToken);

    /// <summary>
    /// Returns all tags of the commit that is checked out, such as <c>v1.2.3</c> and <c>latest</c>, sorted by version
    /// with the highest first, or an empty list if it has no tag. It's the same as <see cref="Git.GetCurrentTagsAsync"/>.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the operation, which stops git.</param>
    /// <exception cref="ToolException">git failed, for example because <see cref="Directory"/> isn't in a repository.</exception>
    public Task<IReadOnlyList<string>> GetCurrentTagsAsync(CancellationToken cancellationToken = default) =>
        Git.GetCurrentTagsAsync(Directory, cancellationToken);

    /// <summary>
    /// Returns the default branch of <paramref name="remote"/>, such as <c>main</c>, or <see langword="null"/> if the
    /// repository has no such remote or the remote has no default branch. It's the same as
    /// <see cref="Git.GetDefaultBranchAsync"/>.
    /// </summary>
    /// <param name="remote">The remote whose default branch to return. Defaults to <c>origin</c>.</param>
    /// <param name="cancellationToken">A token to cancel the operation, which stops git.</param>
    /// <exception cref="ToolException">
    /// git failed, for example because <see cref="Directory"/> isn't in a repository or the remote couldn't be reached.
    /// </exception>
    public Task<string?> GetDefaultBranchAsync(string remote = Git.DefaultRemote, CancellationToken cancellationToken = default) =>
        Git.GetDefaultBranchAsync(Directory, remote, cancellationToken);

    /// <summary>
    /// Returns the branch that is checked out, such as <c>main</c>, or <see langword="null"/> if no branch is checked out,
    /// such as when a CI server checks out a tag or a pull request. It's the same as <see cref="Git.GetCurrentBranchAsync"/>.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the operation, which stops git.</param>
    /// <exception cref="ToolException">git failed, for example because <see cref="Directory"/> isn't in a repository.</exception>
    public Task<string?> GetCurrentBranchAsync(CancellationToken cancellationToken = default) =>
        Git.GetCurrentBranchAsync(Directory, cancellationToken);

    /// <summary>
    /// Returns the local branches of the repository, such as <c>main</c> and <c>feature/login</c>, sorted by name, or an
    /// empty list if it has none, such as before the first commit. It's the same as <see cref="Git.GetBranchesAsync"/>.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the operation, which stops git.</param>
    /// <exception cref="ToolException">git failed, for example because <see cref="Directory"/> isn't in a repository.</exception>
    public Task<IReadOnlyList<string>> GetBranchesAsync(CancellationToken cancellationToken = default) =>
        Git.GetBranchesAsync(Directory, cancellationToken);

    /// <summary>
    /// Returns the branches of <paramref name="remote"/> without its name, such as <c>main</c> for <c>origin/main</c>,
    /// sorted by name, or an empty list if the repository has no such remote. It reads the remote-tracking branches,
    /// which <c>git fetch</c> updates, so it doesn't contact the remote. It's the same as
    /// <see cref="Git.GetRemoteBranchesAsync"/>.
    /// </summary>
    /// <param name="remote">The remote whose branches to return. Defaults to <c>origin</c>.</param>
    /// <param name="cancellationToken">A token to cancel the operation, which stops git.</param>
    /// <exception cref="ToolException">git failed, for example because <see cref="Directory"/> isn't in a repository.</exception>
    public Task<IReadOnlyList<string>> GetRemoteBranchesAsync(string remote = Git.DefaultRemote, CancellationToken cancellationToken = default) =>
        Git.GetRemoteBranchesAsync(Directory, remote, cancellationToken);

    /// <summary>
    /// Returns the tag of the commit that is checked out, like <see cref="GetCurrentTagAsync"/>, but waits for git to exit.
    /// It's the same as <see cref="Git.GetCurrentTag"/>.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the operation, which stops git.</param>
    /// <exception cref="ToolException">git failed, for example because <see cref="Directory"/> isn't in a repository.</exception>
    public string? GetCurrentTag(CancellationToken cancellationToken = default) =>
        Git.GetCurrentTag(Directory, cancellationToken);

    /// <summary>
    /// Returns all tags of the commit that is checked out, like <see cref="GetCurrentTagsAsync"/>, but waits for git to
    /// exit. It's the same as <see cref="Git.GetCurrentTags"/>.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the operation, which stops git.</param>
    /// <exception cref="ToolException">git failed, for example because <see cref="Directory"/> isn't in a repository.</exception>
    public IReadOnlyList<string> GetCurrentTags(CancellationToken cancellationToken = default) =>
        Git.GetCurrentTags(Directory, cancellationToken);

    /// <summary>
    /// Returns the default branch of <paramref name="remote"/>, like <see cref="GetDefaultBranchAsync"/>, but waits for git
    /// to exit. It's the same as <see cref="Git.GetDefaultBranch"/>.
    /// </summary>
    /// <param name="remote">The remote whose default branch to return. Defaults to <c>origin</c>.</param>
    /// <param name="cancellationToken">A token to cancel the operation, which stops git.</param>
    /// <exception cref="ToolException">
    /// git failed, for example because <see cref="Directory"/> isn't in a repository or the remote couldn't be reached.
    /// </exception>
    public string? GetDefaultBranch(string remote = Git.DefaultRemote, CancellationToken cancellationToken = default) =>
        Git.GetDefaultBranch(Directory, remote, cancellationToken);

    /// <summary>
    /// Returns the branch that is checked out, like <see cref="GetCurrentBranchAsync"/>, but waits for git to exit. It's the
    /// same as <see cref="Git.GetCurrentBranch"/>.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the operation, which stops git.</param>
    /// <exception cref="ToolException">git failed, for example because <see cref="Directory"/> isn't in a repository.</exception>
    public string? GetCurrentBranch(CancellationToken cancellationToken = default) =>
        Git.GetCurrentBranch(Directory, cancellationToken);

    /// <summary>
    /// Returns the local branches of the repository, like <see cref="GetBranchesAsync"/>, but waits for git to exit. It's the
    /// same as <see cref="Git.GetBranches"/>.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the operation, which stops git.</param>
    /// <exception cref="ToolException">git failed, for example because <see cref="Directory"/> isn't in a repository.</exception>
    public IReadOnlyList<string> GetBranches(CancellationToken cancellationToken = default) =>
        Git.GetBranches(Directory, cancellationToken);

    /// <summary>
    /// Returns the branches of <paramref name="remote"/> without its name, like <see cref="GetRemoteBranchesAsync"/>, but
    /// waits for git to exit. It's the same as <see cref="Git.GetRemoteBranches"/>.
    /// </summary>
    /// <param name="remote">The remote whose branches to return. Defaults to <c>origin</c>.</param>
    /// <param name="cancellationToken">A token to cancel the operation, which stops git.</param>
    /// <exception cref="ToolException">git failed, for example because <see cref="Directory"/> isn't in a repository.</exception>
    public IReadOnlyList<string> GetRemoteBranches(string remote = Git.DefaultRemote, CancellationToken cancellationToken = default) =>
        Git.GetRemoteBranches(Directory, remote, cancellationToken);
}
