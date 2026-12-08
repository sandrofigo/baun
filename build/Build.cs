[Entry(nameof(Test))]
partial class Build
{
    [Parameter("Solution to test and pack")]
    readonly Solution Solution;

    readonly AbsolutePath ArtifactsDirectory = RootDirectory / "artifacts";

    readonly GitRepository Repository = GitRepository.Current;

    [Parameter("Configuration to test and pack")]
    readonly Configuration Configuration = Configuration.Release;

    [Parameter("API key for pushing the packages to nuget.org", Name = "nuget-api-key")]
    readonly string? NuGetApiKey;

    Step ValidateChangelog => _ => _
        .Executes(() =>
        {
            Changelog changelog = Changelog.Read();

            if (Repository.GetCurrentTag() is null)
            {
                int unreleased = changelog.Unreleased?.Categories.Sum(category => category.Entries.Count) ?? 0;
                Log.Information("{File} is valid with {Count} entries in [Unreleased]", Changelog.DefaultFileName, unreleased);
                return;
            }

            string version = GetVersionFromTag();
            ChangelogRelease release = changelog.GetRelease(version);

            DateOnly today = DateOnly.FromDateTime(DateTime.UtcNow);

            DateOnly date = Assert.NotNull(release.Date, $"The section [{version}] in {Changelog.DefaultFileName} has no date. Add today's date: ## [{version}] - {today:yyyy-MM-dd}");
            Assert.True(date == today, $"The section [{version}] in {Changelog.DefaultFileName} is dated {date:yyyy-MM-dd}, but the release is made today ({today:yyyy-MM-dd}, UTC). Update the date and tag again.");
            Assert.False(release.IsYanked, $"The section [{version}] in {Changelog.DefaultFileName} is marked as [YANKED].");
            Assert.True(changelog.LatestRelease?.Version == version, $"The section [{version}] isn't the latest release in {Changelog.DefaultFileName}. It must come right after [Unreleased].");
            Assert.NotNull(release.Link, $"{Changelog.DefaultFileName} has no comparison link for [{version}]. Add one at the end of the file, for example: [{version}]: https://github.com/sandrofigo/baun/compare/vPREVIOUS...v{version}");
            Assert.NotEmpty(release.Notes, $"The section [{version}] in {Changelog.DefaultFileName} has no entries.");

            Log.Information("{File} is valid and has a section for {Version}, dated today", Changelog.DefaultFileName, version);
        });

    Step Clean => _ => _
        .Before(Restore)
        .Executes(async () =>
        {
            if (ArtifactsDirectory.Exists)
            {
                ArtifactsDirectory.Delete();
                Log.Information("Deleted {ArtifactsDirectory}", ArtifactsDirectory);
            }

            await DotNet.CleanAsync(s => s.Solution(Solution).Configuration(Configuration));
        });

    Step Restore => _ => _
        .Executes(async () =>
        {
            await DotNet.RestoreAsync(s => s.Solution(Solution));
        });

    Step Compile => _ => _
        .DependsOn(Restore)
        .Executes(async () =>
        {
            await DotNet.BuildAsync(s => s
                .Solution(Solution)
                .Configuration(Configuration)
                .NoRestore()
                .ReleaseProperties(ReleaseVersion));
        });

    Step Test => _ => _
        .DependsOn(Compile)
        .Executes(async () =>
        {
            await DotNet.TestAsync(s => s.Solution(Solution).Configuration(Configuration).NoBuild());
        });

    Step Pack => _ => _
        .DependsOn(ValidateChangelog, Clean, Compile, Test)
        .Executes(async () =>
        {
            await DotNet.PackAsync(s => s
                .Solution(Solution)
                .Configuration(Configuration)
                .Output(ArtifactsDirectory)
                .NoBuild()
                .ReleaseProperties(ReleaseVersion));
        });

    Step PushPackages => _ => _
        .Requires(() => NuGetApiKey)
        .Executes(async () =>
        {
            string apiKey = NuGetApiKey!;
            IReadOnlyList<AbsolutePath> packages = Assert.NotEmpty(ArtifactsDirectory.GlobFiles("*.nupkg"), $"{ArtifactsDirectory} has no packages to push. Run Pack first.");

            foreach (AbsolutePath package in packages)
            {
                await DotNet.NuGetPushAsync(package, s => s
                    .ApiKey(apiKey)
                    .Source("https://api.nuget.org/v3/index.json")
                    .SkipDuplicate());
            }
        });

    Step GitHubRelease => _ => _
        .DependsOn(PushPackages)
        .Executes(async () =>
        {
            string version = GetVersionFromTag();
            string notes = Changelog.Read().GetReleaseNotes(version);

            var release = new GitHubRelease
            {
                Tag = $"v{version}",
                Notes = notes,
                Prerelease = version.Contains('-')
            };

            release.AddAssets(ArtifactsDirectory.GlobFiles("*.nupkg"));

            await GitHubReleases.CreateOrUpdateAsync(release);

            Log.Information("Released {Release}: {Url}", release.Name, release.Url);

            GitHubActions.AppendStepSummary($"## [{release.Name}]({release.Url})\n\n{notes}");
        });

    Step GenerateApiDocs => _ => _
        .Executes(async () =>
        {
            await DotNet.RunAsync(s => s.Project(RootDirectory / "tools" / "Baun.ApiDocs").Configuration(Configuration).ApplicationArguments(RootDirectory / "docs"));
        });

    Step ValidateApiDocs => _ => _
        .DependsOn(GenerateApiDocs)
        .Executes(async () =>
        {
            AbsolutePath apiDocsDirectory = RootDirectory / "docs" / "src" / "content" / "docs" / "api";
            AbsolutePath apiSidebarFile = RootDirectory / "docs" / "src" / "api-sidebar.json";

            ToolResult status = await Git.CommandAsync(s => s.WithArguments("status", "--porcelain", "--", apiDocsDirectory, apiSidebarFile));
            Assert.Empty(status.StandardOutput, $"The API reference in the docs is out of date. Run 'baun {nameof(GenerateApiDocs)}' and commit the changes.");

            Log.Information("The API reference in the docs is up to date");
        });

    Step FormatChangelog => _ => _
        .Executes(() =>
        {
            if (Changelog.IsFormatted())
            {
                Log.Information("{File} is already formatted", Changelog.DefaultFileName);
                return;
            }

            Changelog.Format();
            Log.Information("Formatted {File}", Changelog.DefaultFileName);
        });
}
