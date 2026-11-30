using Baun.Logging;
using Baun.Tools.Git;
using Spectre.Console.Testing;

namespace Baun.Tests;

public sealed class GitRepositoryTests : IDisposable
{
    private readonly AbsolutePath repository = (AbsolutePath)Path.GetTempPath() / Path.GetRandomFileName();

    private readonly AbsolutePath clone = (AbsolutePath)Path.GetTempPath() / Path.GetRandomFileName();

    // Outside a build, messages go to the real console, where they would end up in the output of dotnet test.
    private readonly SerilogBackend backend = SerilogBackend.ForConsole(new TestConsole(), LogLevel.Debug);

    private readonly IDisposable scope;

    public GitRepositoryTests()
    {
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
    public async Task Returns_the_default_branch_like_git()
    {
        await InitAsync();
        await GitAsync("clone", repository, clone);

        Assert.Equal("release", await GitRepository.GetDefaultBranchAsync(clone, cancellationToken: TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Returns_the_current_branch_like_git()
    {
        await InitAsync();

        Assert.Equal("release", await GitRepository.GetCurrentBranchAsync(repository, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Returns_the_branches_like_git()
    {
        await InitAsync();
        await GitAsync("branch", "feature/login");
        await GitAsync("checkout", "--detach");

        Assert.Equal(["feature/login", "release"], await GitRepository.GetBranchesAsync(repository, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Returns_the_remote_branches_like_git()
    {
        await InitAsync();
        await GitAsync("branch", "feature/login");
        await GitAsync("clone", repository, clone);

        Assert.Equal(["feature/login", "release"], await GitRepository.GetRemoteBranchesAsync(clone, cancellationToken: TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Returns_no_remote_branches_without_the_remote()
    {
        await InitAsync();

        Assert.Empty(await GitRepository.GetRemoteBranchesAsync(repository, cancellationToken: TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Returns_the_current_tag_like_git()
    {
        await InitAsync();
        await GitAsync("tag", "v1.0.0");
        await GitAsync("tag", "v1.2.0");

        Assert.Equal("v1.2.0", await GitRepository.GetCurrentTagAsync(repository, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Returns_the_current_tags_like_git()
    {
        await InitAsync();
        await GitAsync("tag", "v1.0.0");
        await GitAsync("tag", "v1.2.0");

        Assert.Equal(["v1.2.0", "v1.0.0"], await GitRepository.GetCurrentTagsAsync(repository, TestContext.Current.CancellationToken));
    }

    private async Task InitAsync()
    {
        await GitAsync("init", "--initial-branch", "release");
        await GitAsync("-c", "user.name=baun", "-c", "user.email=baun@example.com", "-c", "commit.gpgsign=false", "commit", "--allow-empty", "--message", "Commit");
    }

    private Task GitAsync(params string[] arguments) =>
        Git.RunAsync(arguments, repository, TestContext.Current.CancellationToken);
}
