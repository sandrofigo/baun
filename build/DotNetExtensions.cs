static class DotNetExtensions
{
    /// <summary>
    /// Sets the properties that Compile and Pack share, so the packages hold exactly the assemblies that were built and tested:
    /// a deterministic build, with source paths normalized for Source Link on CI, the copyright, and the version of a release.
    /// </summary>
    /// <param name="settings">The settings to set the properties on.</param>
    /// <param name="version">The version of the release, or <see langword="null"/> to keep the version of the projects.</param>
    public static T ReleaseProperties<T>(this T settings, string? version)
        where T : DotNetMSBuildSettings<T>
    {
        settings = settings
            .Deterministic()
            .ContinuousIntegrationBuild(CIProvider.IsRunning)
            .Copyright($"Copyright (c) {DateTime.UtcNow.Year} Sandro Figo");

        return version is null ? settings : settings.Version(version);
    }
}
