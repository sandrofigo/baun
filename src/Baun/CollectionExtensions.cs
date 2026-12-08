using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Baun;

/// <summary>
/// Checks collections inline. The <c>Is</c> methods return whether a check holds. The <c>Not</c> methods return the
/// checked collection, and fail the step like <see cref="Assert"/> when the check doesn't hold:
/// <code>
/// var packages = OutputDirectory.GlobFiles("*.nupkg").NotEmpty();
/// if (Projects.IsNullOrEmpty()) { ... }
/// </code>
/// </summary>
/// <remarks>
/// The checks without <c>Null</c> in their name are for collections that can't be <see langword="null"/>. The checks
/// only look at the first item, so they don't enumerate a whole lazy collection.
/// </remarks>
public static class CollectionExtensions
{
    /// <summary>
    /// Returns whether <paramref name="value"/> is <see langword="null"/> or has no items.
    /// </summary>
    /// <param name="value">The collection to check.</param>
    /// <returns>Whether <paramref name="value"/> is <see langword="null"/> or has no items.</returns>
    public static bool IsNullOrEmpty([NotNullWhen(false)] this IEnumerable? value) => value is null || !HasItems(value);

    /// <summary>
    /// Returns whether <paramref name="value"/> has no items. Use <see cref="IsNullOrEmpty(IEnumerable?)"/> for a
    /// collection that can be <see langword="null"/>.
    /// </summary>
    /// <param name="value">The collection to check.</param>
    /// <returns>Whether <paramref name="value"/> has no items.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    public static bool IsEmpty(this IEnumerable value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return !HasItems(value);
    }

    /// <inheritdoc cref="Assert.NotNullOrEmpty{TCollection}(TCollection, string?, string)"/>
    public static TCollection NotNullOrEmpty<TCollection>(
        [NotNull] this TCollection? value,
        string? message = null,
        [CallerArgumentExpression(nameof(value))] string expression = "")
        where TCollection : IEnumerable =>
        Assert.NotNullOrEmpty(value, message, expression);

    /// <inheritdoc cref="Assert.NotEmpty{TCollection}(TCollection, string?, string)"/>
    public static TCollection NotEmpty<TCollection>(
        [NotNull] this TCollection value,
        string? message = null,
        [CallerArgumentExpression(nameof(value))] string expression = "")
        where TCollection : IEnumerable =>
        Assert.NotEmpty(value, message, expression);

    /// <summary>
    /// Returns whether <paramref name="collection"/> has at least one item, without going through all of them.
    /// </summary>
    internal static bool HasItems(IEnumerable collection)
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
