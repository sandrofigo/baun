using Baun.Logging;

namespace Baun;

/// <summary>
/// The configuration of a build, which <see cref="IConfigureBuild.Configure"/> changes.
/// </summary>
/// <remarks>
/// Each hook can be added more than once. Hooks run in the order they are added, after the hook interface of the same
/// name when the build implements it, and fail the same way (see <see cref="IOnStepStarted"/> and the other hook
/// interfaces).
/// </remarks>
public sealed class BuildConfiguration
{
    private readonly List<object> hooks = [];

    internal LoggingConfiguration LoggingConfiguration { get; } = new();

    /// <summary>
    /// Returns the hooks of type <typeparamref name="THook"/>, in the order they were added.
    /// </summary>
    internal IEnumerable<THook> GetHooks<THook>() => hooks.OfType<THook>();

    /// <summary>
    /// Configures how the build writes log messages and step headings.
    /// </summary>
    /// <param name="configure">Changes the logging configuration.</param>
    /// <returns>This configuration, to chain further calls.</returns>
    public BuildConfiguration Logging(Action<LoggingConfiguration> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);

        configure(LoggingConfiguration);
        return this;
    }

    /// <summary>
    /// Adds code to run when a build is created, like <see cref="IOnBuildCreated"/>.
    /// </summary>
    /// <param name="hook">The code to run.</param>
    /// <returns>This configuration, to chain further calls.</returns>
    public BuildConfiguration OnBuildCreated(Func<Task> hook) => Add(hook, run => new BuildCreatedHook(run));

    /// <inheritdoc cref="OnBuildCreated(Func{Task})"/>
    public BuildConfiguration OnBuildCreated(Action hook) => OnBuildCreated(Wrap(hook));

    /// <summary>
    /// Adds code to run when a build is initialized, like <see cref="IOnBuildInitialized"/>.
    /// </summary>
    /// <param name="hook">The code to run.</param>
    /// <returns>This configuration, to chain further calls.</returns>
    public BuildConfiguration OnBuildInitialized(Func<Task> hook) => Add(hook, run => new BuildInitializedHook(run));

    /// <inheritdoc cref="OnBuildInitialized(Func{Task})"/>
    public BuildConfiguration OnBuildInitialized(Action hook) => OnBuildInitialized(Wrap(hook));

    /// <summary>
    /// Adds code to run when a step starts, like <see cref="IOnStepStarted"/>.
    /// </summary>
    /// <param name="hook">The code to run, with the name of the step.</param>
    /// <returns>This configuration, to chain further calls.</returns>
    public BuildConfiguration OnStepStarted(Func<string, Task> hook) => Add(hook, run => new StepStartedHook(run));

    /// <inheritdoc cref="OnStepStarted(Func{string, Task})"/>
    public BuildConfiguration OnStepStarted(Action<string> hook) => OnStepStarted(Wrap(hook));

    /// <summary>
    /// Adds code to run when a step succeeds, like <see cref="IOnStepSucceeded"/>.
    /// </summary>
    /// <param name="hook">The code to run, with the name of the step.</param>
    /// <returns>This configuration, to chain further calls.</returns>
    public BuildConfiguration OnStepSucceeded(Func<string, Task> hook) => Add(hook, run => new StepSucceededHook(run));

    /// <inheritdoc cref="OnStepSucceeded(Func{string, Task})"/>
    public BuildConfiguration OnStepSucceeded(Action<string> hook) => OnStepSucceeded(Wrap(hook));

    /// <summary>
    /// Adds code to run when a step fails, like <see cref="IOnStepFailed"/>.
    /// </summary>
    /// <param name="hook">The code to run, with the name of the step and the exception it threw.</param>
    /// <returns>This configuration, to chain further calls.</returns>
    public BuildConfiguration OnStepFailed(Func<string, Exception, Task> hook) => Add(hook, run => new StepFailedHook(run));

    /// <inheritdoc cref="OnStepFailed(Func{string, Exception, Task})"/>
    public BuildConfiguration OnStepFailed(Action<string, Exception> hook)
    {
        ArgumentNullException.ThrowIfNull(hook);

        return OnStepFailed((step, exception) =>
        {
            hook(step, exception);
            return Task.CompletedTask;
        });
    }

    /// <summary>
    /// Adds code to run when a step completes, like <see cref="IOnStepCompleted"/>.
    /// </summary>
    /// <param name="hook">The code to run, with the name of the step.</param>
    /// <returns>This configuration, to chain further calls.</returns>
    public BuildConfiguration OnStepCompleted(Func<string, Task> hook) => Add(hook, run => new StepCompletedHook(run));

    /// <inheritdoc cref="OnStepCompleted(Func{string, Task})"/>
    public BuildConfiguration OnStepCompleted(Action<string> hook) => OnStepCompleted(Wrap(hook));

    /// <summary>
    /// Adds code to run when a build succeeds, like <see cref="IOnBuildSucceeded"/>.
    /// </summary>
    /// <param name="hook">The code to run.</param>
    /// <returns>This configuration, to chain further calls.</returns>
    public BuildConfiguration OnBuildSucceeded(Func<Task> hook) => Add(hook, run => new BuildSucceededHook(run));

    /// <inheritdoc cref="OnBuildSucceeded(Func{Task})"/>
    public BuildConfiguration OnBuildSucceeded(Action hook) => OnBuildSucceeded(Wrap(hook));

    /// <summary>
    /// Adds code to run when a build fails, like <see cref="IOnBuildFailed"/>.
    /// </summary>
    /// <param name="hook">The code to run.</param>
    /// <returns>This configuration, to chain further calls.</returns>
    public BuildConfiguration OnBuildFailed(Func<Task> hook) => Add(hook, run => new BuildFailedHook(run));

    /// <inheritdoc cref="OnBuildFailed(Func{Task})"/>
    public BuildConfiguration OnBuildFailed(Action hook) => OnBuildFailed(Wrap(hook));

    /// <summary>
    /// Adds code to run when a build completes, like <see cref="IOnBuildCompleted"/>.
    /// </summary>
    /// <param name="hook">The code to run.</param>
    /// <returns>This configuration, to chain further calls.</returns>
    public BuildConfiguration OnBuildCompleted(Func<Task> hook) => Add(hook, run => new BuildCompletedHook(run));

    /// <inheritdoc cref="OnBuildCompleted(Func{Task})"/>
    public BuildConfiguration OnBuildCompleted(Action hook) => OnBuildCompleted(Wrap(hook));

    private BuildConfiguration Add<THook>(THook hook, Func<THook, object> create)
        where THook : Delegate
    {
        ArgumentNullException.ThrowIfNull(hook);

        hooks.Add(create(hook));
        return this;
    }

    private static Func<Task> Wrap(Action hook)
    {
        ArgumentNullException.ThrowIfNull(hook);

        return () =>
        {
            hook();
            return Task.CompletedTask;
        };
    }

    private static Func<string, Task> Wrap(Action<string> hook)
    {
        ArgumentNullException.ThrowIfNull(hook);

        return step =>
        {
            hook(step);
            return Task.CompletedTask;
        };
    }

    private sealed class BuildCreatedHook(Func<Task> run) : IOnBuildCreated
    {
        public Task OnBuildCreatedAsync() => run();
    }

    private sealed class BuildInitializedHook(Func<Task> run) : IOnBuildInitialized
    {
        public Task OnBuildInitializedAsync() => run();
    }

    private sealed class StepStartedHook(Func<string, Task> run) : IOnStepStarted
    {
        public Task OnStepStartedAsync(string step) => run(step);
    }

    private sealed class StepSucceededHook(Func<string, Task> run) : IOnStepSucceeded
    {
        public Task OnStepSucceededAsync(string step) => run(step);
    }

    private sealed class StepFailedHook(Func<string, Exception, Task> run) : IOnStepFailed
    {
        public Task OnStepFailedAsync(string step, Exception exception) => run(step, exception);
    }

    private sealed class StepCompletedHook(Func<string, Task> run) : IOnStepCompleted
    {
        public Task OnStepCompletedAsync(string step) => run(step);
    }

    private sealed class BuildSucceededHook(Func<Task> run) : IOnBuildSucceeded
    {
        public Task OnBuildSucceededAsync() => run();
    }

    private sealed class BuildFailedHook(Func<Task> run) : IOnBuildFailed
    {
        public Task OnBuildFailedAsync() => run();
    }

    private sealed class BuildCompletedHook(Func<Task> run) : IOnBuildCompleted
    {
        public Task OnBuildCompletedAsync() => run();
    }
}
