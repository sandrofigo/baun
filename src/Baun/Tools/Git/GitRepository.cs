namespace Baun.Tools.Git;

/// <summary>
/// Reads the tags and branches of a git repository: <see cref="GetCurrentTagAsync"/>, <see cref="GetCurrentTagsAsync"/>,
/// <see cref="GetDefaultBranchAsync"/>, <see cref="GetCurrentBranchAsync"/>, <see cref="GetBranchesAsync"/> and <see cref="GetRemoteBranchesAsync"/>. They're the
/// same as their counterparts on
/// <see cref="Git"/>.
/// </summary>
public static class GitRepository
{
    /// <summary>
    /// Returns the tag of the commit that is checked out, such as <c>v1.2.3</c>, or <see langword="null"/> if it has no
    /// tag. If it has several, it returns the one with the highest version. It's the same as
    /// <see cref="Git.GetCurrentTagAsync"/>.
    /// </summary>
    /// <param name="workingDirectory">A directory in the repository, or <see langword="null"/> for the current one.</param>
    /// <param name="cancellationToken">Stops git when it's canceled.</param>
    /// <exception cref="ToolException">git failed, for example outside a repository.</exception>
    public static Task<string?> GetCurrentTagAsync(AbsolutePath? workingDirectory = null, CancellationToken cancellationToken = default) =>
        Git.GetCurrentTagAsync(workingDirectory, cancellationToken);

    /// <summary>
    /// Returns all tags of the commit that is checked out, such as <c>v1.2.3</c> and <c>latest</c>, sorted by version
    /// with the highest first, or an empty list if it has no tag. It's the same as <see cref="Git.GetCurrentTagsAsync"/>.
    /// </summary>
    /// <param name="workingDirectory">A directory in the repository, or <see langword="null"/> for the current one.</param>
    /// <param name="cancellationToken">Stops git when it's canceled.</param>
    /// <exception cref="ToolException">git failed, for example outside a repository.</exception>
    public static Task<IReadOnlyList<string>> GetCurrentTagsAsync(AbsolutePath? workingDirectory = null, CancellationToken cancellationToken = default) =>
        Git.GetCurrentTagsAsync(workingDirectory, cancellationToken);

    /// <summary>
    /// Returns the default branch of <paramref name="remote"/>, such as <c>main</c>, or <see langword="null"/> if the
    /// repository has no such remote or the remote has no default branch. It's the same as
    /// <see cref="Git.GetDefaultBranchAsync"/>.
    /// </summary>
    /// <param name="workingDirectory">A directory in the repository, or <see langword="null"/> for the current one.</param>
    /// <param name="remote">The remote whose default branch to return. Defaults to <c>origin</c>.</param>
    /// <param name="cancellationToken">Stops git when it's canceled.</param>
    /// <exception cref="ToolException">
    /// git failed, for example outside a repository or because the remote couldn't be reached.
    /// </exception>
    public static Task<string?> GetDefaultBranchAsync(
        AbsolutePath? workingDirectory = null, string remote = Git.DefaultRemote, CancellationToken cancellationToken = default) =>
        Git.GetDefaultBranchAsync(workingDirectory, remote, cancellationToken);

    /// <summary>
    /// Returns the branch that is checked out, such as <c>main</c>, or <see langword="null"/> if no branch is checked out,
    /// such as when a CI server checks out a tag or a pull request. It's the same as <see cref="Git.GetCurrentBranchAsync"/>.
    /// </summary>
    /// <param name="workingDirectory">A directory in the repository, or <see langword="null"/> for the current one.</param>
    /// <param name="cancellationToken">Stops git when it's canceled.</param>
    /// <exception cref="ToolException">git failed, for example outside a repository.</exception>
    public static Task<string?> GetCurrentBranchAsync(AbsolutePath? workingDirectory = null, CancellationToken cancellationToken = default) =>
        Git.GetCurrentBranchAsync(workingDirectory, cancellationToken);

    /// <summary>
    /// Returns the local branches of the repository, such as <c>main</c> and <c>feature/login</c>, sorted by name, or an
    /// empty list if it has none, such as before the first commit. It's the same as <see cref="Git.GetBranchesAsync"/>.
    /// </summary>
    /// <param name="workingDirectory">A directory in the repository, or <see langword="null"/> for the current one.</param>
    /// <param name="cancellationToken">Stops git when it's canceled.</param>
    /// <exception cref="ToolException">git failed, for example outside a repository.</exception>
    public static Task<IReadOnlyList<string>> GetBranchesAsync(AbsolutePath? workingDirectory = null, CancellationToken cancellationToken = default) =>
        Git.GetBranchesAsync(workingDirectory, cancellationToken);

    /// <summary>
    /// Returns the branches of <paramref name="remote"/> without its name, such as <c>main</c> for <c>origin/main</c>,
    /// sorted by name, or an empty list if the repository has no such remote. It reads the remote-tracking branches,
    /// which <c>git fetch</c> updates, so it doesn't contact the remote. It's the same as
    /// <see cref="Git.GetRemoteBranchesAsync"/>.
    /// </summary>
    /// <param name="workingDirectory">A directory in the repository, or <see langword="null"/> for the current one.</param>
    /// <param name="remote">The remote whose branches to return. Defaults to <c>origin</c>.</param>
    /// <param name="cancellationToken">Stops git when it's canceled.</param>
    /// <exception cref="ToolException">git failed, for example outside a repository.</exception>
    public static Task<IReadOnlyList<string>> GetRemoteBranchesAsync(
        AbsolutePath? workingDirectory = null, string remote = Git.DefaultRemote, CancellationToken cancellationToken = default) =>
        Git.GetRemoteBranchesAsync(workingDirectory, remote, cancellationToken);
}
