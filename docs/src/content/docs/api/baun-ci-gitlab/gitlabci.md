---
title: "GitLabCI"
description: "Information about the GitLab CI/CD job the build runs in, read from the predefined variables that GitLab CI/CD sets."
editUrl: false
---

Namespace: `Baun.CI.GitLab`

```csharp
public static class GitLabCI
```

Information about the GitLab CI/CD job the build runs in, read from the [predefined variables](https://docs.gitlab.com/ci/variables/predefined_variables/) that GitLab CI/CD sets.

Each property reads its environment variable when it's used, so setting the variable yourself works too.

## Properties

### IsRunning

```csharp
public static bool IsRunning { get; }
```

Gets whether the build runs in GitLab CI/CD: `GITLAB_CI` is `true`.
