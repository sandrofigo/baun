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
    public void Current_is_the_repository_at_the_root_directory()
    {
        Assert.Equal(BaunBuild.RootDirectory, GitRepository.Current.Directory);
        Assert.Same(GitRepository.Current, GitRepository.Current);
    }

    [Fact]
    public void Throws_for_a_null_directory()
    {
        Assert.Throws<ArgumentNullException>(() => new GitRepository(null!));
    }

    [Fact]
    public async Task Returns_the_default_branch_like_git()
    {
        await InitAsync();
        await GitAsync("clone", repository, clone);

        Assert.Equal("release", await new GitRepository(clone).GetDefaultBranchAsync(cancellationToken: TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Returns_the_current_branch_like_git()
    {
        await InitAsync();

        Assert.Equal("release", await new GitRepository(repository).GetCurrentBranchAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Returns_the_branches_like_git()
    {
        await InitAsync();
        await GitAsync("branch", "feature/login");
        await GitAsync("checkout", "--detach");

        Assert.Equal(["feature/login", "release"], await new GitRepository(repository).GetBranchesAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Returns_the_remote_branches_like_git()
    {
        await InitAsync();
        await GitAsync("branch", "feature/login");
        await GitAsync("clone", repository, clone);

        Assert.Equal(["feature/login", "release"], await new GitRepository(clone).GetRemoteBranchesAsync(cancellationToken: TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Returns_no_remote_branches_without_the_remote()
    {
        await InitAsync();

        Assert.Empty(await new GitRepository(repository).GetRemoteBranchesAsync(cancellationToken: TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Returns_the_current_tag_like_git()
    {
        await InitAsync();
        await GitAsync("tag", "v1.0.0");
        await GitAsync("tag", "v1.2.0");

        Assert.Equal("v1.2.0", await new GitRepository(repository).GetCurrentTagAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Returns_the_current_tags_like_git()
    {
        await InitAsync();
        await GitAsync("tag", "v1.0.0");
        await GitAsync("tag", "v1.2.0");

        Assert.Equal(["v1.2.0", "v1.0.0"], await new GitRepository(repository).GetCurrentTagsAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Reads_the_repository_synchronously_like_git()
    {
        await InitAsync();
        await GitAsync("branch", "feature/login");
        await GitAsync("tag", "v1.0.0");
        await GitAsync("tag", "v1.2.0");
        await GitAsync("clone", repository, clone);
        CancellationToken cancellationToken = TestContext.Current.CancellationToken;
        GitRepository local = new(repository);
        GitRepository cloned = new(clone);

        Assert.Equal("v1.2.0", local.GetCurrentTag(cancellationToken));
        Assert.Equal(["v1.2.0", "v1.0.0"], local.GetCurrentTags(cancellationToken));
        Assert.Equal("release", local.GetCurrentBranch(cancellationToken));
        Assert.Equal(["feature/login", "release"], local.GetBranches(cancellationToken));
        Assert.Equal(["feature/login", "release"], cloned.GetRemoteBranches(cancellationToken: cancellationToken));
        Assert.Equal("release", cloned.GetDefaultBranch(cancellationToken: cancellationToken));
    }

    private async Task InitAsync()
    {
        await GitAsync("init", "--initial-branch", "release");
        await GitAsync("-c", "user.name=baun", "-c", "user.email=baun@example.com", "-c", "commit.gpgsign=false", "commit", "--allow-empty", "--message", "Commit");
    }

    private Task GitAsync(params string[] arguments) =>
        Git.RunAsync(arguments, repository, TestContext.Current.CancellationToken);
}
