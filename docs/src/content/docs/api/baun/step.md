---
title: "Step"
description: "Defines a step of a build."
editUrl: false
---

Namespace: `Baun`

```csharp
public delegate StepBuilder Step(StepBuilder step);
```

Defines a step of a build.

A step is a property of type `Step` on a build class. The property's name is the step's name. The returned lambda receives a [`StepBuilder`](../../baun/stepbuilder/) and configures the step on it:

```csharp
Step Compile => _ => _
    .DependsOn(Clean)
    .Executes(() => { });
```

Parameters:

- `step`: The builder that configures the step.

Returns: The configured builder.
