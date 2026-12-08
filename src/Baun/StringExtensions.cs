using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Baun;

/// <summary>
/// Checks text inline. The <c>Is</c> methods return whether a check holds. The <c>Not</c> methods return the checked
/// text, and fail the step like <see cref="Assert"/> when the check doesn't hold:
/// <code>
/// string version = Version.NotNullOrWhiteSpace();
/// if (Tag.IsNullOrEmpty()) { ... }
/// </code>
/// </summary>
/// <remarks>
/// Empty means no characters at all; only the <c>WhiteSpace</c> checks treat white space as empty. The checks without
/// <c>Null</c> in their name are for text that can't be <see langword="null"/>.
/// </remarks>
public static class StringExtensions
{
    /// <summary>
    /// Returns whether <paramref name="value"/> is <see langword="null"/>, empty or only white space.
    /// </summary>
    /// <param name="value">The text to check.</param>
    /// <returns>Whether <paramref name="value"/> is <see langword="null"/>, empty or only white space.</returns>
    public static bool IsNullOrWhiteSpace([NotNullWhen(false)] this string? value) => string.IsNullOrWhiteSpace(value);

    /// <summary>
    /// Returns whether <paramref name="value"/> is <see langword="null"/> or empty.
    /// </summary>
    /// <param name="value">The text to check.</param>
    /// <returns>Whether <paramref name="value"/> is <see langword="null"/> or empty.</returns>
    public static bool IsNullOrEmpty([NotNullWhen(false)] this string? value) => string.IsNullOrEmpty(value);

    /// <summary>
    /// Returns whether <paramref name="value"/> is empty. Use <see cref="IsNullOrEmpty(string?)"/> for text that can be
    /// <see langword="null"/>.
    /// </summary>
    /// <param name="value">The text to check.</param>
    /// <returns>Whether <paramref name="value"/> is empty.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    public static bool IsEmpty(this string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return value.Length == 0;
    }

    /// <inheritdoc cref="Assert.NotNullOrWhiteSpace(string?, string?, string)"/>
    public static string NotNullOrWhiteSpace(
        [NotNull] this string? value,
        string? message = null,
        [CallerArgumentExpression(nameof(value))] string expression = "") =>
        Assert.NotNullOrWhiteSpace(value, message, expression);

    /// <inheritdoc cref="Assert.NotNullOrEmpty(string?, string?, string)"/>
    public static string NotNullOrEmpty(
        [NotNull] this string? value,
        string? message = null,
        [CallerArgumentExpression(nameof(value))] string expression = "") =>
        Assert.NotNullOrEmpty(value, message, expression);

    /// <inheritdoc cref="Assert.NotEmpty(string, string?, string)"/>
    public static string NotEmpty(
        [NotNull] this string value,
        string? message = null,
        [CallerArgumentExpression(nameof(value))] string expression = "") =>
        Assert.NotEmpty(value, message, expression);
}
