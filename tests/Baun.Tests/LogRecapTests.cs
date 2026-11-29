using Baun.CI;
using Baun.Logging;
using Spectre.Console.Testing;

namespace Baun.Tests;

public class LogRecapTests
{
    private const string Heading = "Errors and Warnings";

    [Fact]
    public async Task Repeats_warnings_and_then_errors_with_their_step_before_the_summary()
    {
        var (exitCode, output) = await RunAsync(new RecapBuild());

        Assert.Equal(1, exitCode);

        int heading = output.IndexOf(Heading, StringComparison.Ordinal);
        int table = output.IndexOf("Status", StringComparison.Ordinal);
        Assert.True(heading >= 0);
        Assert.True(heading < table);

        string recap = output[heading..table];
        Assert.Matches(
            @"WRN Compile: Obsolete API.*\n.*WRN Failing: Almost.*\n.*ERR Compile: Missing file.*\n.*ERR Failing: Step Failing failed",
            recap);
        Assert.DoesNotContain("Information", recap);
        Assert.DoesNotContain("Clean", recap);
    }

    [Fact]
    public async Task Repeats_an_identical_message_of_a_step_once()
    {
        var (_, output) = await RunAsync(new RecapBuild());

        string recap = output[output.IndexOf(Heading, StringComparison.Ordinal)..];
        Assert.Equal(3, CountOccurrences(output, "Obsolete API"));
        Assert.Equal(1, CountOccurrences(recap, "Obsolete API"));
    }

    [Fact]
    public async Task Repeats_an_exception_as_its_type_and_message_only()
    {
        var (_, output) = await RunAsync(new RecapBuild());

        string recap = output[output.IndexOf(Heading, StringComparison.Ordinal)..];
        Assert.Contains("InvalidOperationException: Boom", recap);
        Assert.DoesNotContain(" at ", recap);
        Assert.Contains(" at ", output[..output.IndexOf(Heading, StringComparison.Ordinal)]);
    }

    [Fact]
    public async Task Writes_no_recap_without_warnings_or_errors()
    {
        var (exitCode, output) = await RunAsync(new SampleBuild());

        Assert.Equal(0, exitCode);
        Assert.DoesNotContain(Heading, output);
    }

    [Fact]
    public async Task Repeats_messages_outside_a_step_under_build()
    {
        var (_, output) = await RunAsync(new RecapHookBuild());

        string recap = output[output.IndexOf(Heading, StringComparison.Ordinal)..];
        Assert.Contains("WRN Build: Cleaning up after the failure", recap);
    }

    [Fact]
    public async Task Leaves_out_warnings_the_verbosity_hides()
    {
        var (_, output) = await RunAsync(new RecapBuild(), "--verbosity", "Error");

        string recap = output[output.IndexOf(Heading, StringComparison.Ordinal)..];
        Assert.DoesNotContain("WRN", recap);
        Assert.Contains("ERR Failing: Step Failing failed", recap);
    }

    [Fact]
    public async Task Writes_the_recap_in_its_own_log_group_in_CI()
    {
        var (_, output) = await RunAsync(new RecapBuild(), CIProviderType.GitHubActions);

        string[] lines = output.ReplaceLineEndings("\n").Split('\n');
        int start = Array.IndexOf(lines, $"::group::{Heading}");
        int end = Array.LastIndexOf(lines, "::endgroup::");

        Assert.True(start >= 0);
        Assert.True(end > start);
        Assert.Contains(lines[start..end], line => line.Contains("ERR Failing: Step Failing failed"));
        Assert.Contains(lines.Skip(end), line => line.Contains("Build failed"));
        Assert.Contains(lines.Skip(end), line => line.Contains("Status"));
    }

    private static int CountOccurrences(string text, string value) =>
        (text.Length - text.Replace(value, string.Empty, StringComparison.Ordinal).Length) / value.Length;

    private static Task<(int ExitCode, string Output)> RunAsync(IBaunBuild build, params string[] arguments) =>
        RunAsync(build, CIProviderType.None, arguments);

    private static async Task<(int ExitCode, string Output)> RunAsync(IBaunBuild build, CIProviderType provider, params string[] arguments)
    {
        var console = new TestConsole().Width(250);

        var exitCode = await new BuildRunner(build, console, ParameterSources.None, provider, openInBrowser: _ => false).RunAsync(arguments);

        return (exitCode, console.Output);
    }
}

[Entry(nameof(Failing))]
internal sealed partial class RecapBuild
{
    public Step Clean() => _ => _
        .Executes(() => Log.Information("Information"));

    public Step Compile() => _ => _
        .DependsOn(Clean)
        .Executes(() =>
        {
            Log.Warning("Obsolete API");
            Log.Error("Missing file");
            Log.Warning("Obsolete API");
        });

    public Step Failing() => _ => _
        .DependsOn(Compile)
        .Executes(() =>
        {
            Log.Warning("Almost");
            throw new InvalidOperationException("Boom");
        });
}

[Entry(nameof(Failing))]
internal sealed partial class RecapHookBuild : IOnBuildFailed
{
    public Step Failing() => _ => _
        .Executes(() => throw new InvalidOperationException("Boom"));

    public Task OnBuildFailedAsync()
    {
        Log.Warning("Cleaning up after the failure");
        return Task.CompletedTask;
    }
}
