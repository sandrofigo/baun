using Baun.CI;
using Spectre.Console.Testing;

namespace Baun.Tests;

public class ModuleTests
{
    [Fact]
    public async Task Runs_a_build_step_and_a_module_step_of_the_same_name()
    {
        var build = new ModularBuild();

        var result = await RunAsync(build, "Compile");

        Assert.Equal(0, result.ExitCode);
        Assert.Equal(["Lib.Compile Debug", "Compile"], build.Library.Executed);
    }

    [Fact]
    public async Task Runs_a_module_step_by_its_full_name_in_any_case()
    {
        var build = new ModularBuild();

        var result = await RunAsync(build, "lib.test");

        Assert.Equal(0, result.ExitCode);
        Assert.Equal(["Lib.Compile Debug", "Lib.Test"], build.Library.Executed);
    }

    [Fact]
    public async Task Creates_one_instance_of_a_module_for_all_classes_that_use_it()
    {
        var build = new ModularBuild();

        var result = await RunAsync(build, "Pkg.Pack");

        Assert.Equal(0, result.ExitCode);
        Assert.Same(build.Library, build.Packaging.Library);
        Assert.Equal(["Lib.Compile Debug", "Lib.Test", "Pack"], build.Library.Executed);
    }

    [Fact]
    public async Task Names_a_module_with_the_prefix_the_build_gives_it()
    {
        var result = await RunAsync(new ModularBuild(), "PackagingModule.Pack");

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("Unknown step PackagingModule.Pack.", result.Output);
    }

    [Theory]
    [InlineData("--lib.configuration")]
    [InlineData("--Lib.Configuration")]
    [InlineData("--LIB.CONFIGURATION")]
    [InlineData("--lib-configuration")]
    [InlineData("--LibConfiguration")]
    public async Task Sets_a_module_parameter_by_its_full_name_with_or_without_the_dot(string option)
    {
        var build = new ModularBuild();

        var result = await RunAsync(build, "Lib.Compile", option, "Release");

        Assert.Equal(0, result.ExitCode);
        Assert.Equal(["Lib.Compile Release"], build.Library.Executed);
    }


    [Theory]
    [InlineData("LIB_CONFIGURATION")]
    [InlineData("LIB__CONFIGURATION")]
    [InlineData("LibConfiguration")]
    public async Task Sets_a_module_parameter_from_an_environment_variable_with_its_prefix(string variable)
    {
        var build = new ModularBuild();

        var result = await RunAsync(build, new Dictionary<string, string> { [variable] = "Release" }, "Lib.Compile");

        Assert.Equal(0, result.ExitCode);
        Assert.Equal(["Lib.Compile Release"], build.Library.Executed);
    }

    [Theory]
    [InlineData("ACME_SETTING")]
    [InlineData("ACME__SETTING")]
    public async Task Sets_a_build_parameter_from_an_environment_variable_as_before(string variable)
    {
        var build = new ModularBuild();

        var result = await RunAsync(build, new Dictionary<string, string> { [variable] = "FromEnv" }, "Compile");

        Assert.Equal(0, result.ExitCode);
        Assert.Equal("FromEnv", build.AcmeSetting);
    }

    [Theory]
    [InlineData(new string[0], "Debug")]
    [InlineData(new[] { "--configuration", "Release" }, "Release")]
    [InlineData(new[] { "--configuration", "Release", "--channel.configuration", "Staging" }, "Staging")]
    [InlineData(new[] { "--lib.configuration", "Own" }, "Own")]
    public async Task Passes_a_linked_value_along_the_links_of_modules(string[] options, string expected)
    {
        var build = new ChainedLinkBuild();

        var result = await RunAsync(build, ["Channel.Publish", .. options]);

        Assert.Equal(0, result.ExitCode);
        Assert.Equal([$"Lib.Compile {expected}"], build.Library.Executed);
    }

    [Fact]
    public async Task Passes_the_value_of_a_module_parameter_to_a_module_it_uses()
    {
        var build = new ChannelOnlyBuild();

        var result = await RunAsync(build, "Channel.Publish");

        Assert.Equal(0, result.ExitCode);
        Assert.Equal(["Lib.Compile Beta"], build.Library.Executed);
    }

    [Fact]
    public async Task Prefers_the_link_of_the_build_to_the_link_of_a_module()
    {
        var build = new OverridingLinkBuild();

        var result = await RunAsync(build, "Channel.Publish");

        Assert.Equal(0, result.ExitCode);
        Assert.Equal(["Lib.Compile Override"], build.Library.Executed);
    }

    [Fact]
    public async Task Groups_the_steps_and_parameters_of_each_module_in_the_help()
    {
        var result = await RunAsync(new ChainedLinkBuild(), "--help");

        Assert.Equal(0, result.ExitCode);
        Assert.Matches(@"(?s)STEPS:.*CHANNEL STEPS:\s+Channel\.Publish.*LIB STEPS:\s+Lib\.Compile.*PARAMETERS:\s+--configuration.*CHANNEL PARAMETERS:\s+--channel\.configuration.*LIB PARAMETERS:\s+--lib\.configuration.*OPTIONS:", result.Output);
    }

    [Fact]
    public async Task Passes_the_value_of_a_linked_build_parameter_to_the_module()
    {
        var build = new ModularBuild();

        var result = await RunAsync(build, "Lib.Compile", "--configuration", "Staging");

        Assert.Equal(0, result.ExitCode);
        Assert.Equal(["Lib.Compile Staging"], build.Library.Executed);
    }

    [Fact]
    public async Task Prefers_the_module_parameter_over_a_linked_build_parameter()
    {
        var build = new ModularBuild();

        var result = await RunAsync(build, "Lib.Compile", "--configuration", "Staging", "--lib.configuration", "Release");

        Assert.Equal(0, result.ExitCode);
        Assert.Equal("Staging", build.Configuration);
        Assert.Equal(["Lib.Compile Release"], build.Library.Executed);
    }

    [Fact]
    public async Task Checks_the_requirements_of_a_module_step_against_the_module_parameters()
    {
        var result = await RunAsync(new ModularBuild(), "Lib.Push");

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("Step Lib.Push requires parameter Lib.ApiKey. Pass --lib.api-key, set LIB_API_KEY or add it to .baun/parameters.json.", result.Output);
    }

    [Fact]
    public async Task Runs_an_entry_step_of_a_module()
    {
        var build = new ModuleEntryBuild();

        var result = await RunAsync(build);

        Assert.Equal(0, result.ExitCode);
        Assert.Equal(["Lib.Compile Release", "Lib.Test"], build.Library.Executed);
    }

    [Fact]
    public async Task Lists_module_steps_and_parameters_in_the_help()
    {
        var result = await RunAsync(new ModularBuild(), "--help");

        Assert.Equal(0, result.ExitCode);
        Assert.Contains("Lib.Compile", result.Output);
        Assert.Contains("Pkg.Pack", result.Output);
        Assert.Contains("--lib.configuration <value>", result.Output);
        Assert.Contains("Configuration of the library", result.Output);
    }

    [Fact]
    public async Task Configures_the_modules_before_the_build()
    {
        var build = new ConfiguredModularBuild();

        var result = await RunAsync(build, "Main");

        Assert.Equal(0, result.ExitCode);
        Assert.Equal(["Module", "Build"], build.Configured);
    }

    [Fact]
    public async Task Fails_when_two_modules_have_the_same_prefix()
    {
        var result = await RunAsync(new DuplicatePrefixBuild());

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("Modules LibraryModule and PackagingModule both have the prefix Same.", result.Output);
    }

    [Theory]
    [InlineData("DotNet.Configuration", "--dotnet.configuration", "DOTNET_CONFIGURATION")]
    [InlineData("Lib.ApiKey", "--lib.api-key", "LIB_API_KEY")]
    public void Names_the_option_and_environment_variable_of_a_module_parameter(string name, string option, string variable)
    {
        Assert.Equal(option, ParameterResolver.ToOption(name));
        Assert.Equal(variable, ParameterResolver.ToEnvironmentVariable(name));
    }

    [Theory]
    [InlineData("Lib.Configuration")]
    [InlineData("libConfiguration")]
    public async Task Sets_a_module_parameter_from_the_parameters_file_with_or_without_the_dot(string key)
    {
        var file = (AbsolutePath)Path.GetTempFileName();

        try
        {
            File.WriteAllText(file, $$"""{ "{{key}}": "Release" }""");
            var build = new ModularBuild();

            var result = await RunAsync(build, new Dictionary<string, string>(), file, "Lib.Compile");

            Assert.Equal(0, result.ExitCode);
            Assert.Equal(["Lib.Compile Release"], build.Library.Executed);
        }
        finally
        {
            File.Delete(file);
        }
    }

    private static Task<RunResult> RunAsync(IBaunBuild build, params string[] arguments) =>
        RunAsync(build, new Dictionary<string, string>(), arguments);

    private static Task<RunResult> RunAsync(IBaunBuild build, Dictionary<string, string> environment, params string[] arguments) =>
        RunAsync(build, environment, null, arguments);

    private static async Task<RunResult> RunAsync(IBaunBuild build, Dictionary<string, string> environment, AbsolutePath? parametersFile, params string[] arguments)
    {
        var console = new TestConsole().Width(250);

        var exitCode = await new BuildRunner(build, console, new ParameterSources(environment, parametersFile), CIProviderType.None, openInBrowser: _ => false)
            .RunAsync(arguments);

        return new RunResult(exitCode, console.Output);
    }

    private sealed record RunResult(int ExitCode, string Output);
}

[Module(Prefix = "Lib")]
internal sealed partial class LibraryModule
{
    public List<string> Executed { get; } = [];

    [Parameter("Configuration of the library")]
    public string Configuration = "Release";

    [Parameter]
    public string? ApiKey;

    public Step Compile => _ => _
        .Executes(() => Executed.Add($"Lib.Compile {Configuration}"));

    public Step Test => _ => _
        .DependsOn(Compile)
        .Executes(() => Executed.Add("Lib.Test"));

    public Step Push => _ => _
        .Requires(() => ApiKey)
        .Executes(() => Executed.Add("Lib.Push"));
}

[Module]
[Uses<LibraryModule>]
internal sealed partial class PackagingModule
{
    public LibraryModule Library => LibraryModule;

    public Step Pack => _ => _
        .DependsOn(LibraryModule.Test)
        .Executes(() => LibraryModule.Executed.Add("Pack"));
}

[Entry(nameof(Compile))]
[Uses<LibraryModule>]
[Uses<PackagingModule>(Prefix = "Pkg")]
internal sealed partial class ModularBuild
{
    public LibraryModule Library => LibraryModule;

    public PackagingModule Packaging => PackagingModule;

    [Parameter]
    [Link(nameof(LibraryModule.Configuration))]
    public string Configuration = "Debug";

    [Parameter]
    public string? AcmeSetting;

    public Step Compile => _ => _
        .DependsOn(LibraryModule.Compile)
        .Executes(() => LibraryModule.Executed.Add("Compile"));
}

[Entry("lib.test")]
[Uses<LibraryModule>]
internal sealed partial class ModuleEntryBuild
{
    public LibraryModule Library => LibraryModule;
}

[Module(Prefix = "Configured")]
internal sealed partial class ConfiguringModule : IConfigureBuild
{
    public List<string> Configured { get; } = [];

    public void Configure(BaunConfiguration config) => Configured.Add("Module");
}

[Uses<ConfiguringModule>]
internal sealed partial class ConfiguredModularBuild : IConfigureBuild
{
    public List<string> Configured => ConfiguringModule.Configured;

    public Step Main => _ => _;

    public void Configure(BaunConfiguration config) => Configured.Add("Build");
}

internal sealed class DuplicatePrefixBuild : IBaunBuild
{
    public IReadOnlyList<BaunStep> GetSteps() => [];

    public IReadOnlyList<BaunParameter> GetParameters() => [];

    public IReadOnlyList<BaunModuleSlot> GetModules() =>
    [
        new(typeof(LibraryModule), () => new LibraryModule(), _ => { }, "Same"),
        new(typeof(PackagingModule), () => new PackagingModule(), _ => { }, "Same"),
    ];
}

[Module(Prefix = "Channel")]
[Uses<LibraryModule>]
internal sealed partial class ChannelModule
{
    public LibraryModule Library => LibraryModule;

    [Parameter]
    [Link(nameof(LibraryModule.Configuration))]
    public string Configuration = "Beta";

    public Step Publish => _ => _
        .DependsOn(LibraryModule.Compile);
}

[Uses<ChannelModule>]
internal sealed partial class ChannelOnlyBuild
{
    public LibraryModule Library => ChannelModule.Library;
}

[Uses<ChannelModule>]
internal sealed partial class ChainedLinkBuild
{
    public LibraryModule Library => ChannelModule.Library;

    [Parameter]
    [Link(nameof(ChannelModule.Configuration))]
    public string Configuration = "Debug";
}

[Uses<ChannelModule>]
[Uses<LibraryModule>]
internal sealed partial class OverridingLinkBuild
{
    public LibraryModule Library => LibraryModule;

    [Parameter]
    [Link(nameof(ChannelModule.Configuration))]
    public string Configuration = "Debug";

    [Parameter]
    [Link(nameof(LibraryModule.Configuration))]
    public string LibraryConfiguration = "Override";
}
