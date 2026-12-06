---
title: "TeamCityBuild"
description: "Information about the TeamCity build the build runs in, read from the predefined build parameters that TeamCity sets as environment variables."
editUrl: false
---

Namespace: `Baun.CI.TeamCity`

```csharp
public static class TeamCityBuild
```

Information about the TeamCity build the build runs in, read from the [predefined build parameters](https://www.jetbrains.com/help/teamcity/predefined-build-parameters.html) that TeamCity sets as environment variables.

Each property reads its environment variable when it's used, so setting the variable yourself works too.

## Properties

### IsRunning

```csharp
public static bool IsRunning { get; }
```

Gets whether the build runs in TeamCity: `TEAMCITY_VERSION` is set.
