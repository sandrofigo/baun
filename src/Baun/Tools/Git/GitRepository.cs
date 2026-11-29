namespace Baun.Tools.Git;

/// <summary>
/// Reads the branches of a git repository: <see cref="GetDefaultBranchAsync"/> and <see cref="GetCurrentBranchAsync"/>.
/// They're the same as <see cref="Git.GetDefaultBranchAsync"/> and <see cref="Git.GetCurrentBranchAsync"/>.
/// </summary>
public static class GitRepository
{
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
}
