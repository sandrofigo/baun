---
title: "IOnBuildSucceeded"
description: "Runs code when a build succeeds."
editUrl: false
---

Namespace: `Baun`

```csharp
public interface IOnBuildSucceeded
```

Runs code when a build succeeds. Implement it on the build class.

## Methods

### OnBuildSucceededAsync

```csharp
Task OnBuildSucceededAsync()
```

Runs after the last step when every step succeeded, before the summary.

If it throws, the build fails.
