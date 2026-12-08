using static Baun.EnvironmentVariables;

namespace Baun.CI.GitHub;

/// <summary>
/// The type of the ref a GitHub Actions workflow runs for.
/// </summary>
public enum GitHubRefType
{
    /// <summary>
    /// A branch, such as <c>main</c>.
    /// </summary>
    Branch,

    /// <summary>
    /// A tag, such as <c>v1.2.3</c>.
    /// </summary>
    Tag,
}

/// <summary>
/// Information about the GitHub Actions workflow run the build runs in, read from the
/// <see href="https://docs.github.com/en/actions/reference/variables-reference#default-environment-variables">default environment variables</see>
/// that GitHub Actions sets.
/// </summary>
/// <remarks>
/// Each property reads its environment variable when it's used, so setting the variable yourself, for example to try a
/// release build locally, works too. A property is <see langword="null"/> when its variable isn't set or is empty, such
/// as outside GitHub Actions.
/// </remarks>
public static class GitHubActions
{
    /// <summary>
    /// Gets whether the build runs in GitHub Actions: <c>GITHUB_ACTIONS</c> is <c>true</c>.
    /// </summary>
    public static bool IsRunning => IsTrue("GITHUB_ACTIONS");

    /// <summary>
    /// Gets the full ref the workflow runs for, such as <c>refs/heads/main</c> or <c>refs/tags/v1.2.3</c>, from <c>GITHUB_REF</c>.
    /// </summary>
    public static string? Ref => Get("GITHUB_REF");

    /// <summary>
    /// Gets the short name of the ref the workflow runs for, such as <c>main</c> or <c>v1.2.3</c>, from <c>GITHUB_REF_NAME</c>.
    /// For a pull request that isn't merged, it's <c>&lt;pr_number&gt;/merge</c>.
    /// </summary>
    public static string? RefName => Get("GITHUB_REF_NAME");

    /// <summary>
    /// Gets whether branch protections or rulesets are configured for the ref the workflow runs for: <c>GITHUB_REF_PROTECTED</c> is <c>true</c>.
    /// </summary>
    public static bool IsRefProtected => IsTrue("GITHUB_REF_PROTECTED");

    /// <summary>
    /// Gets the type of the ref the workflow runs for, from <c>GITHUB_REF_TYPE</c>, or <see langword="null"/> if it's
    /// not set or not <c>branch</c> or <c>tag</c>.
    /// </summary>
    public static GitHubRefType? RefType => Get("GITHUB_REF_TYPE")?.ToLowerInvariant() switch
    {
        "branch" => GitHubRefType.Branch,
        "tag" => GitHubRefType.Tag,
        _ => null,
    };

    /// <summary>
    /// Gets whether the workflow runs for a branch.
    /// </summary>
    public static bool IsBranch => RefType == GitHubRefType.Branch;

    /// <summary>
    /// Gets whether the workflow runs for a tag.
    /// </summary>
    public static bool IsTag => RefType == GitHubRefType.Tag;

    /// <summary>
    /// Gets the tag the workflow runs for, such as <c>v1.2.3</c>, or <see langword="null"/> if it doesn't run for a tag.
    /// </summary>
    public static string? Tag => IsTag ? RefName : null;

    /// <summary>
    /// Gets the branch of the pull request the workflow runs for, from <c>GITHUB_HEAD_REF</c>. Only set for pull request events.
    /// </summary>
    public static string? HeadRef => Get("GITHUB_HEAD_REF");

    /// <summary>
    /// Gets the target branch of the pull request the workflow runs for, from <c>GITHUB_BASE_REF</c>. Only set for pull
    /// request events.
    /// </summary>
    public static string? BaseRef => Get("GITHUB_BASE_REF");

    /// <summary>
    /// Gets the commit SHA that triggered the workflow, from <c>GITHUB_SHA</c>.
    /// </summary>
    public static string? Sha => Get("GITHUB_SHA");

    /// <summary>
    /// Gets the repository, such as <c>octocat/Hello-World</c>, from <c>GITHUB_REPOSITORY</c>, or <see langword="null"/>
    /// if it's not set or not in the form <c>owner/name</c>.
    /// </summary>
    public static GitHubRepository? Repository => GitHubRepository.TryParse(Get("GITHUB_REPOSITORY"), out GitHubRepository? repository) ? repository : null;

    /// <summary>
    /// Gets the ID of the repository, from <c>GITHUB_REPOSITORY_ID</c>.
    /// </summary>
    public static long? RepositoryId => GetNumber("GITHUB_REPOSITORY_ID");

    /// <summary>
    /// Gets the owner of the repository, such as <c>octocat</c>, from <c>GITHUB_REPOSITORY_OWNER</c>.
    /// </summary>
    public static string? RepositoryOwner => Get("GITHUB_REPOSITORY_OWNER");

    /// <summary>
    /// Gets the account ID of the owner of the repository, from <c>GITHUB_REPOSITORY_OWNER_ID</c>.
    /// </summary>
    public static long? RepositoryOwnerId => GetNumber("GITHUB_REPOSITORY_OWNER_ID");

    /// <summary>
    /// Gets the name of the event that triggered the workflow, such as <c>push</c> or <c>workflow_dispatch</c>, from <c>GITHUB_EVENT_NAME</c>.
    /// </summary>
    public static string? EventName => Get("GITHUB_EVENT_NAME");

    /// <summary>
    /// Gets the path of the file on the runner with the full webhook payload of the event, from <c>GITHUB_EVENT_PATH</c>.
    /// </summary>
    public static AbsolutePath? EventPath => GetPath("GITHUB_EVENT_PATH");

    /// <summary>
    /// Gets the name of the workflow, from <c>GITHUB_WORKFLOW</c>. If the workflow file doesn't name the workflow, it's
    /// the path of the workflow file in the repository.
    /// </summary>
    public static string? Workflow => Get("GITHUB_WORKFLOW");

    /// <summary>
    /// Gets the ref path of the workflow, such as <c>octocat/hello-world/.github/workflows/my-workflow.yml@refs/heads/my_branch</c>,
    /// from <c>GITHUB_WORKFLOW_REF</c>.
    /// </summary>
    public static string? WorkflowRef => Get("GITHUB_WORKFLOW_REF");

    /// <summary>
    /// Gets the commit SHA of the workflow file, from <c>GITHUB_WORKFLOW_SHA</c>.
    /// </summary>
    public static string? WorkflowSha => Get("GITHUB_WORKFLOW_SHA");

    /// <summary>
    /// Gets the ID of the current job, from <c>GITHUB_JOB</c>.
    /// </summary>
    public static string? Job => Get("GITHUB_JOB");

    /// <summary>
    /// Gets the name of the person or app that started the workflow, from <c>GITHUB_ACTOR</c>.
    /// </summary>
    public static string? Actor => Get("GITHUB_ACTOR");

    /// <summary>
    /// Gets the account ID of the person or app that started the first run of the workflow, from <c>GITHUB_ACTOR_ID</c>.
    /// </summary>
    public static long? ActorId => GetNumber("GITHUB_ACTOR_ID");

    /// <summary>
    /// Gets the name of the user that started this run, from <c>GITHUB_TRIGGERING_ACTOR</c>. For a re-run, it can differ
    /// from <see cref="Actor"/>.
    /// </summary>
    public static string? TriggeringActor => Get("GITHUB_TRIGGERING_ACTOR");

    /// <summary>
    /// Gets the URL of the GitHub server, such as <c>https://github.com</c>, from <c>GITHUB_SERVER_URL</c>.
    /// </summary>
    public static string? ServerUrl => Get("GITHUB_SERVER_URL");

    /// <summary>
    /// Gets the URL of the REST API, such as <c>https://api.github.com</c>, from <c>GITHUB_API_URL</c>.
    /// </summary>
    public static string? ApiUrl => Get("GITHUB_API_URL");

    /// <summary>
    /// Gets the URL of the GraphQL API, such as <c>https://api.github.com/graphql</c>, from <c>GITHUB_GRAPHQL_URL</c>.
    /// </summary>
    public static string? GraphQLUrl => Get("GITHUB_GRAPHQL_URL");

    /// <summary>
    /// Gets the default working directory of the job on the runner, from <c>GITHUB_WORKSPACE</c>.
    /// </summary>
    public static AbsolutePath? Workspace => GetPath("GITHUB_WORKSPACE");

    /// <summary>
    /// Gets the path of the file on the runner that holds the job summary of the current step, from <c>GITHUB_STEP_SUMMARY</c>.
    /// Markdown appended to it is shown on the summary page of the run.
    /// </summary>
    public static AbsolutePath? StepSummary => GetPath("GITHUB_STEP_SUMMARY");

    /// <summary>
    /// Gets the path of the file on the runner that holds the outputs of the current step, from <c>GITHUB_OUTPUT</c>.
    /// Use <see cref="SetOutput"/> to write to it.
    /// </summary>
    public static AbsolutePath? OutputFile => GetPath("GITHUB_OUTPUT");

    /// <summary>
    /// Gets the path of the file on the runner that sets environment variables for the later steps of the job, from
    /// <c>GITHUB_ENV</c>. Use <see cref="SetEnvironmentVariable"/> to write to it.
    /// </summary>
    public static AbsolutePath? EnvironmentFile => GetPath("GITHUB_ENV");

    /// <summary>
    /// Gets the number of days the logs and artifacts of the run are kept, from <c>GITHUB_RETENTION_DAYS</c>.
    /// </summary>
    public static long? RetentionDays => GetNumber("GITHUB_RETENTION_DAYS");

    /// <summary>
    /// Gets the unique number of the workflow run, from <c>GITHUB_RUN_ID</c>.
    /// </summary>
    public static long? RunId => GetNumber("GITHUB_RUN_ID");

    /// <summary>
    /// Gets the number of the workflow run, counted per workflow from 1, from <c>GITHUB_RUN_NUMBER</c>.
    /// </summary>
    public static long? RunNumber => GetNumber("GITHUB_RUN_NUMBER");

    /// <summary>
    /// Gets the attempt number of the workflow run, which starts at 1 and goes up with each re-run, from
    /// <c>GITHUB_RUN_ATTEMPT</c>.
    /// </summary>
    public static long? RunAttempt => GetNumber("GITHUB_RUN_ATTEMPT");

    /// <summary>
    /// Gets the operating system of the runner: <c>Linux</c>, <c>Windows</c> or <c>macOS</c>, from <c>RUNNER_OS</c>.
    /// </summary>
    public static string? RunnerOs => Get("RUNNER_OS");

    /// <summary>
    /// Gets the architecture of the runner: <c>X86</c>, <c>X64</c>, <c>ARM</c> or <c>ARM64</c>, from <c>RUNNER_ARCH</c>.
    /// </summary>
    public static string? RunnerArch => Get("RUNNER_ARCH");

    /// <summary>
    /// Gets the name of the runner, from <c>RUNNER_NAME</c>. It isn't always unique within a run.
    /// </summary>
    public static string? RunnerName => Get("RUNNER_NAME");

    /// <summary>
    /// Gets whether the runner is <c>github-hosted</c> or <c>self-hosted</c>, from <c>RUNNER_ENVIRONMENT</c>.
    /// </summary>
    public static string? RunnerEnvironment => Get("RUNNER_ENVIRONMENT");

    /// <summary>
    /// Gets the temporary directory of the runner, which is emptied at the beginning and end of each job, from <c>RUNNER_TEMP</c>.
    /// </summary>
    public static AbsolutePath? RunnerTemp => GetPath("RUNNER_TEMP");

    /// <summary>
    /// Gets the directory with the preinstalled tools of GitHub-hosted runners, from <c>RUNNER_TOOL_CACHE</c>.
    /// </summary>
    public static AbsolutePath? RunnerToolCache => GetPath("RUNNER_TOOL_CACHE");

    /// <summary>
    /// Gets whether debug logging is enabled for the run: <c>RUNNER_DEBUG</c> is <c>1</c>.
    /// </summary>
    public static bool IsDebug => Get("RUNNER_DEBUG") == "1";

    /// <summary>
    /// Gets the token for the GitHub API, from <c>GITHUB_TOKEN</c>.
    /// </summary>
    /// <remarks>
    /// GitHub Actions doesn't set this variable by itself. Pass the token of the run to the step that runs the build
    /// with <c>env: GITHUB_TOKEN: ${{ secrets.GITHUB_TOKEN }}</c>.
    /// </remarks>
    public static string? Token => Get("GITHUB_TOKEN");

    /// <summary>
    /// Sets the output <paramref name="name"/> of the current step to <paramref name="value"/>, by appending it to
    /// <see cref="OutputFile"/>. Later steps read it with <c>${{ steps.&lt;id&gt;.outputs.&lt;name&gt; }}</c>.
    /// </summary>
    /// <param name="name">The name of the output.</param>
    /// <param name="value">The value, which can have several lines.</param>
    /// <exception cref="ArgumentException"><paramref name="name"/> is empty or has <c>=</c> or a line break.</exception>
    /// <exception cref="InvalidOperationException"><c>GITHUB_OUTPUT</c> isn't set, such as outside GitHub Actions.</exception>
    public static void SetOutput(string name, string value) => WriteKeyValue(OutputFile, "GITHUB_OUTPUT", name, value);

    /// <summary>
    /// Sets the environment variable <paramref name="name"/> to <paramref name="value"/> for the later steps of the job,
    /// by appending it to <see cref="EnvironmentFile"/>. It doesn't change the environment of the running build.
    /// </summary>
    /// <param name="name">The name of the environment variable.</param>
    /// <param name="value">The value, which can have several lines.</param>
    /// <exception cref="ArgumentException"><paramref name="name"/> is empty or has <c>=</c> or a line break.</exception>
    /// <exception cref="InvalidOperationException"><c>GITHUB_ENV</c> isn't set, such as outside GitHub Actions.</exception>
    public static void SetEnvironmentVariable(string name, string value) => WriteKeyValue(EnvironmentFile, "GITHUB_ENV", name, value);

    /// <summary>
    /// Appends <paramref name="markdown"/> and a line break to <see cref="StepSummary"/>, which is shown on the summary
    /// page of the run.
    /// </summary>
    /// <param name="markdown">The Markdown to append.</param>
    /// <exception cref="InvalidOperationException"><c>GITHUB_STEP_SUMMARY</c> isn't set, such as outside GitHub Actions.</exception>
    public static void AppendStepSummary(string markdown)
    {
        ArgumentNullException.ThrowIfNull(markdown);
        RequireFile(StepSummary, "GITHUB_STEP_SUMMARY").AppendAllText($"{markdown}\n");
    }

    private static void WriteKeyValue(AbsolutePath? file, string variable, string name, string value)
    {
        ArgumentException.ThrowIfNullOrEmpty(name);
        ArgumentNullException.ThrowIfNull(value);

        if (name.AsSpan().IndexOfAny('=', '\n', '\r') >= 0)
        {
            throw new ArgumentException($"The name '{name}' can't have '=' or a line break.", nameof(name));
        }

        AbsolutePath path = RequireFile(file, variable);

        if (value.AsSpan().IndexOfAny('\n', '\r') < 0)
        {
            path.AppendAllText($"{name}={value}\n");
            return;
        }

        string delimiter;
        do
        {
            delimiter = $"ghadelimiter_{Guid.NewGuid():N}";
        }
        while (value.Contains(delimiter, StringComparison.Ordinal));

        path.AppendAllText($"{name}<<{delimiter}\n{value}\n{delimiter}\n");
    }

    private static AbsolutePath RequireFile(AbsolutePath? file, string variable) =>
        file ?? throw new InvalidOperationException($"{variable} isn't set. It's only set in a GitHub Actions workflow run.");
}
