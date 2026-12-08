---
title: "GitHubActions"
description: "Information about the GitHub Actions workflow run the build runs in, read from the default environment variables that GitHub Actions sets."
editUrl: false
---

Namespace: `Baun.CI.GitHub`

```csharp
public static class GitHubActions
```

Information about the GitHub Actions workflow run the build runs in, read from the [default environment variables](https://docs.github.com/en/actions/reference/variables-reference#default-environment-variables) that GitHub Actions sets.

Each property reads its environment variable when it's used, so setting the variable yourself, for example to try a release build locally, works too. A property is `null` when its variable isn't set or is empty, such as outside GitHub Actions.

## Properties

### Actor

```csharp
public static string? Actor { get; }
```

Gets the name of the person or app that started the workflow, from `GITHUB_ACTOR`.

### ActorId

```csharp
public static long? ActorId { get; }
```

Gets the account ID of the person or app that started the first run of the workflow, from `GITHUB_ACTOR_ID`.

### ApiUrl

```csharp
public static string? ApiUrl { get; }
```

Gets the URL of the REST API, such as `https://api.github.com`, from `GITHUB_API_URL`.

### BaseRef

```csharp
public static string? BaseRef { get; }
```

Gets the target branch of the pull request the workflow runs for, from `GITHUB_BASE_REF`. Only set for pull request events.

### EnvironmentFile

```csharp
public static AbsolutePath? EnvironmentFile { get; }
```

Gets the path of the file on the runner that sets environment variables for the later steps of the job, from `GITHUB_ENV`. Use [`SetEnvironmentVariable`](#setenvironmentvariable) to write to it.

### EventName

```csharp
public static string? EventName { get; }
```

Gets the name of the event that triggered the workflow, such as `push` or `workflow_dispatch`, from `GITHUB_EVENT_NAME`.

### EventPath

```csharp
public static AbsolutePath? EventPath { get; }
```

Gets the path of the file on the runner with the full webhook payload of the event, from `GITHUB_EVENT_PATH`.

### GraphQLUrl

```csharp
public static string? GraphQLUrl { get; }
```

Gets the URL of the GraphQL API, such as `https://api.github.com/graphql`, from `GITHUB_GRAPHQL_URL`.

### HeadRef

```csharp
public static string? HeadRef { get; }
```

Gets the branch of the pull request the workflow runs for, from `GITHUB_HEAD_REF`. Only set for pull request events.

### IsBranch

```csharp
public static bool IsBranch { get; }
```

Gets whether the workflow runs for a branch.

### IsDebug

```csharp
public static bool IsDebug { get; }
```

Gets whether debug logging is enabled for the run: `RUNNER_DEBUG` is `1`.

### IsRefProtected

```csharp
public static bool IsRefProtected { get; }
```

Gets whether branch protections or rulesets are configured for the ref the workflow runs for: `GITHUB_REF_PROTECTED` is `true`.

### IsRunning

```csharp
public static bool IsRunning { get; }
```

Gets whether the build runs in GitHub Actions: `GITHUB_ACTIONS` is `true`.

### IsTag

```csharp
public static bool IsTag { get; }
```

Gets whether the workflow runs for a tag.

### Job

```csharp
public static string? Job { get; }
```

Gets the ID of the current job, from `GITHUB_JOB`.

### OutputFile

```csharp
public static AbsolutePath? OutputFile { get; }
```

Gets the path of the file on the runner that holds the outputs of the current step, from `GITHUB_OUTPUT`. Use [`SetOutput`](#setoutput) to write to it.

### Ref

```csharp
public static string? Ref { get; }
```

Gets the full ref the workflow runs for, such as `refs/heads/main` or `refs/tags/v1.2.3`, from `GITHUB_REF`.

### RefName

```csharp
public static string? RefName { get; }
```

Gets the short name of the ref the workflow runs for, such as `main` or `v1.2.3`, from `GITHUB_REF_NAME`. For a pull request that isn't merged, it's `<pr_number>/merge`.

### RefType

```csharp
public static GitHubRefType? RefType { get; }
```

Gets the type of the ref the workflow runs for, from `GITHUB_REF_TYPE`, or `null` if it's not set or not `branch` or `tag`.

### Repository

```csharp
public static GitHubRepository? Repository { get; }
```

Gets the repository, such as `octocat/Hello-World`, from `GITHUB_REPOSITORY`, or `null` if it's not set or not in the form `owner/name`.

### RepositoryId

```csharp
public static long? RepositoryId { get; }
```

Gets the ID of the repository, from `GITHUB_REPOSITORY_ID`.

### RepositoryOwner

```csharp
public static string? RepositoryOwner { get; }
```

Gets the owner of the repository, such as `octocat`, from `GITHUB_REPOSITORY_OWNER`.

### RepositoryOwnerId

```csharp
public static long? RepositoryOwnerId { get; }
```

Gets the account ID of the owner of the repository, from `GITHUB_REPOSITORY_OWNER_ID`.

### RetentionDays

```csharp
public static long? RetentionDays { get; }
```

Gets the number of days the logs and artifacts of the run are kept, from `GITHUB_RETENTION_DAYS`.

### RunAttempt

```csharp
public static long? RunAttempt { get; }
```

Gets the attempt number of the workflow run, which starts at 1 and goes up with each re-run, from `GITHUB_RUN_ATTEMPT`.

### RunId

```csharp
public static long? RunId { get; }
```

Gets the unique number of the workflow run, from `GITHUB_RUN_ID`.

### RunNumber

```csharp
public static long? RunNumber { get; }
```

Gets the number of the workflow run, counted per workflow from 1, from `GITHUB_RUN_NUMBER`.

### RunnerArch

```csharp
public static string? RunnerArch { get; }
```

Gets the architecture of the runner: `X86`, `X64`, `ARM` or `ARM64`, from `RUNNER_ARCH`.

### RunnerEnvironment

```csharp
public static string? RunnerEnvironment { get; }
```

Gets whether the runner is `github-hosted` or `self-hosted`, from `RUNNER_ENVIRONMENT`.

### RunnerName

```csharp
public static string? RunnerName { get; }
```

Gets the name of the runner, from `RUNNER_NAME`. It isn't always unique within a run.

### RunnerOs

```csharp
public static string? RunnerOs { get; }
```

Gets the operating system of the runner: `Linux`, `Windows` or `macOS`, from `RUNNER_OS`.

### RunnerTemp

```csharp
public static AbsolutePath? RunnerTemp { get; }
```

Gets the temporary directory of the runner, which is emptied at the beginning and end of each job, from `RUNNER_TEMP`.

### RunnerToolCache

```csharp
public static AbsolutePath? RunnerToolCache { get; }
```

Gets the directory with the preinstalled tools of GitHub-hosted runners, from `RUNNER_TOOL_CACHE`.

### ServerUrl

```csharp
public static string? ServerUrl { get; }
```

Gets the URL of the GitHub server, such as `https://github.com`, from `GITHUB_SERVER_URL`.

### Sha

```csharp
public static string? Sha { get; }
```

Gets the commit SHA that triggered the workflow, from `GITHUB_SHA`.

### StepSummary

```csharp
public static AbsolutePath? StepSummary { get; }
```

Gets the path of the file on the runner that holds the job summary of the current step, from `GITHUB_STEP_SUMMARY`. Markdown appended to it is shown on the summary page of the run.

### Tag

```csharp
public static string? Tag { get; }
```

Gets the tag the workflow runs for, such as `v1.2.3`, or `null` if it doesn't run for a tag.

### Token

```csharp
public static string? Token { get; }
```

Gets the token for the GitHub API, from `GITHUB_TOKEN`.

GitHub Actions doesn't set this variable by itself. Pass the token of the run to the step that runs the build with `env: GITHUB_TOKEN: ${{ secrets.GITHUB_TOKEN }}`.

### TriggeringActor

```csharp
public static string? TriggeringActor { get; }
```

Gets the name of the user that started this run, from `GITHUB_TRIGGERING_ACTOR`. For a re-run, it can differ from [`Actor`](#actor).

### Workflow

```csharp
public static string? Workflow { get; }
```

Gets the name of the workflow, from `GITHUB_WORKFLOW`. If the workflow file doesn't name the workflow, it's the path of the workflow file in the repository.

### WorkflowRef

```csharp
public static string? WorkflowRef { get; }
```

Gets the ref path of the workflow, such as `octocat/hello-world/.github/workflows/my-workflow.yml@refs/heads/my_branch`, from `GITHUB_WORKFLOW_REF`.

### WorkflowSha

```csharp
public static string? WorkflowSha { get; }
```

Gets the commit SHA of the workflow file, from `GITHUB_WORKFLOW_SHA`.

### Workspace

```csharp
public static AbsolutePath? Workspace { get; }
```

Gets the default working directory of the job on the runner, from `GITHUB_WORKSPACE`.

## Methods

### AppendStepSummary

```csharp
public static void AppendStepSummary(string markdown)
```

Appends `markdown` and a line break to [`StepSummary`](#stepsummary), which is shown on the summary page of the run.

Parameters:

- `markdown`: The Markdown to append.

Exceptions:

- `InvalidOperationException`: `GITHUB_STEP_SUMMARY` isn't set, such as outside GitHub Actions.

### SetEnvironmentVariable

```csharp
public static void SetEnvironmentVariable(string name, string value)
```

Sets the environment variable `name` to `value` for the later steps of the job, by appending it to [`EnvironmentFile`](#environmentfile). It doesn't change the environment of the running build.

Parameters:

- `name`: The name of the environment variable.
- `value`: The value, which can have several lines.

Exceptions:

- `ArgumentException`: `name` is empty or has `=` or a line break.
- `InvalidOperationException`: `GITHUB_ENV` isn't set, such as outside GitHub Actions.

### SetOutput

```csharp
public static void SetOutput(string name, string value)
```

Sets the output `name` of the current step to `value`, by appending it to [`OutputFile`](#outputfile). Later steps read it with `${{ steps.<id>.outputs.<name> }}`.

Parameters:

- `name`: The name of the output.
- `value`: The value, which can have several lines.

Exceptions:

- `ArgumentException`: `name` is empty or has `=` or a line break.
- `InvalidOperationException`: `GITHUB_OUTPUT` isn't set, such as outside GitHub Actions.
