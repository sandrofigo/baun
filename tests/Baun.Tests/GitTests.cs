using Baun.Logging;
using Baun.Tools.Git;
using Spectre.Console.Testing;

namespace Baun.Tests;

public sealed class GitTests : IDisposable
{
    private readonly AbsolutePath repository = (AbsolutePath)Path.GetTempPath() / Path.GetRandomFileName();

    private readonly AbsolutePath clone = (AbsolutePath)Path.GetTempPath() / Path.GetRandomFileName();

    private readonly TestConsole console = new();

    // Outside a build, messages go to the real console, where they would end up in the output of dotnet test.
    private readonly SerilogBackend backend;

    private readonly IDisposable scope;

    public GitTests()
    {
        backend = SerilogBackend.ForConsole(console, LogLevel.Debug);
        scope = Log.Use(backend);
        repository.CreateDirectory();
    }

    public void Dispose()
    {
        scope.Dispose();
        backend.Dispose();
        repository.Delete();
        clone.Delete();
    }

    [Fact]
    public async Task Returns_the_tag_with_the_highest_version_of_the_current_commit()
    {
        await InitAsync();
        await GitAsync("tag", "v1.0.0");
        await GitAsync("tag", "v1.10.0");
        await GitAsync("tag", "v1.9.0");

        Assert.Equal("v1.10.0", await Git.GetCurrentTagAsync(repository, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Returns_all_tags_of_the_current_commit_with_the_highest_version_first()
    {
        await InitAsync();
        await GitAsync("tag", "v0.9.0");
        await CommitAsync();
        await GitAsync("tag", "v1.0.0");
        await GitAsync("tag", "v1.10.0");
        await GitAsync("tag", "v1.9.0");

        Assert.Equal(["v1.10.0", "v1.9.0", "v1.0.0"], await Git.GetCurrentTagsAsync(repository, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Returns_no_tags_for_a_commit_without_one()
    {
        await InitAsync();
        await GitAsync("tag", "v1.0.0");
        await CommitAsync();

        Assert.Empty(await Git.GetCurrentTagsAsync(repository, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Returns_no_tag_for_a_commit_without_one()
    {
        await InitAsync();
        await GitAsync("tag", "v1.0.0");
        await CommitAsync();

        Assert.Null(await Git.GetCurrentTagAsync(repository, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Returns_the_current_branch_or_none_when_detached()
    {
        await InitAsync();

        Assert.Equal("release", await Git.GetCurrentBranchAsync(repository, TestContext.Current.CancellationToken));

        await GitAsync("checkout", "--detach");

        Assert.Null(await Git.GetCurrentBranchAsync(repository, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Returns_the_default_branch_of_the_remote_from_its_head_ref()
    {
        await InitAsync();
        await CloneAsync();

        Assert.Equal("release", await Git.GetDefaultBranchAsync(clone, cancellationToken: TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Asks_the_remote_for_the_default_branch_without_a_head_ref()
    {
        await InitAsync();
        await CloneAsync();
        await CloneGitAsync("remote", "set-head", "origin", "--delete");

        Assert.Equal("release", await Git.GetDefaultBranchAsync(clone, cancellationToken: TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Returns_the_default_branch_of_another_remote()
    {
        await InitAsync();
        await CloneAsync();
        await CloneGitAsync("remote", "rename", "origin", "upstream");

        Assert.Equal("release", await Git.GetDefaultBranchAsync(clone, "upstream", TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Returns_no_default_branch_without_the_remote()
    {
        await InitAsync();

        Assert.Null(await Git.GetDefaultBranchAsync(repository, cancellationToken: TestContext.Current.CancellationToken));
        Assert.DoesNotContain("fatal:", console.Output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Throws_outside_a_repository()
    {
        await Assert.ThrowsAsync<ToolException>(() => Git.GetCurrentTagAsync(repository, TestContext.Current.CancellationToken));
        await Assert.ThrowsAsync<ToolException>(() => Git.GetDefaultBranchAsync(repository, cancellationToken: TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Reads_the_repository_synchronously_like_the_async_methods()
    {
        await InitAsync();
        await GitAsync("branch", "feature/login");
        await GitAsync("tag", "v1.0.0");
        await GitAsync("tag", "v1.10.0");
        await CloneAsync();
        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        Assert.Equal("v1.10.0", Git.GetCurrentTag(repository, cancellationToken));
        Assert.Equal(["v1.10.0", "v1.0.0"], Git.GetCurrentTags(repository, cancellationToken));
        Assert.Equal("release", Git.GetCurrentBranch(repository, cancellationToken));
        Assert.Equal(["feature/login", "release"], Git.GetBranches(repository, cancellationToken));
        Assert.Equal(["feature/login", "release"], Git.GetRemoteBranches(clone, cancellationToken: cancellationToken));
        Assert.Equal("release", Git.GetDefaultBranch(clone, cancellationToken: cancellationToken));
    }

    [Fact]
    public async Task Runs_git_synchronously()
    {
        await InitAsync();

        ToolResult result = Git.Run(["branch", "--show-current"], repository, TestContext.Current.CancellationToken);

        Assert.Equal(["release"], result.StandardOutput);
    }

    [Fact]
    public void Throws_outside_a_repository_synchronously()
    {
        Assert.Throws<ToolException>(() => Git.GetCurrentTag(repository, TestContext.Current.CancellationToken));
        Assert.Throws<ToolException>(() => Git.Run(["status"], repository, TestContext.Current.CancellationToken));
    }

    [Theory]
    [InlineData(ToolStream.StandardError, "fatal: not a git repository (or any of the parent directories): .git", LogLevel.Error)]
    [InlineData(ToolStream.StandardError, "error: pathspec 'x' did not match any file(s) known to git", LogLevel.Error)]
    [InlineData(ToolStream.StandardError, "warning: in the working copy of 'a.cs', LF will be replaced by CRLF", LogLevel.Warning)]
    [InlineData(ToolStream.StandardError, "Switched to a new branch 'main'", LogLevel.Debug)]
    [InlineData(ToolStream.StandardError, "hint: Using 'master' as the name for the initial branch.", LogLevel.Debug)]
    [InlineData(ToolStream.StandardOutput, "error: only on the standard error", LogLevel.Debug)]
    public void Logs_errors_and_warnings_of_git_as_such_and_progress_as_debug(ToolStream stream, string text, LogLevel level)
    {
        Assert.Equal(level, new GitLogger().GetLevel(new ToolOutputLine(stream, text)));
    }

    private async Task InitAsync()
    {
        await GitAsync("init", "--initial-branch", "release");
        await CommitAsync();
    }

    private Task CloneAsync() => GitAsync("clone", repository, clone);

    private Task CommitAsync() =>
        GitAsync("-c", "user.name=baun", "-c", "user.email=baun@example.com", "-c", "commit.gpgsign=false", "commit", "--allow-empty", "--message", "Commit");

    private Task GitAsync(params string[] arguments) =>
        Git.RunAsync(arguments, repository, TestContext.Current.CancellationToken);

    private Task CloneGitAsync(params string[] arguments) =>
        Git.RunAsync(arguments, clone, TestContext.Current.CancellationToken);
}
