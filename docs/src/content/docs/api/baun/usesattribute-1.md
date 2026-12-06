---
title: "UsesAttribute<TModule>"
description: "Plugs the module TModule into a build class or another module, so its steps and parameters become part of the build."
editUrl: false
---

Namespace: `Baun`

```csharp
public sealed class UsesAttribute<TModule> : Attribute
    where TModule : class, IBaunModule, new()
```

Plugs the module `TModule` into a build class or another module, so its steps and parameters become part of the build.

baun adds a property named after the module's class, or [`Property`](#property), that returns the module, so steps can depend on its steps:

```csharp
[Uses<DotNetSteps>]
partial class Build
{
    Step Publish => _ => _
        .DependsOn(DotNetSteps.Compile);
}
```

A run has one instance of each module, however many classes use it.

Type parameters:

- `TModule`: A class marked with [`ModuleAttribute`](../../baun/moduleattribute/).

## Constructors

### UsesAttribute()

```csharp
public UsesAttribute()
```

## Properties

### Prefix

```csharp
public string? Prefix { get; init; }
```

Gets or sets the prefix of the module's step and parameter names, in place of its [`ModuleAttribute.Prefix`](../../baun/moduleattribute/#prefix). The prefix of the build class wins over that of a module.

### Property

```csharp
public string? Property { get; init; }
```

Gets or sets the name of the property that returns the module. Defaults to the name of the module's class. Set it when the class already has a member of that name, or uses two modules whose classes have the same name.
