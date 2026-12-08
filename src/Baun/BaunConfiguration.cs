using Baun.Logging;

namespace Baun;

/// <summary>
/// The configuration of a build, which <see cref="IConfigureBuild.Configure"/> changes.
/// </summary>
/// <remarks>
/// Each hook can be added more than once, and the added hooks run in the order they were added. If the build implements
/// the hook interface of the same name, such as <see cref="IOnStepStarted"/>, they run after it. They fail the same way
/// as that interface.
/// </remarks>
public sealed class BaunConfiguration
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
    public BaunConfiguration Logging(Action<LoggingConfiguration> configure)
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
    public BaunConfiguration OnBuildCreated(Func<Task> hook) => Add(hook, run => new BuildCreatedHook(run));

    /// <inheritdoc cref="OnBuildCreated(Func{Task})"/>
    public BaunConfiguration OnBuildCreated(Action hook) => OnBuildCreated(Wrap(hook));

    /// <summary>
    /// Adds code to run when a build is initialized, like <see cref="IOnBuildInitialized"/>.
    /// </summary>
    /// <param name="hook">The code to run.</param>
    /// <returns>This configuration, to chain further calls.</returns>
    public BaunConfiguration OnBuildInitialized(Func<Task> hook) => Add(hook, run => new BuildInitializedHook(run));

    /// <inheritdoc cref="OnBuildInitialized(Func{Task})"/>
    public BaunConfiguration OnBuildInitialized(Action hook) => OnBuildInitialized(Wrap(hook));

    /// <summary>
    /// Adds code to run when a step starts, like <see cref="IOnStepStarted"/>.
    /// </summary>
    /// <param name="hook">The code to run, with the name of the step.</param>
    /// <returns>This configuration, to chain further calls.</returns>
    public BaunConfiguration OnStepStarted(Func<string, Task> hook) => Add(hook, run => new StepStartedHook(run));

    /// <inheritdoc cref="OnStepStarted(Func{string, Task})"/>
    public BaunConfiguration OnStepStarted(Action<string> hook) => OnStepStarted(Wrap(hook));

    /// <summary>
    /// Adds code to run when a step succeeds, like <see cref="IOnStepSucceeded"/>.
    /// </summary>
    /// <param name="hook">The code to run, with the name of the step.</param>
    /// <returns>This configuration, to chain further calls.</returns>
    public BaunConfiguration OnStepSucceeded(Func<string, Task> hook) => Add(hook, run => new StepSucceededHook(run));

    /// <inheritdoc cref="OnStepSucceeded(Func{string, Task})"/>
    public BaunConfiguration OnStepSucceeded(Action<string> hook) => OnStepSucceeded(Wrap(hook));

    /// <summary>
    /// Adds code to run when a step fails, like <see cref="IOnStepFailed"/>.
    /// </summary>
    /// <param name="hook">The code to run, with the name of the step and the exception it threw.</param>
    /// <returns>This configuration, to chain further calls.</returns>
    public BaunConfiguration OnStepFailed(Func<string, Exception, Task> hook) => Add(hook, run => new StepFailedHook(run));

    /// <inheritdoc cref="OnStepFailed(Func{string, Exception, Task})"/>
    public BaunConfiguration OnStepFailed(Action<string, Exception> hook)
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
    public BaunConfiguration OnStepCompleted(Func<string, Task> hook) => Add(hook, run => new StepCompletedHook(run));

    /// <inheritdoc cref="OnStepCompleted(Func{string, Task})"/>
    public BaunConfiguration OnStepCompleted(Action<string> hook) => OnStepCompleted(Wrap(hook));

    /// <summary>
    /// Adds code to run when a build succeeds, like <see cref="IOnBuildSucceeded"/>.
    /// </summary>
    /// <param name="hook">The code to run.</param>
    /// <returns>This configuration, to chain further calls.</returns>
    public BaunConfiguration OnBuildSucceeded(Func<Task> hook) => Add(hook, run => new BuildSucceededHook(run));

    /// <inheritdoc cref="OnBuildSucceeded(Func{Task})"/>
    public BaunConfiguration OnBuildSucceeded(Action hook) => OnBuildSucceeded(Wrap(hook));

    /// <summary>
    /// Adds code to run when a build fails, like <see cref="IOnBuildFailed"/>.
    /// </summary>
    /// <param name="hook">The code to run.</param>
    /// <returns>This configuration, to chain further calls.</returns>
    public BaunConfiguration OnBuildFailed(Func<Task> hook) => Add(hook, run => new BuildFailedHook(run));

    /// <inheritdoc cref="OnBuildFailed(Func{Task})"/>
    public BaunConfiguration OnBuildFailed(Action hook) => OnBuildFailed(Wrap(hook));

    /// <summary>
    /// Adds code to run when a build completes, like <see cref="IOnBuildCompleted"/>.
    /// </summary>
    /// <param name="hook">The code to run.</param>
    /// <returns>This configuration, to chain further calls.</returns>
    public BaunConfiguration OnBuildCompleted(Func<Task> hook) => Add(hook, run => new BuildCompletedHook(run));

    /// <inheritdoc cref="OnBuildCompleted(Func{Task})"/>
    public BaunConfiguration OnBuildCompleted(Action hook) => OnBuildCompleted(Wrap(hook));

    private BaunConfiguration Add<THook>(THook hook, Func<THook, object> create)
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
