namespace Baun;

/// <summary>
/// The settings of a tool without typed settings, run by
/// <see cref="Tool.Run(string, Func{ToolSettings, ToolSettings}?, CancellationToken)"/>. Add its arguments with
/// <see cref="ToolSettings{TSelf}.WithArguments(string[])"/>.
/// </summary>
public sealed class ToolSettings : ToolSettings<ToolSettings>
{
    /// <summary>
    /// Creates settings that run <paramref name="fileName"/>.
    /// </summary>
    /// <param name="fileName">The tool to run, such as <c>gh</c>. It's searched in the <c>PATH</c>.</param>
    public ToolSettings(string fileName)
        : base(fileName)
    {
    }
}
