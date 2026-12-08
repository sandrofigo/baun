---
title: "CIProvider"
description: "Information about the CI provider the build runs on, read from the environment variables each CI provider sets."
editUrl: false
---

Namespace: `Baun.CI`

```csharp
public static class CIProvider
```

Information about the CI provider the build runs on, read from the environment variables each CI provider sets.

Each property reads the environment variables when it's used, so setting a variable yourself, for example to try a CI run locally, works too.

## Properties

### Current

```csharp
public static CIProviderType Current { get; }
```

Gets the supported CI provider the build runs on, or [`CIProviderType.None`](../../baun-ci/ciprovidertype/) outside CI or on a CI provider that baun doesn't support.

### IsRunning

```csharp
public static bool IsRunning { get; }
```

Gets whether the build runs on a CI provider. That's the case when [`Current`](#current) isn't [`CIProviderType.None`](../../baun-ci/ciprovidertype/), or when the variable `CI` is `true`, which most other CI providers set.
