---
title: "CIProviderType"
description: "A CI provider that baun detects, for example to write log groups."
editUrl: false
---

Namespace: `Baun.CI`

```csharp
public enum CIProviderType
```

A CI provider that baun detects, for example to write log groups. [`CIProvider.Current`](../../baun-ci/ciprovider/#current) returns the one the build runs on.

## Values

- `None`: No supported CI provider, such as a local run.
- `GitHubActions`: GitHub Actions: [`GitHubActions.IsRunning`](../../baun-ci-github/githubactions/#isrunning).
- `AzurePipelines`: Azure Pipelines: [`AzurePipelines.IsRunning`](../../baun-ci-azuredevops/azurepipelines/#isrunning).
- `GitLab`: GitLab CI/CD: [`GitLabCI.IsRunning`](../../baun-ci-gitlab/gitlabci/#isrunning).
- `TeamCity`: TeamCity: [`TeamCityBuild.IsRunning`](../../baun-ci-teamcity/teamcitybuild/#isrunning).
