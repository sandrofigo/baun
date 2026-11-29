using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Baun;

/// <summary>
/// Checks values in a build and fails the step when a check doesn't hold.
/// </summary>
/// <remarks>
/// A failed check throws an <see cref="AssertionException"/>, which baun shows as its message only, without a stack trace.
/// Like any failure, it stops the build unless the step has <see cref="StepBuilder.ProceedAfterFailure"/>. Every check
/// takes an optional message that replaces the default one, which names the checked expression or path:
/// <code>
/// Assert.NotEmpty(Version);
/// AbsolutePath package = Assert.FileExists(OutputDirectory / "Baun.nupkg");
/// Assert.True(IsCIBuild, "Releases only run in CI");
/// </code>
/// </remarks>
public static class Assert
{
    /// <summary>
    /// Fails the step with <paramref name="message"/>.
    /// </summary>
    /// <param name="message">Why the step fails.</param>
    /// <exception cref="AssertionException">Always.</exception>
    [DoesNotReturn]
    public static void Fail(string message) => throw new AssertionException(message);

    /// <summary>
    /// Fails the step with <paramref name="message"/>. The return type lets it stand where a value is expected, such as
    /// <c>Version ?? Assert.Fail&lt;string&gt;("No version")</c>.
    /// </summary>
    /// <typeparam name="T">The type of the value expected in place of the call.</typeparam>
    /// <param name="message">Why the step fails.</param>
    /// <returns>Never returns.</returns>
    /// <exception cref="AssertionException">Always.</exception>
    [DoesNotReturn]
    public static T Fail<T>(string message) => throw new AssertionException(message);

    /// <summary>
    /// Fails the step if <paramref name="condition"/> is <see langword="false"/>.
    /// </summary>
    /// <param name="condition">The condition that must be true.</param>
    /// <param name="message">The message to fail with instead of the default one.</param>
    /// <param name="expression">The expression of <paramref name="condition"/>, filled in by the compiler.</param>
    /// <exception cref="AssertionException"><paramref name="condition"/> is <see langword="false"/>.</exception>
    public static void True(
        [DoesNotReturnIf(false)] bool condition,
        string? message = null,
        [CallerArgumentExpression(nameof(condition))] string expression = "")
    {
        if (!condition)
        {
            Fail(message ?? $"Assertion failed: {expression} is false");
        }
    }

    /// <summary>
    /// Fails the step if <paramref name="condition"/> is <see langword="true"/>.
    /// </summary>
    /// <param name="condition">The condition that must be false.</param>
    /// <param name="message">The message to fail with instead of the default one.</param>
    /// <param name="expression">The expression of <paramref name="condition"/>, filled in by the compiler.</param>
    /// <exception cref="AssertionException"><paramref name="condition"/> is <see langword="true"/>.</exception>
    public static void False(
        [DoesNotReturnIf(true)] bool condition,
        string? message = null,
        [CallerArgumentExpression(nameof(condition))] string expression = "")
    {
        if (condition)
        {
            Fail(message ?? $"Assertion failed: {expression} is true");
        }
    }

    /// <summary>
    /// Fails the step if <paramref name="value"/> is <see langword="null"/>.
    /// </summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="value">The value that must be set.</param>
    /// <param name="message">The message to fail with instead of the default one.</param>
    /// <param name="expression">The expression of <paramref name="value"/>, filled in by the compiler.</param>
    /// <returns><paramref name="value"/>.</returns>
    /// <exception cref="AssertionException"><paramref name="value"/> is <see langword="null"/>.</exception>
    public static T NotNull<T>(
        [NotNull] T? value,
        string? message = null,
        [CallerArgumentExpression(nameof(value))] string expression = "")
        where T : class =>
        value ?? Fail<T>(message ?? $"Assertion failed: {expression} is null");

    /// <inheritdoc cref="NotNull{T}(T, string?, string)"/>
    public static T NotNull<T>(
        [NotNull] T? value,
        string? message = null,
        [CallerArgumentExpression(nameof(value))] string expression = "")
        where T : struct =>
        value ?? Fail<T>(message ?? $"Assertion failed: {expression} is null");

    /// <summary>
    /// Fails the step if <paramref name="value"/> isn't <see langword="null"/>.
    /// </summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="value">The value that must not be set.</param>
    /// <param name="message">The message to fail with instead of the default one.</param>
    /// <param name="expression">The expression of <paramref name="value"/>, filled in by the compiler.</param>
    /// <exception cref="AssertionException"><paramref name="value"/> isn't <see langword="null"/>.</exception>
    public static void Null<T>(
        T? value,
        string? message = null,
        [CallerArgumentExpression(nameof(value))] string expression = "")
        where T : class
    {
        if (value is not null)
        {
            Fail(message ?? $"Assertion failed: {expression} is not null");
        }
    }

    /// <inheritdoc cref="Null{T}(T, string?, string)"/>
    public static void Null<T>(
        T? value,
        string? message = null,
        [CallerArgumentExpression(nameof(value))] string expression = "")
        where T : struct
    {
        if (value is not null)
        {
            Fail(message ?? $"Assertion failed: {expression} is not null");
        }
    }

    /// <summary>
    /// Fails the step if <paramref name="value"/> is <see langword="null"/>, empty or only white space.
    /// </summary>
    /// <param name="value">The text that must have content.</param>
    /// <param name="message">The message to fail with instead of the default one.</param>
    /// <param name="expression">The expression of <paramref name="value"/>, filled in by the compiler.</param>
    /// <returns><paramref name="value"/>.</returns>
    /// <exception cref="AssertionException"><paramref name="value"/> is <see langword="null"/>, empty or only white space.</exception>
    public static string NotEmpty(
        [NotNull] string? value,
        string? message = null,
        [CallerArgumentExpression(nameof(value))] string expression = "")
    {
        if (value is null)
        {
            Fail(message ?? $"Assertion failed: {expression} is null");
        }

        if (string.IsNullOrWhiteSpace(value))
        {
            Fail(message ?? $"Assertion failed: {expression} is empty");
        }

        return value;
    }

    /// <summary>
    /// Fails the step if <paramref name="value"/> is <see langword="null"/> or has no items.
    /// </summary>
    /// <typeparam name="TCollection">The type of the collection.</typeparam>
    /// <param name="value">The collection that must have items.</param>
    /// <param name="message">The message to fail with instead of the default one.</param>
    /// <param name="expression">The expression of <paramref name="value"/>, filled in by the compiler.</param>
    /// <returns><paramref name="value"/>.</returns>
    /// <exception cref="AssertionException"><paramref name="value"/> is <see langword="null"/> or has no items.</exception>
    public static TCollection NotEmpty<TCollection>(
        [NotNull] TCollection? value,
        string? message = null,
        [CallerArgumentExpression(nameof(value))] string expression = "")
        where TCollection : IEnumerable
    {
        if (value is null)
        {
            Fail(message ?? $"Assertion failed: {expression} is null");
        }

        if (!HasItems(value))
        {
            Fail(message ?? $"Assertion failed: {expression} is empty");
        }

        return value;
    }

    /// <summary>
    /// Fails the step if <paramref name="value"/> has content, that is if it isn't <see langword="null"/>, empty or only
    /// white space.
    /// </summary>
    /// <param name="value">The text that must have no content.</param>
    /// <param name="message">The message to fail with instead of the default one.</param>
    /// <param name="expression">The expression of <paramref name="value"/>, filled in by the compiler.</param>
    /// <exception cref="AssertionException"><paramref name="value"/> has content.</exception>
    public static void Empty(
        string? value,
        string? message = null,
        [CallerArgumentExpression(nameof(value))] string expression = "")
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            Fail(message ?? $"Assertion failed: {expression} is not empty");
        }
    }

    /// <summary>
    /// Fails the step if <paramref name="value"/> has items. A <see langword="null"/> collection counts as empty.
    /// </summary>
    /// <param name="value">The collection that must have no items.</param>
    /// <param name="message">The message to fail with instead of the default one.</param>
    /// <param name="expression">The expression of <paramref name="value"/>, filled in by the compiler.</param>
    /// <exception cref="AssertionException"><paramref name="value"/> has items.</exception>
    public static void Empty(
        IEnumerable? value,
        string? message = null,
        [CallerArgumentExpression(nameof(value))] string expression = "")
    {
        if (value is not null && HasItems(value))
        {
            Fail(message ?? $"Assertion failed: {expression} is not empty");
        }
    }

    /// <summary>
    /// Fails the step if there is no file at <paramref name="path"/>.
    /// </summary>
    /// <param name="path">The path of the file that must exist.</param>
    /// <param name="message">The message to fail with instead of the default one.</param>
    /// <returns><paramref name="path"/>.</returns>
    /// <exception cref="AssertionException">There is no file at <paramref name="path"/>.</exception>
    public static AbsolutePath FileExists(AbsolutePath path, string? message = null)
    {
        if (!path.FileExists)
        {
            Fail(message ?? $"Assertion failed: file {path} doesn't exist");
        }

        return path;
    }

    /// <summary>
    /// Fails the step if there is a file at <paramref name="path"/>.
    /// </summary>
    /// <param name="path">The path of the file that must not exist.</param>
    /// <param name="message">The message to fail with instead of the default one.</param>
    /// <returns><paramref name="path"/>.</returns>
    /// <exception cref="AssertionException">There is a file at <paramref name="path"/>.</exception>
    public static AbsolutePath FileDoesNotExist(AbsolutePath path, string? message = null)
    {
        if (path.FileExists)
        {
            Fail(message ?? $"Assertion failed: file {path} exists");
        }

        return path;
    }

    /// <summary>
    /// Fails the step if there is no directory at <paramref name="path"/>.
    /// </summary>
    /// <param name="path">The path of the directory that must exist.</param>
    /// <param name="message">The message to fail with instead of the default one.</param>
    /// <returns><paramref name="path"/>.</returns>
    /// <exception cref="AssertionException">There is no directory at <paramref name="path"/>.</exception>
    public static AbsolutePath DirectoryExists(AbsolutePath path, string? message = null)
    {
        if (!path.DirectoryExists)
        {
            Fail(message ?? $"Assertion failed: directory {path} doesn't exist");
        }

        return path;
    }

    /// <summary>
    /// Fails the step if there is a directory at <paramref name="path"/>.
    /// </summary>
    /// <param name="path">The path of the directory that must not exist.</param>
    /// <param name="message">The message to fail with instead of the default one.</param>
    /// <returns><paramref name="path"/>.</returns>
    /// <exception cref="AssertionException">There is a directory at <paramref name="path"/>.</exception>
    public static AbsolutePath DirectoryDoesNotExist(AbsolutePath path, string? message = null)
    {
        if (path.DirectoryExists)
        {
            Fail(message ?? $"Assertion failed: directory {path} exists");
        }

        return path;
    }

    /// <summary>
    /// Returns whether <paramref name="collection"/> has at least one item, without going through all of them.
    /// </summary>
    private static bool HasItems(IEnumerable collection)
    {
        if (collection is ICollection { Count: var count })
        {
            return count > 0;
        }

        IEnumerator enumerator = collection.GetEnumerator();

        try
        {
            return enumerator.MoveNext();
        }
        finally
        {
            (enumerator as IDisposable)?.Dispose();
        }
    }
}
