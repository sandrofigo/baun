using System.Globalization;
using Serilog.Core;
using Serilog.Events;

namespace Baun.Logging;

/// <summary>
/// Collects the warnings and errors of a build with the step they were written in, so they can be repeated before the
/// summary.
/// </summary>
/// <remarks>
/// A message that was already written in the same step with the same level is only kept once.
/// </remarks>
internal sealed class LogRecap : ILogEventSink
{
    private readonly Lock gate = new();

    private readonly List<(string? Step, LogEvent Event)> entries = [];

    private readonly HashSet<(string?, LogEventLevel, string)> seen = [];

    /// <summary>
    /// Gets or sets the name of the step whose messages are collected, or <see langword="null"/> for the messages outside
    /// a step, such as those of the build hooks.
    /// </summary>
    public string? Current { get; set; }

    /// <summary>
    /// Gets whether no warning or error was collected.
    /// </summary>
    public bool IsEmpty
    {
        get
        {
            lock (gate)
            {
                return entries.Count == 0;
            }
        }
    }

    /// <summary>
    /// Returns the collected messages with their step: the warnings first and then the errors, each in the order they
    /// were written.
    /// </summary>
    public IReadOnlyList<(string? Step, LogEvent Event)> GetEntries()
    {
        lock (gate)
        {
            return [.. entries.Where(entry => entry.Event.Level < LogEventLevel.Error), .. entries.Where(entry => entry.Event.Level >= LogEventLevel.Error)];
        }
    }

    public void Emit(LogEvent logEvent)
    {
        if (logEvent.Level < LogEventLevel.Warning)
        {
            return;
        }

        lock (gate)
        {
            string? step = Current;

            if (seen.Add((step, logEvent.Level, logEvent.RenderMessage(CultureInfo.InvariantCulture))))
            {
                entries.Add((step, logEvent));
            }
        }
    }
}
