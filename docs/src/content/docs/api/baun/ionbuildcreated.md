---
title: "IOnBuildCreated"
description: "Runs code when a build is created."
editUrl: false
---

Namespace: `Baun`

```csharp
public interface IOnBuildCreated
```

Runs code when a build is created. Implement it on the build class.

## Methods

### OnBuildCreatedAsync

```csharp
Task OnBuildCreatedAsync()
```

Runs at the start of a run, before baun reads the arguments and sets the parameters.

If it throws, the build fails without running any step.
