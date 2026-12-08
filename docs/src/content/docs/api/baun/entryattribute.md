---
title: "EntryAttribute"
description: "Names the step that runs when no step is named on the command line."
editUrl: false
---

Namespace: `Baun`

```csharp
public sealed class EntryAttribute : Attribute
```

Names the step that runs when no step is named on the command line.

Put it on the build class and name the step with `nameof`, so the compiler checks it:

```csharp
[Entry(nameof(Test))]
partial class Build
{
    Step Test => _ => _
        .Executes(() => { });
}
```

A step of a module that the class uses works too. Name it with `nameof(DotNetSteps.Test)` or with its full name, such as `"DotNet.Test"`. baun reports a compiler error if the name doesn't belong to a step.

## Constructors

### EntryAttribute(string)

```csharp
public EntryAttribute(string step)
```

Names the step that runs when no step is named on the command line.

Put it on the build class and name the step with `nameof`, so the compiler checks it:

```csharp
[Entry(nameof(Test))]
partial class Build
{
    Step Test => _ => _
        .Executes(() => { });
}
```

A step of a module that the class uses works too. Name it with `nameof(DotNetSteps.Test)` or with its full name, such as `"DotNet.Test"`. baun reports a compiler error if the name doesn't belong to a step.

Parameters:

- `step`: The name of the entry step, for example `nameof(Test)`.

## Properties

### StepName

```csharp
public string StepName { get; }
```

Gets the name of the entry step.
