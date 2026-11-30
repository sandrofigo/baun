---
title: Project or Single File
description: The two ways to set up a build.
---

baun supports two ways to set up a build. Both use the same API and the same `Build.cs` entry point, so you can switch between them at any time. A project build is the recommended choice for most repositories. A single-file build suits small builds that fit comfortably in one file.

| | Project | Single file |
| --- | --- | --- |
| Files | `Build.cs`, a `.csproj`, and any other files you add | Only `Build.cs` |
| Package reference | `PackageReference` in the `.csproj` | `#:package` line in `Build.cs` |
| Steps | `partial class Build` spread across any number of files | `partial class Build` in `Build.cs` |
| Run | `baun Test` | `baun Test` |

## Project Builds

A project build is a regular .NET console project, for example in a `build` folder, that references baun as a NuGet package:

```xml
<!-- build/_build.csproj -->
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net10.0</TargetFramework>
    <RootNamespace></RootNamespace>
    <ManagePackageVersionsCentrally>false</ManagePackageVersionsCentrally>
    <IsPackable>false</IsPackable>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Baun" Version="0.7.0" />
  </ItemGroup>

</Project>
```

`baun init` adds an empty `Directory.Build.props` and `Directory.Build.targets` to the build folder, so the build doesn't pick up your repository's settings, such as TreatWarningsAsErrors or analyzers, which could break it. Put settings for the build in these files, because init never overwrites them. Central package management is off, so the version of Baun stays in the project file.

Init also adds an `.editorconfig` and a `_build.csproj.DotSettings` file, so IDEs don't flag the conventions of baun builds, such as `_ => _` or steps that could be static. Without the [baun CLI](../../reference/cli/), you run a step with the .NET SDK directly:

```shell
dotnet run --project build -- Test
```

## Debugging a Build

A project build is a regular console app, so you debug it like one: open `build/_build.csproj` in Visual Studio, Rider or VS Code, set breakpoints in your steps and start debugging. Pass the step and options as program arguments in the run configuration, such as `Pack --configuration Release`. Any working directory inside the repository works, such as the IDE's default output folder, because baun finds the [root directory](../../guides/paths/#root-directory) by searching upward for the `.baun` folder.

## Organizing Larger Builds

In a project build, you can spread the build class across as many files as you like, because it's `partial`. For example, keep the main steps in `Build.cs` and the deployment steps in `DeploySteps.cs`:

```csharp
// Build.cs
[Entry(nameof(Test))]
partial class Build
{
    // Clean, Compile, Test and Pack
}
```

```csharp
// DeploySteps.cs
partial class Build
{
    Step DeployStaging => _ => _
        .DependsOn(Pack)
        .Executes(() =>
        {
            // deploy to staging
        });

    Step DeployProduction => _ => _
        .DependsOn(DeployStaging)
        .Executes(() =>
        {
            // deploy to production
        });
}
```

All parts form one class, so steps in any file can depend on steps in any other file without a prefix. The source generator finds steps in every part.

## Single-File Builds

For a small build with a handful of steps, a single file is a valid alternative to a project. Single-file builds use the file-based apps introduced in .NET 10: the `#:package` line at the top of `Build.cs` references baun, and the .NET SDK takes care of the rest. You don't need a `.csproj` file, a solution, or a separate build folder. The rest of `Build.cs` looks the same as in a project build.

Without the [baun CLI](../../reference/cli/), you run a step with the .NET SDK directly:

```shell
dotnet run Build.cs -- Test
```

On Linux and macOS you can also make the build directly executable. Add a shebang as the first line of `Build.cs`:

```csharp
#!/usr/bin/env dotnet
#:package Baun@0.7.0
```

Then mark the file as executable and run it:

```shell
chmod +x Build.cs
./Build.cs Test
```

When a single-file build outgrows one file, turn it into a project with `dotnet project convert Build.cs`.
