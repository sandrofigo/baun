using Baun.SourceGenerators;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Baun.Tests;

public partial class StepGeneratorTests
{
    private const string Modules = """
        [Module(Prefix = "DotNet")]
        public partial class DotNetSteps
        {
            [Parameter]
            public string Configuration = "Release";

            [Parameter]
            int Retries = 1;

            [Parameter]
            private string? Verbosity;

            public Step Compile => _ => _;

            public Step Test => _ => _.DependsOn(Compile);
        }

        [Module]
        [Uses<DotNetSteps>]
        public partial class NuGetSteps
        {
            public Step Pack => _ => _.DependsOn(DotNetSteps.Test);
        }

        """;

    [Fact]
    public void Implements_the_module_interface_for_a_module_with_its_prefix()
    {
        var (diagnostics, sources) = RunGenerator(Modules);

        Assert.Empty(diagnostics);
        var source = Assert.Single(sources, source => source.Contains("partial class DotNetSteps"));
        Assert.Contains("partial class DotNetSteps : global::Baun.IBaunModule", source);
        Assert.Contains("string? global::Baun.IBaunModule.Prefix => \"DotNet\";", source);
        Assert.DoesNotContain("IBaunModule.Prefix", Assert.Single(sources, source => source.Contains("partial class NuGetSteps")));
    }

    [Fact]
    public void Adds_a_property_and_a_slot_for_each_module_a_class_uses()
    {
        var (diagnostics, sources) = RunGenerator(Modules + """
            [Uses<DotNetSteps>(Prefix = "Net")]
            [Uses<NuGetSteps>]
            partial class Build
            {
            }
            """);

        Assert.Empty(diagnostics);
        var source = Assert.Single(sources, source => source.Contains("partial class Build"));
        Assert.Contains("partial class Build : global::Baun.IBaunBuild", source);
        Assert.Contains("private global::DotNetSteps DotNetSteps => this.__baunDotNetSteps;", source);
        Assert.Contains("new global::Baun.BaunModuleSlot(typeof(global::DotNetSteps), static () => new global::DotNetSteps(), module => this.__baunDotNetSteps = (global::DotNetSteps)module, \"Net\"),", source);
        Assert.Contains("new global::Baun.BaunModuleSlot(typeof(global::NuGetSteps), static () => new global::NuGetSteps(), module => this.__baunNuGetSteps = (global::NuGetSteps)module),", source);
    }

    [Fact]
    public void Compiles_a_build_that_uses_modules()
    {
        var compilation = CreateCompilationWithoutCli(Modules + """
            [Entry(nameof(DotNetSteps.Test))]
            [Uses<DotNetSteps>]
            [Uses<NuGetSteps>]
            partial class Build
            {
                [Parameter]
                [Link(nameof(DotNetSteps.Configuration), "DotNet.Verbosity")]
                string? Configuration = "Debug";

                Step Publish => _ => _.DependsOn(DotNetSteps.Compile, NuGetSteps.Pack);
            }
            """);

        CSharpGeneratorDriver.Create(new StepGenerator()).RunGeneratorsAndUpdateCompilation(compilation, out var output, out var diagnostics);

        Assert.Empty(diagnostics);
        Assert.Empty(output.GetDiagnostics().Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error));
    }

    [Fact]
    public void Lists_the_steps_and_parameters_of_a_module_in_an_attribute()
    {
        var (_, sources) = RunGenerator(Modules);

        Assert.Contains(
            "[global::Baun.BaunModuleMembers(new string[] { \"Compile\", \"Test\" }, new string[] { \"Configuration\", \"Retries\", \"Verbosity\" }, new string[] { \"string\", \"int\", \"string\" })]",
            Assert.Single(sources, source => source.Contains("partial class DotNetSteps")));
    }

    [Theory]
    [InlineData("\"DotNet.Verbosity\"", "\"Verbosity\"")]
    [InlineData("\"dotnet.configuration\"", "\"Configuration\"")]
    [InlineData("\"dotnet_configuration\"", "\"Configuration\"")]
    public void Links_to_a_private_parameter_of_a_module_in_another_assembly(string argument, string parameter)
    {
        var (diagnostics, sources) = RunGeneratorWithModuleLibrary($$"""
            [Uses<DotNetSteps>]
            partial class Build
            {
                [Parameter]
                [Link({{argument}})]
                string? Value = "Debug";
            }
            """);

        Assert.Empty(diagnostics);
        Assert.Contains($"new global::Baun.BaunParameterLink(typeof(global::DotNetSteps), {parameter})", Assert.Single(sources));
    }

    [Theory]
    [InlineData("\"DotNet.Missing\"", "the module 'DotNetSteps' has no parameter 'Missing'")]
    [InlineData("\"DotNet.Retries\"", "its type 'int' differs from 'string'")]
    public void Reports_an_error_for_a_link_to_a_module_in_another_assembly_it_can_not_resolve(string argument, string reason)
    {
        var (diagnostics, _) = RunGeneratorWithModuleLibrary($$"""
            [Uses<DotNetSteps>]
            partial class Build
            {
                [Parameter]
                [Link({{argument}})]
                string Value = "Debug";
            }
            """);

        var diagnostic = Assert.Single(diagnostics);
        Assert.Equal("BAUN018", diagnostic.Id);
        Assert.Contains(reason, diagnostic.GetMessage());
    }

    [Theory]
    [InlineData("\"DotNet.Internal\"", null)]
    [InlineData("\"dotnet.compile\"", null)]
    [InlineData("\"DotNet.Tset\"", "BAUN004")]
    public void Resolves_an_entry_step_of_a_module_in_another_assembly(string argument, string? error)
    {
        var (diagnostics, sources) = RunGeneratorWithModuleLibrary($$"""
            [Entry({{argument}})]
            [Uses<DotNetSteps>]
            partial class Build
            {
            }
            """);

        if (error is null)
        {
            Assert.Empty(diagnostics);
            Assert.Contains("global::Baun.IBaunBuild.Entry => new global::Baun.BaunEntry(typeof(global::DotNetSteps)", Assert.Single(sources));
        }
        else
        {
            Assert.Equal(error, Assert.Single(diagnostics).Id);
        }
    }

    /// <summary>
    /// Runs the generator on <paramref name="source"/> in a compilation that references the modules as a compiled
    /// assembly, whose private members the compiler doesn't see.
    /// </summary>
    private static (IReadOnlyList<Diagnostic> Diagnostics, string[] Sources) RunGeneratorWithModuleLibrary(string source)
    {
        var library = CreateCompilationWithoutCli(Modules.Replace("public Step Compile", "Step Internal => _ => _;\n\n    public Step Compile"), OutputKind.DynamicallyLinkedLibrary)
            .WithAssemblyName("Modules");
        CSharpGeneratorDriver.Create(new StepGenerator()).RunGeneratorsAndUpdateCompilation(library, out var output, out _);

        using var stream = new MemoryStream();
        var emitted = output.Emit(stream);
        Assert.True(emitted.Success, string.Join(Environment.NewLine, emitted.Diagnostics));

        var compilation = CreateCompilationWithoutCli(source, OutputKind.DynamicallyLinkedLibrary)
            .AddReferences(MetadataReference.CreateFromImage(stream.ToArray()));
        var result = CSharpGeneratorDriver.Create(new StepGenerator()).RunGenerators(compilation).GetRunResult();

        return (result.Diagnostics, result.GeneratedTrees.Select(tree => tree.ToString()).ToArray());
    }

    /// <summary>
    /// Returns a compilation of <paramref name="source"/> that references the Baun library but not the baun tool, which
    /// has its own copy of some of its types.
    /// </summary>
    private static CSharpCompilation CreateCompilationWithoutCli(string source, OutputKind outputKind = OutputKind.ConsoleApplication)
    {
        var compilation = CreateCompilation(source, outputKind, NullableContextOptions.Enable);
        var cli = compilation.References.Where(reference => reference.Display?.EndsWith("Baun.Cli.dll", StringComparison.OrdinalIgnoreCase) == true);

        return compilation.RemoveReferences(cli);
    }

    [Fact]
    public void Adds_no_entry_point_for_a_module()
    {
        var (diagnostics, sources) = RunGenerator(Modules + """
            partial class Build
            {
                Step Test => _ => _;
            }
            """, OutputKind.ConsoleApplication);

        Assert.Empty(diagnostics);
        Assert.Contains("RunAsync<global::Build>", Assert.Single(sources, source => source.Contains("class BaunEntryPoint")));
    }

    [Theory]
    [InlineData("nameof(DotNetSteps.Test)")]
    [InlineData("\"DotNet.Test\"")]
    [InlineData("\"dotnet.test\"")]
    public void Registers_an_entry_step_of_a_module(string argument)
    {
        var (diagnostics, sources) = RunGenerator(Modules + $$"""
            [Entry({{argument}})]
            [Uses<DotNetSteps>]
            partial class Build
            {
            }
            """);

        Assert.Empty(diagnostics);
        Assert.Contains(
            "global::Baun.BaunEntry? global::Baun.IBaunBuild.Entry => new global::Baun.BaunEntry(typeof(global::DotNetSteps), \"Test\");",
            Assert.Single(sources, source => source.Contains("partial class Build")));
    }

    [Theory]
    [InlineData("\"DotNet.Tset\"", "DotNet.Tset")]
    [InlineData("\"Net.Test\"", "Net.Test")]
    [InlineData("nameof(NuGetSteps.Pack)", "NuGetSteps.Pack")]
    public void Reports_an_error_for_an_entry_that_is_not_a_step_of_a_used_module(string argument, string name)
    {
        var (diagnostics, _) = RunGenerator(Modules + $$"""
            [Entry({{argument}})]
            [Uses<DotNetSteps>]
            partial class Build
            {
            }
            """);

        var diagnostic = Assert.Single(diagnostics);
        Assert.Equal("BAUN004", diagnostic.Id);
        Assert.Contains($"'{name}' is not a step", diagnostic.GetMessage());
    }

    [Theory]
    [InlineData("nameof(DotNetSteps.Configuration)", "typeof(global::DotNetSteps), \"Configuration\"")]
    [InlineData("\"DotNet.Configuration\"", "typeof(global::DotNetSteps), \"Configuration\"")]
    [InlineData("\"dotnet.verbosity\"", "typeof(global::DotNetSteps), \"Verbosity\"")]
    [InlineData("\"DotNetVerbosity\"", "typeof(global::DotNetSteps), \"Verbosity\"")]
    public void Registers_the_module_parameters_a_parameter_links_to(string argument, string target)
    {
        var (diagnostics, sources) = RunGenerator(Modules + $$"""
            [Uses<DotNetSteps>]
            partial class Build
            {
                [Parameter]
                [Link({{argument}})]
                string? Configuration = "Debug";
            }
            """);

        Assert.Empty(diagnostics);
        Assert.Contains(
            $"Links: new global::Baun.BaunParameterLink[] {{ new global::Baun.BaunParameterLink({target}) }}, Get: () => this.Configuration),",
            Assert.Single(sources, source => source.Contains("partial class Build")));
    }

    [Fact]
    public void Registers_several_links_of_one_attribute()
    {
        var (diagnostics, sources) = RunGenerator(Modules + """
            [Uses<DotNetSteps>]
            partial class Build
            {
                [Parameter]
                [Link(nameof(DotNetSteps.Configuration), "DotNet.Verbosity")]
                string Configuration = "Debug";
            }
            """);

        Assert.Empty(diagnostics);
        Assert.Contains(
            "new global::Baun.BaunParameterLink(typeof(global::DotNetSteps), \"Configuration\"), new global::Baun.BaunParameterLink(typeof(global::DotNetSteps), \"Verbosity\")",
            Assert.Single(sources, source => source.Contains("partial class Build")));
    }

    [Theory]
    [InlineData("\"Configuration\"", "Configuration", "no used module has this parameter")]
    [InlineData("\"Net.Configuration\"", "Net.Configuration", "no used module has the prefix 'Net'")]
    [InlineData("\"DotNet.Missing\"", "DotNet.Missing", "the module 'DotNetSteps' has no parameter 'Missing'")]
    [InlineData("\"DotNet.Retries\"", "DotNet.Retries", "its type 'int' differs from 'string'")]
    [InlineData("nameof(DotNetSteps.Compile)", "DotNetSteps.Compile", "'DotNetSteps.Compile' is not a parameter")]
    [InlineData("nameof(Other.Value)", "Other.Value", "the module 'Other' isn't used")]
    [InlineData("nameof(DotNetSteps.Configuration), \"DotNet.Configuration\"", "DotNet.Configuration", "it's linked more than once")]
    public void Reports_an_error_for_a_link_it_can_not_resolve(string arguments, string name, string reason)
    {
        var (diagnostics, _) = RunGenerator(Modules + $$"""
            [Module]
            public partial class Other
            {
                [Parameter]
                public string Value = "";
            }

            [Uses<DotNetSteps>]
            partial class Build
            {
                [Parameter]
                [Link({{arguments}})]
                string Configuration = "Debug";
            }
            """);

        var diagnostic = Assert.Single(diagnostics);
        Assert.Equal("BAUN018", diagnostic.Id);
        Assert.Contains($"can't link to '{name}': {reason}", diagnostic.GetMessage());
    }

    [Theory]
    [InlineData("[Parameter] string DotNetConfiguration = \"\";", "DotNetConfiguration")]
    [InlineData("[Parameter(Name = \"dotnet_retries\")] int Count;", "Count")]
    public void Reports_an_error_for_a_build_parameter_set_by_the_environment_variable_of_a_module_parameter(string declaration, string name)
    {
        var (diagnostics, _) = RunGenerator(Modules + $$"""
            [Uses<DotNetSteps>]
            partial class Build
            {
                {{declaration}}
            }
            """);

        var diagnostic = Assert.Single(diagnostics);
        Assert.Equal("BAUN011", diagnostic.Id);
        Assert.Contains($"The parameter '{name}' conflicts with the module parameter", diagnostic.GetMessage());
        Assert.Contains("which is set by the same option and environment variable", diagnostic.GetMessage());
    }

    [Theory]
    [InlineData("Pl", "An", "'--plan'")]
    [InlineData("He", "Lp", "'--help'")]
    [InlineData("Baun", "Step", "'--baun-step'")]
    public void Reports_an_error_for_a_module_parameter_named_like_a_built_in_option(string prefix, string name, string option)
    {
        var (diagnostics, _) = RunGenerator($$"""
            [Module(Prefix = "{{prefix}}")]
            public partial class OtherSteps
            {
                [Parameter]
                public string {{name}} = "";
            }

            [Uses<OtherSteps>]
            partial class Build
            {
            }
            """);

        var diagnostic = Assert.Single(diagnostics);
        Assert.Equal("BAUN011", diagnostic.Id);
        Assert.Contains($"'{prefix}.{name}' conflicts with the built-in option {option}", diagnostic.GetMessage());
    }

    [Fact]
    public void Reports_an_error_for_module_parameters_set_by_the_same_environment_variable()
    {
        var (diagnostics, _) = RunGenerator(Modules + """
            [Module(Prefix = "DotNetConfig")]
            public partial class OtherSteps
            {
                [Parameter]
                public string Uration = "";
            }

            [Uses<DotNetSteps>]
            [Uses<OtherSteps>]
            partial class Build
            {
            }
            """);

        var diagnostic = Assert.Single(diagnostics);
        Assert.Equal("BAUN011", diagnostic.Id);
        Assert.Contains("'DotNet.Configuration' conflicts with the module parameter 'DotNetConfig.Uration'", diagnostic.GetMessage());
    }

    [Fact]
    public void Keeps_a_build_parameter_whose_name_only_matches_a_module_parameter_on_the_command_line()
    {
        var (diagnostics, _) = RunGenerator(Modules + """
            [Uses<DotNetSteps>]
            partial class Build
            {
                [Parameter]
                string Configuration = "";
            }
            """);

        Assert.Empty(diagnostics);
    }

    [Theory]
    [InlineData("nameof(DotNetSteps.Configuration)")]
    [InlineData("\"DotNet.Configuration\"")]
    public void Registers_the_link_of_a_module_parameter_to_a_module_it_uses(string argument)
    {
        var (diagnostics, sources) = RunGenerator(Modules + $$"""
            [Module(Prefix = "Docs")]
            [Uses<DotNetSteps>]
            public partial class DocsSteps
            {
                [Parameter]
                [Link({{argument}})]
                string Configuration = "Debug";
            }
            """);

        Assert.Empty(diagnostics);
        Assert.Contains(
            "Links: new global::Baun.BaunParameterLink[] { new global::Baun.BaunParameterLink(typeof(global::DotNetSteps), \"Configuration\") }",
            Assert.Single(sources, source => source.Contains("partial class DocsSteps")));
    }

    [Fact]
    public void Reports_an_error_for_a_link_of_a_module_to_a_module_it_does_not_use()
    {
        var (diagnostics, _) = RunGenerator(Modules + """
            [Module(Prefix = "Docs")]
            public partial class DocsSteps
            {
                [Parameter]
                [Link(nameof(DotNetSteps.Configuration))]
                string Configuration = "Debug";
            }
            """);

        var diagnostic = Assert.Single(diagnostics);
        Assert.Equal("BAUN018", diagnostic.Id);
        Assert.Contains("the module 'DotNetSteps' isn't used", diagnostic.GetMessage());
    }

    [Fact]
    public void Names_the_property_of_a_module_with_the_given_name()
    {
        var (diagnostics, sources) = RunGenerator(Modules + """
            namespace Other
            {
                [Module(Prefix = "OtherNet")]
                public partial class DotNetSteps
                {
                    public Step Compile => _ => _;
                }
            }

            [Uses<DotNetSteps>]
            [Uses<Other.DotNetSteps>(Property = "OtherDotNet")]
            partial class Build
            {
                Step All => _ => _.DependsOn(DotNetSteps.Compile, OtherDotNet.Compile);
            }
            """);

        Assert.Empty(diagnostics);
        var source = Assert.Single(sources, source => source.Contains("partial class Build"));
        Assert.Contains("private global::Other.DotNetSteps OtherDotNet => this.__baunOtherDotNet;", source);
        Assert.Contains("private global::DotNetSteps DotNetSteps => this.__baunDotNetSteps;", source);
    }

    [Theory]
    [InlineData("[Uses<DotNetSteps>]\n[Uses<Other.DotNetSteps>]", "", "DotNetSteps", "the module 'DotNetSteps' has a property of the same name")]
    [InlineData("[Uses<DotNetSteps>]", "string DotNetSteps = \"\";", "DotNetSteps", "the class has a member of the same name")]
    [InlineData("[Uses<DotNetSteps>(Property = \"RootDirectory\")]", "", "RootDirectory", "the class has a member of the same name")]
    [InlineData("[Uses<DotNetSteps>(Property = \"Build\")]", "", "Build", "it's the name of the class")]
    [InlineData("[Uses<DotNetSteps>(Property = \"1Net\")]", "", "1Net", "it isn't a valid name")]
    public void Reports_an_error_for_a_module_property_it_can_not_add(string uses, string member, string property, string reason)
    {
        var (diagnostics, _) = RunGenerator(Modules + $$"""
            namespace Other
            {
                [Module(Prefix = "OtherNet")]
                public partial class DotNetSteps
                {
                }
            }

            {{uses}}
            partial class Build
            {
                {{member}}
            }
            """);

        var diagnostic = Assert.Single(diagnostics, diagnostic => diagnostic.Id == "BAUN022");
        Assert.Contains($"The property '{property}' for the module", diagnostic.GetMessage());
        Assert.Contains(reason, diagnostic.GetMessage());
    }
    [Fact]
    public void Reports_an_error_for_a_used_type_that_is_not_a_module()
    {
        var (diagnostics, _) = RunGenerator("""
            public partial class Helper
            {
                public Step Run => _ => _;
            }

            [Uses<Helper>]
            partial class Build
            {
            }
            """);

        Assert.Contains(diagnostics, diagnostic => diagnostic.Id == "BAUN016" && diagnostic.GetMessage().Contains("'Helper' can't be used as a module"));
    }

    [Fact]
    public void Reports_an_error_for_modules_with_the_same_prefix()
    {
        var (diagnostics, _) = RunGenerator(Modules + """
            [Uses<DotNetSteps>]
            [Uses<NuGetSteps>(Prefix = "dotnet")]
            partial class Build
            {
            }
            """);

        var diagnostic = Assert.Single(diagnostics);
        Assert.Equal("BAUN017", diagnostic.Id);
        Assert.Contains("DotNetSteps, NuGetSteps", diagnostic.GetMessage());
    }

    [Theory]
    [InlineData("[Module(Prefix = \"Dot.Net\")]", "[Uses<Steps>]")]
    [InlineData("[Module]", "[Uses<Steps>(Prefix = \"\")]")]
    public void Reports_an_error_for_an_invalid_prefix(string module, string uses)
    {
        var (diagnostics, _) = RunGenerator($$"""
            {{module}}
            public partial class Steps
            {
                public Step Run => _ => _;
            }

            {{uses}}
            partial class Build
            {
            }
            """);

        Assert.Contains(diagnostics, diagnostic => diagnostic.Id == "BAUN020");
    }

    [Fact]
    public void Warns_about_modules_that_give_a_module_different_prefixes()
    {
        var (diagnostics, _) = RunGenerator("""
            [Module]
            public partial class Shared
            {
                public Step Run => _ => _;
            }

            [Module]
            [Uses<Shared>(Prefix = "One")]
            public partial class First
            {
            }

            [Module]
            [Uses<Shared>(Prefix = "Two")]
            public partial class Second
            {
            }

            [Uses<First>]
            [Uses<Second>]
            partial class Build
            {
            }
            """);

        var diagnostic = Assert.Single(diagnostics);
        Assert.Equal("BAUN021", diagnostic.Id);
        Assert.Equal(DiagnosticSeverity.Warning, diagnostic.Severity);
        Assert.Contains("different prefixes: One, Two. It gets 'One'.", diagnostic.GetMessage());
    }

    [Fact]
    public void Reports_an_error_for_an_entry_on_a_module()
    {
        var (diagnostics, _) = RunGenerator("""
            [Module]
            [Entry(nameof(Run))]
            public partial class Steps
            {
                public Step Run => _ => _;
            }
            """);

        var diagnostic = Assert.Single(diagnostics);
        Assert.Equal("BAUN019", diagnostic.Id);
        Assert.Equal(DiagnosticSeverity.Error, diagnostic.Severity);
    }

    [Fact]
    public void Reports_an_error_for_a_module_class_that_is_not_partial()
    {
        var (diagnostics, sources) = RunGenerator("""
            [Module]
            public class Steps
            {
                public Step Run => _ => _;
            }
            """);

        Assert.Equal("BAUN015", Assert.Single(diagnostics).Id);
        Assert.Empty(sources);
    }

    [Fact]
    public void Reports_an_error_for_a_parameter_name_with_a_dot()
    {
        var (diagnostics, _) = RunGenerator("""
            partial class Build
            {
                [Parameter(Name = "Dot.Net")]
                string Configuration = "Debug";

                Step Run => _ => _;
            }
            """);

        var diagnostic = Assert.Single(diagnostics);
        Assert.Equal("BAUN011", diagnostic.Id);
        Assert.Contains("the '.' that separates the prefix of a module parameter", diagnostic.GetMessage());
    }
}
