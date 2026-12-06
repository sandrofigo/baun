---
title: Modules
description: Share steps, parameters and their dependencies between builds, and plug them in with an attribute.
---

A module is a set of steps and parameters that several builds can share, for example from a NuGet package. A build plugs it in with an attribute, and its steps then run like the build's own.

## Defining a Module

A module is a `partial` class marked with `[Module]`. It has steps and parameters like a build class:

```csharp
[Module(Prefix = "DotNet")]
public partial class DotNetSteps
{
    [Parameter("Configuration to build")]
    public string Configuration = "Release";

    public Step Compile => _ => _
        .Executes(() => DotNet.Build().Configuration(Configuration).Run());

    public Step Test => _ => _
        .DependsOn(Compile)
        .Executes(() => DotNet.Test().Configuration(Configuration).Run());
}
```

Make steps `public` so builds can depend on them. To share a module between repositories, put it in a class library that references the `Baun` package, and reference that library from your builds.

Give a shared module a prefix with `[Module(Prefix = "...")]`, such as `NuGet` for `NuGetSteps`, so builds get short, readable names without setting one. Its parameters are read from environment variables named with the prefix, such as `NUGET_API_KEY` for `NuGet.ApiKey`, so pick names that don't clash with variables other tools set: a parameter `Root` with the prefix `DotNet` would read `DOTNET_ROOT`, which the .NET SDK uses.

## Using a Module

Add `[Uses<T>]` to the build class for each module it uses. baun adds a property named after the module's class, so steps can depend on the module's steps:

```csharp
[Entry(nameof(Publish))]
[Uses<DotNetSteps>]
[Uses<NuGetSteps>]
partial class Build
{
    Step Publish => _ => _
        .DependsOn(DotNetSteps.Test, NuGetSteps.Push)
        .Executes(() => { });
}
```

A module can use other modules the same way. A run has one instance of each module, however many classes use it, so a step of a module runs only once.

If the class already has a member named like the module's class, or uses two modules whose classes have the same name, name the property with `[Uses<Acme.DotNetSteps>(Property = "AcmeDotNet")]`.

To hook the build's own steps into a module's steps, use `Before`, `After` and `Triggers` (see [Control Flow](../../guides/control-flow/)):

```csharp
Step Lint => _ => _
    .Before(DotNetSteps.Compile)
    .Executes(() => { });
```

## Names

The steps and parameters of a module are named with its prefix and a `.`, so a build step `Compile` and the module step `DotNet.Compile` can both exist:

```shell
baun DotNet.Test --dotnet.configuration Release
```

Like the build's own names, they're case-insensitive and ignore dashes and underscores. Parameter names also ignore the `.`, so `--DotNet.Configuration` and `--dotnet-configuration` both work, `"DotNet.Configuration"` and `"dotnetConfiguration"` in `parameters.json` too, and the environment variable is `DOTNET_CONFIGURATION`. Module parameters work like build parameters with the prefix in front of their names.

So a build parameter and a module parameter whose names only differ in the `.`, such as `DotNetConfiguration` and `DotNet.Configuration`, are a compiler error (`BAUN011`), and so is a module parameter named like a built-in option. Rename the build parameter with `[Parameter(Name = "...")]` or give the module another prefix.

The prefix is the one set with `[Module(Prefix = "...")]`, or the name of the class. To give a module another prefix, set it where you use it:

```csharp
[Uses<DotNetSteps>(Prefix = "Net")]
partial class Build
```

A module has one prefix for the whole run. The prefix the build class gives it wins, then the one the first module that uses it gives it.

## Linking Parameters

To pass the value of a build parameter to modules, mark it with `[Link]`. Name each module parameter with `nameof`, or with its full name for a parameter that isn't public:

```csharp
[Parameter("Configuration to build")]
[Link(nameof(DotNetSteps.Configuration), "NuGet.Configuration")]
string Configuration = "Debug";
```

The module parameter gets the build parameter's value, its initial value included. A value for the module parameter itself, such as `--dotnet.configuration Release`, still wins. The link only works one way: setting the module parameter doesn't change the build parameter.

A module can link its parameters to the modules it uses the same way, so `NuGetSteps` can pass its `Configuration` on to `DotNetSteps`. Values pass along these links, so a build that links its `Configuration` to `NuGet.Configuration` reaches `DotNet.Configuration` too. When the build and a module link to the same parameter, the build's link wins.

A module parameter baun can't find, or one of another type, is a compiler error (`BAUN018`), also for the private parameters of a module from a package.

## Entry Step

The [entry step](../../guides/concept/) can be a step of a module. Name it with `nameof` or with its full name, such as `"DotNet.Test"`. A step baun can't find is a compiler error (`BAUN004`):

```csharp
[Entry(nameof(DotNetSteps.Test))]
[Uses<DotNetSteps>]
partial class Build
{
}
```

## Configuration and Hooks

A module can implement `IConfigureBuild` and the [hook interfaces](../../guides/hooks/), like a build class. baun configures the modules before the build class, so the build's settings win (see [Configuration](../../customization/configuration/)).
