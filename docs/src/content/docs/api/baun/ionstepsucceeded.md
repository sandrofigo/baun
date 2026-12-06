---
title: "IOnStepSucceeded"
description: "Runs code when a step succeeds."
editUrl: false
---

Namespace: `Baun`

```csharp
public interface IOnStepSucceeded
```

Runs code when a step succeeds. Implement it on the build class.

## Methods

### OnStepSucceededAsync

```csharp
Task OnStepSucceededAsync(string step)
```

Runs after each step that succeeds.

If it throws, the step fails.

Parameters:

- `step`: The name of the step.
