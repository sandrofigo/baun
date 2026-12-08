---
title: "StepStatus"
description: "How a step of a run ended."
editUrl: false
---

Namespace: `Baun.Logging`

```csharp
public enum StepStatus
```

How a step of a run ended.

## Values

- `Succeeded`: The step ran and succeeded.
- `Failed`: The step ran and failed.
- `Skipped`: The step was skipped with `--skip` or because one of its conditions is false.
- `NotRun`: The step would have run, but didn't because a previous step or hook failed, or the build was canceled.
- `Canceled`: The step ran and stopped because the build was canceled, such as with Ctrl+C.
