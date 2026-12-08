---
title: "ModuleAttribute"
description: "Marks a class as a module: a set of steps and parameters that builds plug in with UsesAttribute<TModule>."
editUrl: false
---

Namespace: `Baun`

```csharp
public sealed class ModuleAttribute : Attribute
```

Marks a class as a module: a set of steps and parameters that builds plug in with [`UsesAttribute<TModule>`](../../baun/usesattribute-1/).

A module is a `partial` class with steps and parameters, like a build class. It can live in the build or in a library that builds reference, such as a NuGet package:

```csharp
[Module(Prefix = "DotNet")]
public partial class DotNetSteps
{
    [Parameter("Configuration to build")]
    public string Configuration = "Release";

    public Step Compile => _ => _
        .Executes(() => DotNet.Build(s => s.Configuration(Configuration)));
}
```

Its steps and parameters are named with its prefix, such as `baun DotNet.Compile --dotnet.configuration Debug`. baun reports a compiler error when a parameter's name matches a parameter of the build or of another module.

## Constructors

### ModuleAttribute()

```csharp
public ModuleAttribute()
```

## Properties

### Prefix

```csharp
public string? Prefix { get; init; }
```

Gets or sets the prefix of the module's step and parameter names. Defaults to the name of the class.
