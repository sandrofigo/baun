# baun

- Test: `dotnet test --solution Baun.slnx` (Microsoft.Testing.Platform runner)
- Add notable changes under `## [Unreleased]` in CHANGELOG.md
- New/changed analyzer rules go in `src/Baun.SourceGenerators/AnalyzerReleases.Unshipped.md`
- Tool abstractions (e.g. `DotNet`) must offer exactly what the real CLI accepts per command: every supported option, nothing unsupported (shared base classes only get options all derived commands accept)
- Tool naming: a tool's members named after a CLI command map to that command (`DotNet.Run` is `dotnet run`); arbitrary arguments run only via `<Tool>.Command(...)` (e.g. `DotNet.Command(s => s.WithArguments("format"))`); settings methods starting with `With` are Baun-specific, all others map to CLI arguments
- Keep README.md and the docs site (docs/src/content/docs) in sync with API changes
- After changing public API or XML docs of src/Baun, run `./build.ps1 GenerateApiDocs` to regenerate the API reference (docs/src/content/docs/api, never edited by hand)
- Releasing: see .github/RELEASING.md
