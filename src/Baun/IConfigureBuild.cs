namespace Baun;

/// <summary>
/// Configures a build, such as its logging and hooks. Implement it on the build class.
/// </summary>
/// <remarks>
/// Write shared setup as extension methods of <see cref="BuildConfiguration"/>, so builds in other repositories can use
/// it from a package.
/// </remarks>
public interface IConfigureBuild
{
    /// <summary>
    /// Runs at the start of a run, before baun reads the arguments and creates the logger.
    /// </summary>
    /// <remarks>If it throws, the build fails without running any step.</remarks>
    /// <param name="configuration">The configuration to change.</param>
    void Configure(BuildConfiguration configuration);
}
