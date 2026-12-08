---
title: "LinkAttribute"
description: "Passes the value of a parameter to parameters of the modules its class uses."
editUrl: false
---

Namespace: `Baun`

```csharp
public sealed class LinkAttribute : Attribute
```

Passes the value of a parameter to parameters of the modules its class uses.

Name each module parameter with `nameof`, or with its full name as on the command line:

```csharp
[Parameter("Configuration to build")]
[Link(nameof(DotNetSteps.Configuration), "NuGet.Configuration")]
string Configuration = "Debug";
```

A module parameter gets the parameter's value, including its initial value, unless the module parameter has a value of its own, such as from `--dotnet.configuration`. baun reports a compiler error for a module parameter it can't find.

## Constructors

### LinkAttribute(string\[\])

```csharp
public LinkAttribute(params string[] parameters)
```

Passes the value of a parameter to parameters of the modules its class uses.

Name each module parameter with `nameof`, or with its full name as on the command line:

```csharp
[Parameter("Configuration to build")]
[Link(nameof(DotNetSteps.Configuration), "NuGet.Configuration")]
string Configuration = "Debug";
```

A module parameter gets the parameter's value, including its initial value, unless the module parameter has a value of its own, such as from `--dotnet.configuration`. baun reports a compiler error for a module parameter it can't find.

Parameters:

- `parameters`: The module parameters, such as `nameof(DotNetSteps.Configuration)` or `"DotNet.Configuration"`.

## Properties

### Parameters

```csharp
public IReadOnlyList<string> Parameters { get; }
```

Gets the module parameters.
