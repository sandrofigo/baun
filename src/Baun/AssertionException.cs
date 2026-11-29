namespace Baun;

/// <summary>
/// The exception that <see cref="Assert"/> throws when a check fails or a build calls <see cref="Assert.Fail(string)"/>.
/// baun shows it as its message only, without a stack trace, and fails the step.
/// </summary>
public sealed class AssertionException : Exception
{
    /// <summary>
    /// Creates the exception with the message baun shows.
    /// </summary>
    /// <param name="message">What went wrong.</param>
    public AssertionException(string message)
        : base(message)
    {
    }
}
