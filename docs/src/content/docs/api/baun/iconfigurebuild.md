---
title: "IConfigureBuild"
description: "Configures a build, such as its logging and hooks."
editUrl: false
---

Namespace: `Baun`

```csharp
public interface IConfigureBuild
```

Configures a build, such as its logging and hooks. Implement it on the build class.

Write shared setup as extension methods of [`BaunConfiguration`](../../baun/baunconfiguration/), so builds in other repositories can use it from a package.

## Methods

### Configure

```csharp
void Configure(BaunConfiguration config)
```

Runs at the start of a run, before baun reads the arguments and creates the logger.

If it throws, the build fails without running any step.

Parameters:

- `config`: The configuration to change.
