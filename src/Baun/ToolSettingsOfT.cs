using static Baun.ToolInvocation;

namespace Baun;

/// <summary>
/// The base class of the settings of a tool's commands, such as <c>DotNetPackSettings</c>. Methods that start with
/// <c>With</c> are Baun's, such as <see cref="WithArguments(string[])"/> and <see cref="WithAllowFailure"/>; every other
/// method of a derived class adds an argument of the tool, so it can be named after any verb or option.
/// </summary>
/// <remarks>
/// Settings are immutable: each method returns a copy, so one settings object can serve as the base of others. The
/// arguments are added in the order of the calls, typed methods and <see cref="WithArguments(string[])"/> alike.
/// <see cref="ToString"/> returns the command as it's logged, with secrets as <c>***</c>. To add typed settings for a
/// tool, derive from this class with the derived class as <typeparamref name="TSelf"/>, and add methods that return
/// <c>WithArguments(...)</c>.
/// </remarks>
/// <typeparam name="TSelf">The derived settings, which the methods return.</typeparam>
public abstract class ToolSettings<TSelf>
    where TSelf : ToolSettings<TSelf>
{
    private ToolInvocation invocation;

    /// <summary>
    /// Creates settings that run <paramref name="fileName"/> with <paramref name="arguments"/>.
    /// </summary>
    /// <param name="fileName">The tool to run, such as <c>dotnet</c>. It's searched in the <c>PATH</c>.</param>
    /// <param name="arguments">The first arguments, such as the command of the tool.</param>
    protected ToolSettings(string fileName, params string[] arguments)
    {
        invocation = Create(fileName, arguments);
    }

    internal ToolInvocation Invocation => invocation;

    /// <summary>
    /// Returns settings with <paramref name="arguments"/> added, such as options without a method of their own.
    /// </summary>
    /// <param name="arguments">The arguments. An argument with spaces doesn't need quotes.</param>
    public TSelf WithArguments(params string[] arguments) => WithArguments((IEnumerable<string>)arguments);

    /// <inheritdoc cref="WithArguments(string[])"/>
    public TSelf WithArguments(IEnumerable<string> arguments) =>
        With(invocation with { Arguments = invocation.Arguments.AddRange(ToArguments(arguments, isSecret: false)) });

    /// <summary>
    /// Returns settings with the secret <paramref name="value"/>, such as an API key, added as an argument. The value is
    /// passed to the tool unchanged, but logged as <c>***</c>, including in the tool's output.
    /// </summary>
    /// <param name="value">The secret.</param>
    public TSelf WithSecret(string value)
    {
        ArgumentException.ThrowIfNullOrEmpty(value);

        return With(invocation with { Arguments = invocation.Arguments.Add(new ToolArgument(value, IsSecret: true)) });
    }

    /// <summary>
    /// Returns settings that run the tool in <paramref name="directory"/>.
    /// </summary>
    /// <param name="directory">The directory to run the tool in, or <see langword="null"/> for the current one.</param>
    public TSelf WithWorkingDirectory(AbsolutePath? directory) => With(invocation with { WorkingDirectory = directory });

    /// <summary>
    /// Returns settings that set the environment variable <paramref name="name"/> for the tool, on top of the variables
    /// it inherits. Setting a variable again replaces its value.
    /// </summary>
    /// <param name="name">The name of the variable.</param>
    /// <param name="value">The value, or <see langword="null"/> to remove a variable the tool would inherit.</param>
    public TSelf WithEnvironmentVariable(string name, string? value)
    {
        ThrowIfInvalidEnvironmentVariableName(name);

        return WithEnvironmentVariable(name, new ToolEnvironmentVariable(value, IsSecret: false));
    }

    /// <summary>
    /// Returns settings that set the environment variable <paramref name="name"/> for the tool to the secret
    /// <paramref name="value"/>, such as an API key. The value is passed to the tool unchanged, but logged as
    /// <c>***</c> in the tool's output. Setting a variable again replaces its value.
    /// </summary>
    /// <param name="name">The name of the variable.</param>
    /// <param name="value">The secret.</param>
    public TSelf WithSecretEnvironmentVariable(string name, string value)
    {
        ThrowIfInvalidEnvironmentVariableName(name);
        ArgumentException.ThrowIfNullOrEmpty(value);

        return WithEnvironmentVariable(name, new ToolEnvironmentVariable(value, IsSecret: true));
    }

    /// <summary>
    /// Returns settings that write the output of the tool with <paramref name="logger"/> instead of the tool's logger.
    /// </summary>
    /// <param name="logger">The logger that picks the level of each line the tool writes.</param>
    public TSelf WithLogger(ToolLogger logger)
    {
        ArgumentNullException.ThrowIfNull(logger);

        return With(invocation with { Logger = logger });
    }

    /// <summary>
    /// Returns settings that return the result when the tool exits with a code other than 0, instead of throwing a
    /// <see cref="ToolException"/>. Use it for tools whose exit code is an answer, such as <c>git diff --quiet</c>,
    /// which exits with 1 when there are unstaged changes.
    /// </summary>
    public TSelf WithAllowFailure() => With(invocation with { AllowFailure = true });

    /// <summary>
    /// Returns the command as it's logged, with secrets as <c>***</c> and arguments with spaces in quotes.
    /// </summary>
    public override string ToString() => invocation.ToString();

    private static void ThrowIfInvalidEnvironmentVariableName(string name)
    {
        ArgumentException.ThrowIfNullOrEmpty(name);

        if (name.Contains('='))
        {
            throw new ArgumentException($"The name of an environment variable can't contain '=', but was {name}.", nameof(name));
        }
    }

    private TSelf WithEnvironmentVariable(string name, ToolEnvironmentVariable variable) =>
        With(invocation with { Environment = invocation.Environment.SetItem(name, variable) });

    private TSelf With(ToolInvocation changed)
    {
        var copy = (ToolSettings<TSelf>)MemberwiseClone();
        copy.invocation = changed;

        return (TSelf)copy;
    }
}
