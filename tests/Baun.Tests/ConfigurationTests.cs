using System.Text.RegularExpressions;
using Baun.CI;
using Baun.Logging;
using Serilog.Core;
using Serilog.Events;
using Spectre.Console;
using Spectre.Console.Testing;

namespace Baun.Tests;

public class ConfigurationTests
{
    [Fact]
    public async Task Runs_configured_hooks_after_the_hook_interface_in_the_order_they_were_added()
    {
        var calls = new List<string>();
        var build = new ConfiguredBuild(configuration => configuration
            .OnBuildCreated(() => calls.Add("BuildCreated"))
            .OnBuildInitialized(async () =>
            {
                await Task.Yield();
                calls.Add("BuildInitialized");
            })
            .OnStepStarted(step => calls.Add($"StepStarted {step} 1"))
            .OnStepStarted(step => calls.Add($"StepStarted {step} 2"))
            .OnStepSucceeded(step => calls.Add($"StepSucceeded {step}"))
            .OnStepCompleted(step => calls.Add($"StepCompleted {step}"))
            .OnBuildSucceeded(() => calls.Add("BuildSucceeded"))
            .OnBuildCompleted(() => calls.Add("BuildCompleted")))
        {
            Calls = calls
        };

        var result = await RunAsync(build, "First");

        Assert.Equal(0, result.ExitCode);
        Assert.Equal(
        [
            "BuildCreated",
            "BuildInitialized",
            "StepStarted First (interface)",
            "StepStarted First 1",
            "StepStarted First 2",
            "Execute First",
            "StepSucceeded First",
            "StepCompleted First",
            "BuildSucceeded",
            "BuildCompleted"
        ], calls);
    }

    [Fact]
    public async Task Runs_the_configured_failure_hooks_when_a_step_fails()
    {
        var calls = new List<string>();
        var build = new ConfiguredBuild(configuration => configuration
            .OnStepFailed((step, exception) => calls.Add($"StepFailed {step} {exception.Message}"))
            .OnBuildFailed(async () =>
            {
                await Task.Yield();
                calls.Add("BuildFailed");
            }))
        {
            Calls = calls,
            FailingStep = "First"
        };

        var result = await RunAsync(build, "First");

        Assert.Equal(1, result.ExitCode);
        Assert.Equal(["StepStarted First (interface)", "Execute First", "StepFailed First Boom", "BuildFailed"], calls);
    }

    [Fact]
    public async Task Fails_the_step_when_a_configured_started_hook_throws()
    {
        var calls = new List<string>();
        var build = new ConfiguredBuild(configuration => configuration
            .OnStepStarted(_ => throw new InvalidOperationException("Hook"))
            .OnStepStarted(step => calls.Add($"StepStarted {step} 2")))
        {
            Calls = calls
        };

        var result = await RunAsync(build, "First");

        Assert.Equal(1, result.ExitCode);
        Assert.Equal(["StepStarted First (interface)"], calls);
        Assert.Matches(@"First\s+Failed", result.Output);
    }

    [Fact]
    public async Task Stops_at_the_first_configured_build_hook_that_throws()
    {
        var calls = new List<string>();
        var build = new ConfiguredBuild(configuration => configuration
            .OnBuildCompleted(() => throw new InvalidOperationException("Hook"))
            .OnBuildCompleted(() => calls.Add("BuildCompleted 2")));

        var result = await RunAsync(build, "First");

        Assert.Equal(1, result.ExitCode);
        Assert.DoesNotContain("BuildCompleted 2", calls);
        Assert.Contains("Hook OnBuildCompletedAsync failed", result.Output);
        Assert.Contains("Build failed", result.Output);
    }

    [Fact]
    public async Task Fails_without_running_steps_when_configure_throws()
    {
        var build = new ConfiguredBuild(_ => throw new InvalidOperationException("Broken"));

        var result = await RunAsync(build, "First");

        Assert.Equal(1, result.ExitCode);
        Assert.Empty(build.Calls);
        Assert.Contains("ERR Configure failed", result.Output);
        Assert.Contains("Broken", result.Output);
    }

    [Fact]
    public async Task Fails_without_running_steps_when_a_serilog_change_throws()
    {
        var build = new ConfiguredBuild(configuration => configuration
            .Logging(logging => logging.Serilog(_ => throw new InvalidOperationException("Broken"))));

        var result = await RunAsync(build, "First");

        Assert.Equal(1, result.ExitCode);
        Assert.Empty(build.Calls);
        Assert.Contains("ERR Configure failed", result.Output);
    }

    [Fact]
    public async Task Uses_the_configured_minimum_level_when_no_verbosity_is_set()
    {
        var build = new ConfiguredBuild(configuration => configuration
            .Logging(logging => logging.MinimumLevel(LogLevel.Warning)));

        var result = await RunAsync(build, "Levels");

        Assert.Equal(0, result.ExitCode);
        Assert.DoesNotContain("INF information", result.Output);
        Assert.Contains("WRN warning", result.Output);
    }

    [Fact]
    public async Task The_verbosity_option_overrides_the_configured_minimum_level()
    {
        var build = new ConfiguredBuild(configuration => configuration
            .Logging(logging => logging.MinimumLevel(LogLevel.Warning)));

        var result = await RunAsync(build, "Levels", "--verbosity", "information");

        Assert.Contains("INF information", result.Output);
    }

    [Fact]
    public async Task The_verbosity_variable_overrides_the_configured_minimum_level()
    {
        var build = new ConfiguredBuild(configuration => configuration
            .Logging(logging => logging.MinimumLevel(LogLevel.Warning)));
        var sources = new ParameterSources(new Dictionary<string, string> { [BuildRunner.VerbosityVariable] = "information" }, null);

        var result = await RunAsync(build, sources, "Levels");

        Assert.Contains("INF information", result.Output);
    }

    [Fact]
    public async Task Writes_messages_with_the_configured_output_template()
    {
        var build = new ConfiguredBuild(configuration => configuration
            .Logging(logging => logging.OutputTemplate("[{Level:w}] {Level:u} {Level} {Level:w3} > {Message}")));

        var result = await RunAsync(build, "Levels");

        Assert.Contains("[information] INFORMATION Information inf > information", result.Output);
    }

    [Fact]
    public async Task Writes_properties_of_the_output_template_and_nothing_for_missing_ones()
    {
        var build = new ConfiguredBuild(configuration => configuration
            .Logging(logging => logging
                .Serilog(serilog => serilog.Enrich.WithProperty("Machine", "agent-1"))
                .OutputTemplate("{Machine} {Missing}| " + LoggingConfiguration.DefaultOutputTemplate)));

        var result = await RunAsync(build, "Levels");

        Assert.Matches(new Regex(@"^agent-1 \| \d\d:\d\d:\d\d INF information$", RegexOptions.Multiline), result.Output);
    }

    [Fact]
    public async Task Writes_the_timestamp_in_the_format_of_the_output_template()
    {
        var build = new ConfiguredBuild(configuration => configuration
            .Logging(logging => logging.OutputTemplate("{Timestamp:yyyy} {Message}")));

        var result = await RunAsync(build, "Levels");

        Assert.Matches(new Regex(@"^\d{4} information$", RegexOptions.Multiline), result.Output);
    }

    [Fact]
    public async Task Indents_further_lines_of_a_message_to_where_the_message_starts_in_the_output_template()
    {
        var build = new ConfiguredBuild(configuration => configuration
            .Logging(logging => logging.OutputTemplate("{Level:u3} | {Message} <")));

        var result = await RunAsync(build, "MultiLine");

        Assert.Contains("INF | first\n      second <\n", result.Output.ReplaceLineEndings("\n"));
    }

    [Fact]
    public async Task Writes_the_errors_and_warnings_with_the_output_template()
    {
        var build = new ConfiguredBuild(configuration => configuration
            .Logging(logging => logging.OutputTemplate("{Level:w3}: {Message}")));

        var result = await RunAsync(build, "Levels");

        Assert.Contains("wrn: Levels: warning", result.Output);
    }

    [Theory]
    [InlineData("{Timestamp} {Level}")]
    [InlineData("{Level:x} {Message}")]
    [InlineData("{Timestamp:%} {Message}")]
    public void Rejects_an_invalid_output_template(string template) =>
        Assert.Throws<ArgumentException>(() => new LoggingConfiguration().OutputTemplate(template));

    [Fact]
    public async Task Writes_messages_to_configured_serilog_sinks()
    {
        var sink = new CollectingSink();
        var build = new ConfiguredBuild(configuration => configuration
            .Logging(logging => logging.Serilog(serilog => serilog.WriteTo.Sink(sink))));

        await RunAsync(build, "Levels");

        Assert.Contains("information", sink.Messages);
    }

    [Fact]
    public async Task Writes_step_headings_with_the_configured_header()
    {
        var headings = new List<string>();
        var build = new ConfiguredBuild(configuration => configuration
            .Logging(logging => logging.StepHeader(header =>
            {
                headings.Add($"{header.Number}/{header.Count} {header.Title}");
                header.Out.WriteLine($"== {header.Title} ==");
            })));

        var result = await RunAsync(build, "All");

        Assert.Equal(["1/3 First", "2/3 Last", "3/3 Levels", "/ Errors and Warnings"], headings);
        Assert.Contains("== First ==", result.Output);
        Assert.DoesNotContain("╭", result.Output);
    }

    [Fact]
    public async Task Writes_step_headings_with_spectre_console()
    {
        var build = new ConfiguredBuild(configuration => configuration
            .Logging(logging => logging.StepHeader(header => header.Console.MarkupLine($"[blue]{Markup.Escape(header.Title)}[/]"))));

        var result = await RunAsync(build, "First");

        Assert.StartsWith("First\n", result.Output.ReplaceLineEndings("\n"));
    }

    [Fact]
    public async Task Leaves_out_step_headings_that_write_nothing()
    {
        var build = new ConfiguredBuild(configuration => configuration
            .Logging(logging => logging.StepHeader(_ => { })));

        var result = await RunAsync(build, "Levels");

        Assert.Equal(0, result.ExitCode);
        Assert.DoesNotContain("╭", result.Output);
        Assert.Matches(new Regex(@"\A\d\d:\d\d:\d\d INF information", RegexOptions.Multiline), result.Output);
    }

    [Fact]
    public async Task Doesnt_write_step_headings_in_CI()
    {
        bool called = false;
        var build = new ConfiguredBuild(configuration => configuration
            .Logging(logging => logging.StepHeader(_ => called = true)));
        var console = new TestConsole().Width(250);

        await new BuildRunner(build, console, ParameterSources.None, CIProviderType.GitHubActions).RunAsync(["Levels"], TestContext.Current.CancellationToken);

        Assert.False(called);
    }

    [Fact]
    public async Task Fails_the_step_when_its_heading_throws_and_writes_the_default_heading_for_the_errors_and_warnings()
    {
        var build = new ConfiguredBuild(configuration => configuration
            .Logging(logging => logging.StepHeader(_ => throw new InvalidOperationException("Bad header"))));

        var result = await RunAsync(build, "First");

        Assert.Equal(1, result.ExitCode);
        Assert.DoesNotContain("Execute First", build.Calls);
        Assert.Contains("Bad header", result.Output);
        Assert.Contains("│ Errors and Warnings │", result.Output);
    }

    [Theory]
    [InlineData(nameof(StepHeaders.Box))]
    [InlineData(nameof(StepHeaders.Underline))]
    [InlineData(nameof(StepHeaders.Line))]
    public async Task Writes_built_in_headings_of_short_steps_as_wide_as_the_errors_and_warnings_heading(string name)
    {
        Action<StepHeaderContext> header = name switch
        {
            nameof(StepHeaders.Box) => StepHeaders.Box,
            nameof(StepHeaders.Underline) => StepHeaders.Underline,
            _ => StepHeaders.Line,
        };
        var build = new ConfiguredBuild(configuration => configuration.Logging(logging => logging.StepHeader(header)));

        var result = await RunAsync(build, "Levels");

        string[] lines = result.Output.ReplaceLineEndings("\n").Split('\n');
        int step = Array.FindIndex(lines, line => line.Contains("Levels") && !line.Contains("INF"));
        int recap = Array.FindIndex(lines, line => line.Contains("Errors and Warnings"));

        Assert.Equal(string.Empty, lines[step - (name == nameof(StepHeaders.Box) ? 2 : 1)]);
        Assert.Equal(Math.Max(lines[recap].Length, lines[recap + 1].Length), Math.Max(lines[step].Length, lines[step + 1].Length));
    }

    [Fact]
    public void Writes_the_title_over_a_line_with_the_underline_heading()
    {
        var console = new TestConsole();
        console.Profile.Capabilities.Unicode = true;

        StepHeaders.Underline(new StepHeaderContext("Compile", 1, 1, console));

        Assert.Equal($"\n Compile\n{new string('─', 20)}\n\n", console.Output.ReplaceLineEndings("\n"));
    }

    [Fact]
    public void Writes_the_title_within_a_line_with_the_line_heading()
    {
        var console = new TestConsole();
        console.Profile.Capabilities.Unicode = true;

        StepHeaders.Line(new StepHeaderContext("Compile", 1, 1, console));

        Assert.Equal($"\n── Compile {new string('─', 14)}\n\n", console.Output.ReplaceLineEndings("\n"));
    }

    [Fact]
    public async Task Writes_the_configured_summary_and_result_line()
    {
        BuildSummaryContext? summary = null;
        var build = new ConfiguredBuild(configuration => configuration
            .Logging(logging => logging
                .Summary(context =>
                {
                    summary = context;
                    context.Out.WriteLine($"{context.Steps.Count} steps");
                })
                .ResultLine(context => context.Out.WriteLine(context.Succeeded ? "OK" : "FAILED"))))
        {
            FailingStep = "Last"
        };

        var result = await RunAsync(build, "All", "--skip", "Levels");

        Assert.Equal(1, result.ExitCode);
        Assert.NotNull(summary);
        Assert.False(summary.Succeeded);
        Assert.Equal(
        [
            new StepResult("First", StepStatus.Succeeded, summary.Steps[0].Duration),
            new StepResult("Last", StepStatus.Failed, summary.Steps[1].Duration),
            new StepResult("Levels", StepStatus.Skipped, null)
        ], summary.Steps);
        Assert.EndsWith("3 steps\nFAILED\n", result.Output.ReplaceLineEndings("\n"));
        Assert.DoesNotContain("Build failed", result.Output);
    }

    [Fact]
    public async Task Leaves_out_the_summary_and_result_line_that_write_nothing()
    {
        var build = new ConfiguredBuild(configuration => configuration
            .Logging(logging => logging.Summary(_ => { }).ResultLine(_ => { })));

        var result = await RunAsync(build, "First");

        Assert.Equal(0, result.ExitCode);
        Assert.DoesNotContain("Duration", result.Output);
        Assert.DoesNotContain("Build succeeded", result.Output);
    }

    [Fact]
    public async Task Writes_the_built_in_summary_and_result_line_when_the_configured_ones_throw()
    {
        var build = new ConfiguredBuild(configuration => configuration
            .Logging(logging => logging
                .Summary(_ => throw new InvalidOperationException("Bad summary"))
                .ResultLine(_ => throw new InvalidOperationException("Bad result"))));

        var result = await RunAsync(build, "First");

        Assert.Equal(0, result.ExitCode);
        Assert.Contains("ERR Summary failed", result.Output);
        Assert.Contains("ERR Result line failed", result.Output);
        Assert.Matches(@"First\s+Succeeded", result.Output);
        Assert.Contains("Build succeeded", result.Output);
    }

    private static Task<RunResult> RunAsync(IBaunBuild build, params string[] arguments) =>
        RunAsync(build, ParameterSources.None, arguments);

    private static async Task<RunResult> RunAsync(IBaunBuild build, ParameterSources sources, params string[] arguments)
    {
        var console = new TestConsole().Width(250);

        var exitCode = await new BuildRunner(build, console, sources, CIProviderType.None, openInBrowser: _ => false).RunAsync(arguments);

        return new RunResult(exitCode, console.Output);
    }

    private sealed record RunResult(int ExitCode, string Output);

    private sealed class CollectingSink : ILogEventSink
    {
        public List<string> Messages { get; } = [];

        public void Emit(LogEvent logEvent) => Messages.Add(logEvent.RenderMessage());
    }
}

[Entry(nameof(All))]
internal sealed partial class ConfiguredBuild(Action<BaunConfiguration> configure) : IConfigureBuild, IOnStepStarted
{
    public List<string> Calls { get; init; } = [];

    public string? FailingStep { get; init; }

    public Step First => _ => _
        .Executes(() => Execute(nameof(First)));

    public Step Last => _ => _
        .DependsOn(First)
        .Executes(() => Execute(nameof(Last)));

    public Step Levels => _ => _
        .Executes(() =>
        {
            Log.Information("information");
            Log.Warning("warning");
        });

    public Step MultiLine => _ => _
        .Executes(() => Log.Information("first\nsecond"));

    public Step All => _ => _
        .DependsOn(Last, Levels);

    public void Configure(BaunConfiguration config) => configure(config);

    public Task OnStepStartedAsync(string step)
    {
        Calls.Add($"StepStarted {step} (interface)");
        return Task.CompletedTask;
    }

    private void Execute(string step)
    {
        Calls.Add($"Execute {step}");

        if (step == FailingStep)
        {
            throw new InvalidOperationException("Boom");
        }
    }
}
