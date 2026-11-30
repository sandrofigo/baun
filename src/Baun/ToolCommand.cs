using System.Collections.Immutable;
using System.ComponentModel;
using System.Diagnostics;
using Baun.Logging;

namespace Baun;

/// <summary>
/// A command-line tool with its arguments, which <see cref="Tool.Command"/> creates.
/// </summary>
/// <remarks>
/// A command doesn't change: each method returns a new command, so one can be the base of others.
/// <see cref="ToString"/> returns the command as it's logged, with secrets as <c>***</c>.
/// </remarks>
public sealed class ToolCommand
{
    private const string Mask = "***";

    private readonly ImmutableArray<ToolArgument> arguments;

    private readonly AbsolutePath? workingDirectory;

    private readonly ToolLogger logger;

    private readonly bool allowFailure;

    private readonly ImmutableDictionary<string, ToolEnvironmentVariable> environment;

    internal ToolCommand(string fileName)
        : this(
            fileName,
            [],
            null,
            ToolLogger.Default,
            allowFailure: false,
            // Names of environment variables are case-insensitive on Windows only.
            ImmutableDictionary.Create<string, ToolEnvironmentVariable>(
                OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal))
    {
        ArgumentException.ThrowIfNullOrEmpty(fileName);
    }

    private ToolCommand(
        string fileName,
        ImmutableArray<ToolArgument> arguments,
        AbsolutePath? workingDirectory,
        ToolLogger logger,
        bool allowFailure,
        ImmutableDictionary<string, ToolEnvironmentVariable> environment)
    {
        FileName = fileName;
        this.arguments = arguments;
        this.workingDirectory = workingDirectory;
        this.logger = logger;
        this.allowFailure = allowFailure;
        this.environment = environment;
    }

    /// <summary>
    /// Gets the tool to run, such as <c>dotnet</c>.
    /// </summary>
    public string FileName { get; }

    /// <summary>
    /// Returns a command with <paramref name="arguments"/> added.
    /// </summary>
    /// <param name="arguments">The arguments, each passed as it is, so an argument with spaces doesn't need quotes.</param>
    public ToolCommand Arguments(params string[] arguments) => Arguments((IEnumerable<string>)arguments);

    /// <summary>
    /// Returns a command with <paramref name="arguments"/> added.
    /// </summary>
    /// <param name="arguments">The arguments, each passed as it is, so an argument with spaces doesn't need quotes.</param>
    public ToolCommand Arguments(IEnumerable<string> arguments)
    {
        ArgumentNullException.ThrowIfNull(arguments);

        var added = new List<ToolArgument>();

        foreach (string argument in arguments)
        {
            ArgumentNullException.ThrowIfNull(argument, nameof(arguments));
            added.Add(new ToolArgument(argument, IsSecret: false));
        }

        return new(FileName, this.arguments.AddRange(added), workingDirectory, logger, allowFailure, environment);
    }

    /// <summary>
    /// Returns a command with the secret <paramref name="value"/>, such as an API key, added as an argument. It's
    /// passed as it is, but logged as <c>***</c>, also in the output of the tool.
    /// </summary>
    /// <param name="value">The secret.</param>
    public ToolCommand Secret(string value)
    {
        ArgumentException.ThrowIfNullOrEmpty(value);

        return new(FileName, arguments.Add(new ToolArgument(value, IsSecret: true)), workingDirectory, logger, allowFailure, environment);
    }

    /// <summary>
    /// Returns a command that runs in <paramref name="directory"/>.
    /// </summary>
    /// <param name="directory">The directory to run the tool in, or <see langword="null"/> for the current one.</param>
    public ToolCommand WorkingDirectory(AbsolutePath? directory) => new(FileName, arguments, directory, logger, allowFailure, environment);

    /// <summary>
    /// Returns a command that writes the output of the tool with <paramref name="logger"/>.
    /// </summary>
    /// <param name="logger">The logger that picks the level of each line the tool writes.</param>
    public ToolCommand Logger(ToolLogger logger)
    {
        ArgumentNullException.ThrowIfNull(logger);

        return new(FileName, arguments, workingDirectory, logger, allowFailure, environment);
    }

    /// <summary>
    /// Returns a command that sets the environment variable <paramref name="name"/> for the tool, on top of the
    /// variables it inherits. Setting a variable again replaces its value.
    /// </summary>
    /// <param name="name">The name of the variable.</param>
    /// <param name="value">The value, or <see langword="null"/> to remove a variable the tool would inherit.</param>
    public ToolCommand EnvironmentVariable(string name, string? value)
    {
        ThrowIfInvalidEnvironmentVariableName(name);

        return WithEnvironmentVariable(name, new ToolEnvironmentVariable(value, IsSecret: false));
    }

    /// <summary>
    /// Returns a command that sets the environment variable <paramref name="name"/> for the tool to the secret
    /// <paramref name="value"/>, such as an API key. It's passed as it is, but logged as <c>***</c> in the output of
    /// the tool. Setting a variable again replaces its value.
    /// </summary>
    /// <param name="name">The name of the variable.</param>
    /// <param name="value">The secret.</param>
    public ToolCommand SecretEnvironmentVariable(string name, string value)
    {
        ThrowIfInvalidEnvironmentVariableName(name);
        ArgumentException.ThrowIfNullOrEmpty(value);

        return WithEnvironmentVariable(name, new ToolEnvironmentVariable(value, IsSecret: true));
    }

    private static void ThrowIfInvalidEnvironmentVariableName(string name)
    {
        ArgumentException.ThrowIfNullOrEmpty(name);

        if (name.Contains('='))
        {
            throw new ArgumentException($"The name of an environment variable can't contain '=', but was {name}.", nameof(name));
        }
    }

    private ToolCommand WithEnvironmentVariable(string name, ToolEnvironmentVariable variable) =>
        new(FileName, arguments, workingDirectory, logger, allowFailure, environment.SetItem(name, variable));

    /// <summary>
    /// Returns a command whose <see cref="RunAsync"/> and <see cref="Run"/> return the result when the tool exits with a code other than 0,
    /// instead of throwing a <see cref="ToolException"/>. Use it for tools whose exit code is an answer, such as
    /// <c>git diff --quiet</c>, which exits with 1 when there are unstaged changes.
    /// </summary>
    public ToolCommand AllowFailure() => new(FileName, arguments, workingDirectory, logger, allowFailure: true, environment);

    /// <summary>
    /// Runs the tool, and throws if it fails, unless the command was created with <see cref="AllowFailure"/>. Like
    /// <see cref="RunAsync"/>, but waits for the tool to exit.
    /// </summary>
    /// <param name="cancellationToken">Stops the tool, with the processes it started, when it's canceled.</param>
    /// <returns>What the tool wrote, as it wrote it, so including secrets, with its exit code.</returns>
    /// <exception cref="ToolException">
    /// The tool exited with a code other than 0, and the command wasn't created with <see cref="AllowFailure"/>.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// The tool couldn't be started, for example because it isn't installed or the working directory doesn't exist.
    /// </exception>
    public ToolResult Run(CancellationToken cancellationToken = default) => RunAsync(cancellationToken).GetAwaiter().GetResult();

    /// <summary>
    /// Runs the tool, and throws if it fails, unless the command was created with <see cref="AllowFailure"/>.
    /// </summary>
    /// <param name="cancellationToken">Stops the tool, with the processes it started, when it's canceled.</param>
    /// <returns>What the tool wrote, as it wrote it, so including secrets, with its exit code.</returns>
    /// <exception cref="ToolException">
    /// The tool exited with a code other than 0, and the command wasn't created with <see cref="AllowFailure"/>.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// The tool couldn't be started, for example because it isn't installed or the working directory doesn't exist.
    /// </exception>
    public async Task<ToolResult> RunAsync(CancellationToken cancellationToken = default)
    {
        if (workingDirectory is not null && !workingDirectory.DirectoryExists)
        {
            throw new InvalidOperationException($"Couldn't start {FileName}, because the working directory {workingDirectory} doesn't exist.");
        }

        var startInfo = new ProcessStartInfo(FileName)
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
        };

        if (workingDirectory is not null)
        {
            startInfo.WorkingDirectory = workingDirectory;
        }

        foreach (ToolArgument argument in arguments)
        {
            startInfo.ArgumentList.Add(argument.Value);
        }

        foreach ((string name, ToolEnvironmentVariable variable) in environment)
        {
            if (variable.Value is null)
            {
                startInfo.Environment.Remove(name);
            }
            else
            {
                startInfo.Environment[name] = variable.Value;
            }
        }

        Log.WriteCommand(ToString());

        using Process process = Start(startInfo);

        var standardOutput = new List<string>();
        var standardError = new List<string>();

        try
        {
            // Both streams are read at the same time, so a tool can't block on a full buffer of the other one.
            await Task.WhenAll(
                    ReadLinesAsync(process.StandardOutput, standardOutput, ToolStream.StandardOutput, cancellationToken),
                    ReadLinesAsync(process.StandardError, standardError, ToolStream.StandardError, cancellationToken))
                .ConfigureAwait(false);

            await process.WaitForExitAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            process.Kill(entireProcessTree: true);
            throw;
        }

        var result = new ToolResult(process.ExitCode, standardOutput, standardError);

        if (result.ExitCode != 0 && !allowFailure)
        {
            throw new ToolException(FileName, result);
        }

        return result;
    }

    private Process Start(ProcessStartInfo startInfo)
    {
        try
        {
            return Process.Start(startInfo) ?? throw new InvalidOperationException($"Couldn't start {FileName}.");
        }
        catch (Win32Exception exception)
        {
            throw new InvalidOperationException(GetStartFailure(exception.NativeErrorCode), exception);
        }
    }

    /// <summary>
    /// Returns why the tool couldn't be started. The message of the <see cref="Win32Exception"/> that
    /// <see cref="Process.Start(ProcessStartInfo)"/> throws is long, so only the reason of the system is used.
    /// </summary>
    private string GetStartFailure(int errorCode)
    {
        // ERROR_FILE_NOT_FOUND on Windows and ENOENT on Linux and macOS.
        const int FileNotFound = 2;

        if (errorCode != FileNotFound)
        {
            return $"Couldn't start {FileName}: {new Win32Exception(errorCode).Message.TrimEnd('.')}.";
        }

        // Only a name without a directory is searched in the PATH.
        bool isPath = FileName.Contains(Path.DirectorySeparatorChar) || FileName.Contains(Path.AltDirectorySeparatorChar);

        return isPath
            ? $"Couldn't start {FileName}, because the file doesn't exist."
            : $"Couldn't start {FileName}. Make sure it's installed and in the PATH.";
    }

    /// <summary>
    /// Returns the command as it's logged, with secrets as <c>***</c> and arguments with spaces in quotes.
    /// </summary>
    public override string ToString() =>
        string.Join(' ', arguments.Select(argument => argument.IsSecret ? Mask : Quote(argument.Value)).Prepend(Quote(FileName)));

    private static string Quote(string argument) =>
        argument.Length > 0 && !argument.Any(c => char.IsWhiteSpace(c) || c == '"')
            ? argument
            : $"\"{argument.Replace("\"", "\\\"")}\"";

    private string MaskSecrets(string line)
    {
        foreach (ToolArgument argument in arguments)
        {
            if (argument.IsSecret)
            {
                line = line.Replace(argument.Value, Mask, StringComparison.Ordinal);
            }
        }

        foreach (ToolEnvironmentVariable variable in environment.Values)
        {
            if (variable is { IsSecret: true, Value: { } value })
            {
                line = line.Replace(value, Mask, StringComparison.Ordinal);
            }
        }

        return line;
    }

    private async Task ReadLinesAsync(StreamReader reader, List<string> lines, ToolStream stream, CancellationToken cancellationToken)
    {
        while (await reader.ReadLineAsync(cancellationToken).ConfigureAwait(false) is { } line)
        {
            lines.Add(line);
            logger.Write(new ToolOutputLine(stream, MaskSecrets(line)));
        }
    }

    private readonly record struct ToolArgument(string Value, bool IsSecret);

    private readonly record struct ToolEnvironmentVariable(string? Value, bool IsSecret);
}
