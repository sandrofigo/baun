---
title: "AzurePipelines"
description: "Information about the Azure Pipelines pipeline run the build runs in, read from the predefined variables that Azure Pipelines sets."
editUrl: false
---

Namespace: `Baun.CI.AzureDevOps`

```csharp
public static class AzurePipelines
```

Information about the Azure Pipelines pipeline run the build runs in, read from the [predefined variables](https://learn.microsoft.com/en-us/azure/devops/pipelines/build/variables) that Azure Pipelines sets.

Each property reads its environment variable when it's used, so setting the variable yourself works too.

## Properties

### IsRunning

```csharp
public static bool IsRunning { get; }
```

Gets whether the build runs in Azure Pipelines: `TF_BUILD` is `True`.
