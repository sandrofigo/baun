using System.Collections.Immutable;
using System.ComponentModel;
using System.Diagnostics;
using Baun.Logging;

namespace Baun;

/// <summary>
/// What a <see cref="ToolSettings{TSelf}"/> runs: the tool, its arguments and how Baun runs it.
/// </summary>
internal sealed record ToolInvocation(
    string FileName,
    ImmutableArray<ToolInvocation.ToolArgument> Arguments,
    AbsolutePath? WorkingDirectory,
    ImmutableDictionary<string, ToolInvocation.ToolEnvironmentVariable> Environment,
    ToolLogger? Logger,
    bool AllowFailure)
{
    private const string Mask = "***";

    // Names of environment variables are case-insensitive on Windows only.
    private static readonly ImmutableDictionary<string, ToolEnvironmentVariable> EmptyEnvironment =
        ImmutableDictionary.Create<string, ToolEnvironmentVariable>(
            OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal);

    public static ToolInvocation Create(string fileName, IEnumerable<string> arguments)
    {
        ArgumentException.ThrowIfNullOrEmpty(fileName);

        return new(fileName, [.. ToArguments(arguments, isSecret: false)], null, EmptyEnvironment, null, AllowFailure: false);
    }

    public static IEnumerable<ToolArgument> ToArguments(IEnumerable<string> arguments, bool isSecret)
    {
        ArgumentNullException.ThrowIfNull(arguments);

        var converted = new List<ToolArgument>();

        foreach (string argument in arguments)
        {
            ArgumentNullException.ThrowIfNull(argument, nameof(arguments));
            converted.Add(new ToolArgument(argument, isSecret));
        }

        return converted;
    }

    public ToolResult Run(ToolLogger defaultLogger, CancellationToken cancellationToken) =>
        RunAsync(defaultLogger, cancellationToken).GetAwaiter().GetResult();

    public async Task<ToolResult> RunAsync(ToolLogger defaultLogger, CancellationToken cancellationToken)
    {
        ToolLogger outputLogger = Logger ?? defaultLogger;

        if (WorkingDirectory is not null && !WorkingDirectory.DirectoryExists)
        {
            throw new InvalidOperationException($"Couldn't start {FileName}, because the working directory {WorkingDirectory} doesn't exist.");
        }

        var startInfo = new ProcessStartInfo(FileName)
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
        };

        if (WorkingDirectory is not null)
        {
            startInfo.WorkingDirectory = WorkingDirectory;
        }

        foreach (ToolArgument argument in Arguments)
        {
            startInfo.ArgumentList.Add(argument.Value);
        }

        foreach ((string name, ToolEnvironmentVariable variable) in Environment)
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
                    ReadLinesAsync(process.StandardOutput, standardOutput, ToolStream.StandardOutput, outputLogger, cancellationToken),
                    ReadLinesAsync(process.StandardError, standardError, ToolStream.StandardError, outputLogger, cancellationToken))
                .ConfigureAwait(false);

            await process.WaitForExitAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            process.Kill(entireProcessTree: true);
            throw;
        }

        var result = new ToolResult(process.ExitCode, standardOutput, standardError);

        if (result.ExitCode != 0 && !AllowFailure)
        {
            throw new ToolException(FileName, result);
        }

        return result;
    }

    /// <summary>
    /// Returns the command as it's logged, with secrets as <c>***</c> and arguments with spaces in quotes.
    /// </summary>
    public override string ToString() =>
        string.Join(' ', Arguments.Select(argument => argument.IsSecret ? Mask : Quote(argument.Value)).Prepend(Quote(FileName)));

    private static string Quote(string argument) =>
        argument.Length > 0 && !argument.Any(c => char.IsWhiteSpace(c) || c == '"')
            ? argument
            : $"\"{argument.Replace("\"", "\\\"")}\"";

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
    /// <see cref="Process.Start(ProcessStartInfo)"/> throws is long, so only the system's reason is used.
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

    private string MaskSecrets(string line)
    {
        foreach (ToolArgument argument in Arguments)
        {
            if (argument.IsSecret)
            {
                line = line.Replace(argument.Value, Mask, StringComparison.Ordinal);
            }
        }

        foreach (ToolEnvironmentVariable variable in Environment.Values)
        {
            if (variable is { IsSecret: true, Value: { } value })
            {
                line = line.Replace(value, Mask, StringComparison.Ordinal);
            }
        }

        return line;
    }

    private async Task ReadLinesAsync(
        StreamReader reader,
        List<string> lines,
        ToolStream stream,
        ToolLogger outputLogger,
        CancellationToken cancellationToken)
    {
        while (await reader.ReadLineAsync(cancellationToken).ConfigureAwait(false) is { } line)
        {
            lines.Add(line);
            outputLogger.Write(new ToolOutputLine(stream, MaskSecrets(line)));
        }
    }

    internal readonly record struct ToolArgument(string Value, bool IsSecret);

    internal readonly record struct ToolEnvironmentVariable(string? Value, bool IsSecret);
}
