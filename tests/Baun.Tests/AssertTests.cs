using Baun.CI;
using Spectre.Console.Testing;
using Check = Baun.Assert;

namespace Baun.Tests;

public class AssertTests
{
    [Fact]
    public void Fail_throws_with_the_message()
    {
        var exception = Assert.Throws<AssertionException>(() => Check.Fail("Working tree is dirty"));

        Assert.Equal("Working tree is dirty", exception.Message);
    }

    [Fact]
    public void Fail_can_stand_where_a_value_is_expected()
    {
        string? version = null;

        var exception = Assert.Throws<AssertionException>(() => version ?? Check.Fail<string>("No version"));

        Assert.Equal("No version", exception.Message);
    }

    [Fact]
    public void True_and_False_check_the_condition()
    {
        bool enabled = true;

        Check.True(enabled);
        Check.False(!enabled);

        Assert.Equal("Assertion failed: !enabled is false", Assert.Throws<AssertionException>(() => Check.True(!enabled)).Message);
        Assert.Equal("Assertion failed: enabled is true", Assert.Throws<AssertionException>(() => Check.False(enabled)).Message);
    }

    [Fact]
    public void Uses_the_custom_message_instead_of_the_default()
    {
        var exception = Assert.Throws<AssertionException>(() => Check.True(false, "Releases only run in CI"));

        Assert.Equal("Releases only run in CI", exception.Message);
    }

    [Fact]
    public void NotNull_returns_the_value_and_Null_is_its_inverse()
    {
        string? name = "baun";
        int? count = 3;
        string? missing = null;
        int? none = null;

        Assert.Equal("baun", Check.NotNull(name));
        Assert.Equal(3, Check.NotNull(count));
        Check.Null(missing);
        Check.Null(none);

        Assert.Equal("Assertion failed: missing is null", Assert.Throws<AssertionException>(() => Check.NotNull(missing)).Message);
        Assert.Equal("Assertion failed: none is null", Assert.Throws<AssertionException>(() => Check.NotNull(none)).Message);
        Assert.Equal("Assertion failed: name is not null", Assert.Throws<AssertionException>(() => Check.Null(name)).Message);
        Assert.Equal("Assertion failed: count is not null", Assert.Throws<AssertionException>(() => Check.Null(count)).Message);
    }

    [Theory]
    [InlineData(null, "Assertion failed: value is null")]
    [InlineData("", "Assertion failed: value is empty")]
    [InlineData("  ", "Assertion failed: value is white space")]
    public void NotNullOrWhiteSpace_fails_on_text_without_content(string? value, string message)
    {
        Assert.Equal(message, Assert.Throws<AssertionException>(() => Check.NotNullOrWhiteSpace(value)).Message);
        Check.NullOrWhiteSpace(value);
    }

    [Fact]
    public void NotNullOrWhiteSpace_returns_text_with_content_and_NullOrWhiteSpace_fails_on_it()
    {
        string? version = "1.0.0";

        string checkedVersion = Check.NotNullOrWhiteSpace(version);

        Assert.Equal("1.0.0", checkedVersion);
        Assert.Equal(
            "Assertion failed: version is not null, empty or white space",
            Assert.Throws<AssertionException>(() => Check.NullOrWhiteSpace(version)).Message);
    }

    [Theory]
    [InlineData(null, "Assertion failed: value is null")]
    [InlineData("", "Assertion failed: value is empty")]
    public void NotNullOrEmpty_fails_on_null_or_empty_text(string? value, string message)
    {
        Assert.Equal(message, Assert.Throws<AssertionException>(() => Check.NotNullOrEmpty(value)).Message);
        Check.NullOrEmpty(value);
    }

    [Fact]
    public void NotNullOrEmpty_counts_white_space_as_content_and_NullOrEmpty_fails_on_it()
    {
        string? blank = "  ";

        Assert.Equal("  ", Check.NotNullOrEmpty(blank));
        Assert.Equal("Assertion failed: blank is not null or empty", Assert.Throws<AssertionException>(() => Check.NullOrEmpty(blank)).Message);
    }

    [Fact]
    public void NotEmpty_and_Empty_check_text_and_fail_on_null()
    {
        string empty = "";
        string blank = "  ";
        string missing = null!;

        Assert.Equal("  ", Check.NotEmpty(blank));
        Check.Empty(empty);

        Assert.Equal("Assertion failed: empty is empty", Assert.Throws<AssertionException>(() => Check.NotEmpty(empty)).Message);
        Assert.Equal("Assertion failed: blank is not empty", Assert.Throws<AssertionException>(() => Check.Empty(blank)).Message);
        Assert.Equal("Assertion failed: missing is null", Assert.Throws<AssertionException>(() => Check.NotEmpty(missing)).Message);
        Assert.Equal("Assertion failed: missing is null", Assert.Throws<AssertionException>(() => Check.Empty(missing)).Message);
    }

    [Fact]
    public void NotNullOrEmpty_and_NullOrEmpty_check_collections()
    {
        List<string>? files = ["a.txt"];
        string[]? none = [];
        List<string>? missing = null;

        List<string> checkedFiles = Check.NotNullOrEmpty(files);

        Assert.Same(files, checkedFiles);
        Check.NullOrEmpty(none);
        Check.NullOrEmpty(missing);

        Assert.Equal("Assertion failed: none is empty", Assert.Throws<AssertionException>(() => Check.NotNullOrEmpty(none)).Message);
        Assert.Equal("Assertion failed: missing is null", Assert.Throws<AssertionException>(() => Check.NotNullOrEmpty(missing)).Message);
        Assert.Equal("Assertion failed: files is not null or empty", Assert.Throws<AssertionException>(() => Check.NullOrEmpty(files)).Message);
    }

    [Fact]
    public void NotEmpty_and_Empty_check_collections_and_fail_on_null()
    {
        List<string> files = ["a.txt"];
        string[] none = [];
        List<string> missing = null!;
        IEnumerable<int> lazy = Enumerable.Range(0, 2).Where(i => i > 0);

        Assert.Same(files, Check.NotEmpty(files));
        Assert.Same(lazy, Check.NotEmpty(lazy));
        Check.Empty(none);

        Assert.Equal("Assertion failed: none is empty", Assert.Throws<AssertionException>(() => Check.NotEmpty(none)).Message);
        Assert.Equal("Assertion failed: files is not empty", Assert.Throws<AssertionException>(() => Check.Empty(files)).Message);
        Assert.Equal("Assertion failed: lazy is not empty", Assert.Throws<AssertionException>(() => Check.Empty(lazy)).Message);
        Assert.Equal("Assertion failed: missing is null", Assert.Throws<AssertionException>(() => Check.NotEmpty(missing)).Message);
        Assert.Equal("Assertion failed: missing is null", Assert.Throws<AssertionException>(() => Check.Empty(missing)).Message);
    }

    [Fact]
    public void Checks_whether_files_and_directories_exist()
    {
        AbsolutePath directory = (AbsolutePath)Directory.CreateTempSubdirectory("baun-assert-tests-").FullName;

        try
        {
            AbsolutePath file = directory / "file.txt";
            File.WriteAllText(file, "content");
            AbsolutePath missing = directory / "missing";

            Assert.Equal(file, Check.FileExists(file));
            Assert.Equal(missing, Check.FileDoesNotExist(missing));
            Assert.Equal(directory, Check.FileDoesNotExist(directory));
            Assert.Equal(directory, Check.DirectoryExists(directory));
            Assert.Equal(missing, Check.DirectoryDoesNotExist(missing));
            Assert.Equal(file, Check.DirectoryDoesNotExist(file));

            Assert.Equal($"Assertion failed: file {missing} doesn't exist", Assert.Throws<AssertionException>(() => Check.FileExists(missing)).Message);
            Assert.Equal($"Assertion failed: file {directory} doesn't exist", Assert.Throws<AssertionException>(() => Check.FileExists(directory)).Message);
            Assert.Equal($"Assertion failed: file {file} exists", Assert.Throws<AssertionException>(() => Check.FileDoesNotExist(file)).Message);
            Assert.Equal($"Assertion failed: directory {file} doesn't exist", Assert.Throws<AssertionException>(() => Check.DirectoryExists(file)).Message);
            Assert.Equal($"Assertion failed: directory {directory} exists", Assert.Throws<AssertionException>(() => Check.DirectoryDoesNotExist(directory)).Message);
            Assert.Equal("No output", Assert.Throws<AssertionException>(() => Check.DirectoryExists(missing, "No output")).Message);
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public async Task A_failed_assertion_fails_the_step_with_its_message_only()
    {
        var build = new AssertBuild();

        var (exitCode, output) = await RunAsync(build, "Pack");

        Assert.Equal(1, exitCode);
        Assert.Empty(build.Executed);
        Assert.Contains("Working tree is dirty", output);
        Assert.Contains("Step Check failed", output);
        Assert.DoesNotContain("AssertionException", output);
        Assert.DoesNotContain(" at ", output);
        Assert.Matches(@"Pack\s+Not run", output);
        Assert.Contains("Build failed", output);
    }

    [Fact]
    public async Task A_failed_assertion_in_a_hook_is_shown_as_its_message_only()
    {
        var (exitCode, output) = await RunAsync(new AssertHookBuild());

        Assert.Equal(1, exitCode);
        Assert.Contains("Hook not ready", output);
        Assert.Contains("Hook OnBuildCreatedAsync failed", output);
        Assert.DoesNotContain("AssertionException", output);
    }

    private static async Task<(int ExitCode, string Output)> RunAsync(IBaunBuild build, params string[] arguments)
    {
        var console = new TestConsole().Width(250);

        var exitCode = await new BuildRunner(build, console, ParameterSources.None, CIProviderType.None, openInBrowser: _ => false).RunAsync(arguments);

        return (exitCode, console.Output);
    }
}

internal sealed partial class AssertBuild
{
    public List<string> Executed { get; } = [];

    public Step Check() => _ => _
        .Executes(() => Baun.Assert.Fail("Working tree is dirty"));

    public Step Pack() => _ => _
        .DependsOn(Check)
        .Executes(() => Executed.Add(nameof(Pack)));
}

[Entry(nameof(Run))]
internal sealed partial class AssertHookBuild : IOnBuildCreated
{
    public Step Run() => _ => _
        .Executes(() => { });

    public Task OnBuildCreatedAsync()
    {
        Baun.Assert.Fail("Hook not ready");
        return Task.CompletedTask;
    }
}
