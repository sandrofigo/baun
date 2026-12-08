namespace Baun.Logging;

/// <summary>
/// A command being run, which the console writes after a chevron, such as <c>› dotnet test</c>.
/// </summary>
/// <remarks>
/// It's passed as a value of a message rather than as text, so the console can pick a chevron it supports.
/// </remarks>
/// <param name="Text">The command, as it's written.</param>
internal sealed record CommandLine(string Text)
{
    public override string ToString() => Text;
}
