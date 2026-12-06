---
title: "LogLevel"
description: "The level of a log message, from the most detailed to the most severe."
editUrl: false
---

Namespace: `Baun.Logging`

```csharp
public enum LogLevel
```

The level of a log message, from the most detailed to the most severe.

## Values

- `Verbose`: Tracing details that are rarely needed.
- `Debug`: Details that help to find out why something happened.
- `Information`: What the build is doing. Builds write these by default.
- `Warning`: Something unexpected that doesn't stop the build.
- `Error`: Something that failed.
- `Fatal`: A failure that the build can't recover from.
