using Baun.Logging;
using Spectre.Console.Testing;

namespace Baun.Tests;

/// <summary>
/// Writes log messages to a test console until disposed, then to the output of the test, which the test runner only
/// shows for failed tests. Outside a build, messages go to the real console, where they would end up in the output of
/// dotnet test and look like real warnings and errors.
/// </summary>
internal sealed class TestLog : IDisposable
{
    private readonly TestConsole console = new();

    private readonly SerilogBackend backend;

    private readonly IDisposable scope;

    public TestLog()
    {
        backend = SerilogBackend.ForConsole(console, LogLevel.Debug);
        scope = Log.Use(backend);
    }

    /// <summary>
    /// The messages written so far.
    /// </summary>
    public string Output => console.Output;

    public void Dispose()
    {
        scope.Dispose();
        backend.Dispose();

        if (console.Output.Length > 0)
            TestContext.Current.TestOutputHelper?.Write(console.Output);
    }
}
