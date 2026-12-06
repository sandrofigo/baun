---
title: "IOnBuildCompleted"
description: "Runs code when a build completes."
editUrl: false
---

Namespace: `Baun`

```csharp
public interface IOnBuildCompleted
```

Runs code when a build completes. Implement it on the build class.

## Methods

### OnBuildCompletedAsync

```csharp
Task OnBuildCompletedAsync()
```

Runs after [`IOnBuildSucceeded`](../../baun/ionbuildsucceeded/) or [`IOnBuildFailed`](../../baun/ionbuildfailed/), before the summary. Like them, it only runs when the build got as far as [`IOnBuildInitialized`](../../baun/ionbuildinitialized/).
