---
title: "IOnBuildFailed"
description: "Runs code when a build fails."
editUrl: false
---

Namespace: `Baun`

```csharp
public interface IOnBuildFailed
```

Runs code when a build fails. Implement it on the build class.

## Methods

### OnBuildFailedAsync

```csharp
Task OnBuildFailedAsync()
```

Runs after the last step when a step failed, or after [`IOnBuildInitialized`](../../baun/ionbuildinitialized/) throws, before the summary.
