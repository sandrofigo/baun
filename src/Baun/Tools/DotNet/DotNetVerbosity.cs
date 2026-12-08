namespace Baun.Tools.DotNet;

/// <summary>
/// The verbosity of MSBuild, set with the <c>--verbosity</c> option of commands such as <c>dotnet build</c>.
/// </summary>
public enum DotNetVerbosity
{
    /// <summary>
    /// <c>quiet</c>: only errors and warnings.
    /// </summary>
    Quiet,

    /// <summary>
    /// <c>minimal</c>: errors, warnings and the most important messages.
    /// </summary>
    Minimal,

    /// <summary>
    /// <c>normal</c>.
    /// </summary>
    Normal,

    /// <summary>
    /// <c>detailed</c>.
    /// </summary>
    Detailed,

    /// <summary>
    /// <c>diagnostic</c>: everything.
    /// </summary>
    Diagnostic,
}

internal static class DotNetVerbosityExtensions
{
    public static string ToArgument(this DotNetVerbosity verbosity) => verbosity switch
    {
        DotNetVerbosity.Quiet => "quiet",
        DotNetVerbosity.Minimal => "minimal",
        DotNetVerbosity.Normal => "normal",
        DotNetVerbosity.Detailed => "detailed",
        DotNetVerbosity.Diagnostic => "diagnostic",
        _ => throw new ArgumentOutOfRangeException(nameof(verbosity), verbosity, null),
    };
}
