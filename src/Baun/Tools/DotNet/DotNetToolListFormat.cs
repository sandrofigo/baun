namespace Baun.Tools.DotNet;

/// <summary>
/// The output format of <c>dotnet tool list</c>, set with <see cref="DotNetToolListSettings.Format"/>.
/// </summary>
public enum DotNetToolListFormat
{
    /// <summary>
    /// <c>table</c>.
    /// </summary>
    Table,

    /// <summary>
    /// <c>json</c>.
    /// </summary>
    Json,
}
