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

baun adds a property that returns the module, named after the module's class or [`Property`](#property), so steps can depend on the module's steps:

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

Gets or sets the prefix of the module's step and parameter names, overriding its [`ModuleAttribute.Prefix`](../../baun/moduleattribute/#prefix). If both the build class and a module set a prefix for the same module, the build class's prefix wins.

### Property

```csharp
public string? Property { get; init; }
```

Gets or sets the name of the property that returns the module. Defaults to the name of the module's class. Set it when the class already has a member of that name, or uses two modules whose classes have the same name.
