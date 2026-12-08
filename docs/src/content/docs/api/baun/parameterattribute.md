---
title: "ParameterAttribute"
description: "Marks a field or property of the build class as a parameter, which baun sets before it runs any step."
editUrl: false
---

Namespace: `Baun`

```csharp
public sealed class ParameterAttribute : Attribute
```

Marks a field or property of the build class as a parameter, which baun sets before it runs any step.

A parameter is set from, in order of precedence:

1. the command line, such as `--configuration Release`
2. an environment variable, such as `CONFIGURATION=Release`
3. `.baun/parameters.json` in the nearest `.baun` folder of the current directory or its parents, such as `{ "Configuration": "Release" }`

When none of them sets it, the parameter keeps its initial value. Names match case-insensitively and ignore `-` and `_`, so `NuGetApiKey` is set by `--nuget-api-key` and `NUGET_API_KEY`.

```csharp
partial class Build
{
    [Parameter("Configuration to build")]
    string Configuration = "Debug";
}
```

A parameter field can be `readonly`. baun reports a compiler error for a parameter it can't set, such as a `const` field, a property without a setter or an unsupported type.

A parameter of a non-nullable reference type without an initial value, such as `Solution Solution;`, is required. If it has no value, baun fails before any step runs, so it doesn't need `= null!`. When only some steps need a parameter, make it nullable and declare it on those steps with [`StepBuilder.Requires`](../../baun/stepbuilder/#requires).

## Constructors

### ParameterAttribute(string?)

```csharp
public ParameterAttribute(string? description = null)
```

Marks a field or property of the build class as a parameter, which baun sets before it runs any step.

A parameter is set from, in order of precedence:

1. the command line, such as `--configuration Release`
2. an environment variable, such as `CONFIGURATION=Release`
3. `.baun/parameters.json` in the nearest `.baun` folder of the current directory or its parents, such as `{ "Configuration": "Release" }`

When none of them sets it, the parameter keeps its initial value. Names match case-insensitively and ignore `-` and `_`, so `NuGetApiKey` is set by `--nuget-api-key` and `NUGET_API_KEY`.

```csharp
partial class Build
{
    [Parameter("Configuration to build")]
    string Configuration = "Debug";
}
```

A parameter field can be `readonly`. baun reports a compiler error for a parameter it can't set, such as a `const` field, a property without a setter or an unsupported type.

A parameter of a non-nullable reference type without an initial value, such as `Solution Solution;`, is required. If it has no value, baun fails before any step runs, so it doesn't need `= null!`. When only some steps need a parameter, make it nullable and declare it on those steps with [`StepBuilder.Requires`](../../baun/stepbuilder/#requires).

Parameters:

- `description`: The description shown in the build's help.

## Properties

### Description

```csharp
public string? Description { get; }
```

Gets the description shown in the build's help.

### Name

```csharp
public string? Name { get; init; }
```

Gets or sets the parameter's name, if it differs from the name of the field or property.
