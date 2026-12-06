# ![baun](https://raw.githubusercontent.com/sandrofigo/baun/main/docs/src/assets/baun_logotype_cropped.png)

[![NuGet](https://img.shields.io/nuget/v/Baun.svg)](https://www.nuget.org/packages/Baun) [![NuGet downloads](https://img.shields.io/nuget/dt/Baun.svg)](https://www.nuget.org/packages/Baun)

**baun** is a build pipeline system that lets you write any kind of workflow, such as CI/CD, releases, or local automation, in plain C#.

Inspired by [NUKE](https://github.com/nuke-build/nuke), baun treats your build as a regular C# program. You define steps and their dependencies in C#, and you get the full power of the language and its tooling: IntelliSense, refactoring, debugging, and NuGet packages. You don't have to maintain YAML or shell scripts.

> **Status:** baun is in early development. APIs and features described here may change.

**[Read the documentation at baun.dev](https://baun.dev)**

## Getting Started

baun requires [.NET 10](https://dotnet.microsoft.com/download) or later. Install the `baun` tool, create a build in the root of your repository and run it:

```shell
dotnet tool install --global Baun.Cli
baun init
baun
```

`baun init` creates a build project in the `build` folder, or a single `Build.cs` file, along with bootstrap scripts, so others can run the build with `./build.sh` or `./build.cmd` without installing anything first. See [Getting Started](https://baun.dev/getting-started/) for the details.

## Example

A build is a `partial class` whose steps are properties of type `Step`. baun runs the steps in dependency order:

```csharp
[Entry(nameof(Test))]
partial class Build
{
    [Parameter("Configuration to build")]
    string Configuration = "Release";

    Step Compile => _ => _
        .Executes(() =>
        {
            DotNet.Build().Configuration(Configuration).Run();
        });

    Step Test => _ => _
        .DependsOn(Compile)
        .Executes(() =>
        {
            DotNet.Test().Configuration(Configuration).Run();
        });
}
```

Running `baun` without arguments starts the entry step, so `Compile` runs first and then `Test`.

## Why This Exists

NUKE showed how well it works to treat a build as a regular C# program. However, it is no longer maintained, and some of its API choices can get in the way. baun builds on the same idea with a fresh API designed around how builds are written day to day. It doesn't cover everything NUKE did, but it covers the essentials of everyday builds.

## Documentation

- [Concept](https://baun.dev/guides/concept/): steps, dependencies, the entry step and how a run works
- [Control Flow](https://baun.dev/guides/control-flow/): conditions, ordering, triggers, failure handling and skipping steps
- [Assertions](https://baun.dev/guides/assertions/): check values in steps, inline on text and collections too, and fail a step on purpose
- [Paths](https://baun.dev/guides/paths/): build paths with `/`, find files, read and write text and JSON, and zip
- [Hooks](https://baun.dev/guides/hooks/): run code at points of a build, such as when a step fails
- [Customization](https://baun.dev/customization/configuration/): configure a build, its step headings, summary, log output and hooks, and share the setup between builds
- [Parameters](https://baun.dev/guides/parameters/): set values from the command line, environment variables or `parameters.json`
- [Modules](https://baun.dev/guides/modules/): share steps, parameters and their dependencies between builds, and plug them in with `[Uses<T>]`
- [Enumerations](https://baun.dev/guides/enumerations/): enum-like types whose items map to a value of any type, usable as parameters
- [Logging](https://baun.dev/guides/logging/): write messages from steps, set the verbosity and customize the output
- [Running Tools](https://baun.dev/guides/tools/): run command-line tools from steps
- [Solutions and Projects](https://baun.dev/guides/solutions-and-projects/): read solutions and projects and their properties
- [dotnet](https://baun.dev/tools/dotnet/) and [git](https://baun.dev/tools/git/): typed commands for the .NET CLI and git
- [CI](https://baun.dev/guides/ci/): CI providers, GitHub Actions, releases and changelogs
- [Project or Single File](https://baun.dev/guides/project-or-single-file/): the two ways to set up a build, and debugging it
- [Migrating from NUKE](https://baun.dev/guides/migrating-from-nuke/): move a NUKE build to baun
- [baun CLI](https://baun.dev/reference/cli/): every command and option
- [API Reference](https://baun.dev/api/): every public type and member, from the XML docs of the code

AI agents can read the docs as Markdown, starting at [baun.dev/llms.txt](https://baun.dev/llms.txt), or all at once from [baun.dev/llms-full.txt](https://baun.dev/llms-full.txt).

## Contributing

If you'd like to help more people discover baun, consider giving it a ⭐. Pull requests for bug fixes or practical additions are welcome too.

See [Development](https://baun.dev/contributing/development/) for how to build and test baun, and [`CHANGELOG.md`](https://github.com/sandrofigo/baun/blob/main/CHANGELOG.md) for the changes in each version.

## License

baun is licensed under the [MIT License](https://github.com/sandrofigo/baun/blob/main/LICENSE).
