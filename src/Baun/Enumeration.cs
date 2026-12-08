using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace Baun;

/// <summary>
/// The base class of an enumeration whose items can have values of any type, such as strings, unlike a C# enum.
/// </summary>
/// <remarks>
/// Declare each item as a <see langword="public static readonly"/> field (or a get-only static property) of the
/// derived type. The name of the field is the <see cref="Name"/> of the item:
/// <code>
/// public sealed class Status(string value) : Enumeration&lt;Status, string&gt;(value)
/// {
///     public static readonly Status Block = new("blocked");
///     public static readonly Status Allow = new("allowed");
/// }
///
/// string value = Status.Block;            // "blocked"
/// Status status = Status.FromValue("allowed");
/// </code>
/// Items can't be named <c>Name</c> or <c>Value</c>, because they would hide the properties of the same name.
/// </remarks>
/// <typeparam name="TSelf">The derived enumeration type.</typeparam>
/// <typeparam name="TValue">The type of the values of the items.</typeparam>
public abstract class Enumeration<TSelf, TValue> : IEquatable<TSelf>, IComparable<TSelf>
    where TSelf : Enumeration<TSelf, TValue>
    where TValue : notnull
{
    private static readonly Lazy<Items> items = new(Items.Load);

    /// <summary>
    /// Creates an item with <paramref name="value"/>.
    /// </summary>
    /// <param name="value">The value of the item.</param>
    protected Enumeration(TValue value)
    {
        ArgumentNullException.ThrowIfNull(value);
        Value = value;
    }

    /// <summary>
    /// The value of the item, such as <c>"blocked"</c> for <c>Status.Block</c>.
    /// </summary>
    public TValue Value { get; }

    /// <summary>
    /// The name of the static field or property that declares the item, such as <c>Block</c> for <c>Status.Block</c>.
    /// </summary>
    /// <exception cref="InvalidOperationException">No static field or property of the enumeration has the value of the item.</exception>
    public string Name => items.Value.ByValue.TryGetValue(Value, out var item)
        ? item.Name
        : throw new InvalidOperationException($"{typeof(TSelf).Name} has no item with the value {Value}.");

    /// <summary>
    /// Returns the items of the enumeration, in the order they're declared.
    /// </summary>
    /// <exception cref="InvalidOperationException">Two items have the same value.</exception>
    public static IReadOnlyList<TSelf> GetAll() => items.Value.All;

    /// <summary>
    /// Returns the item with <paramref name="value"/>.
    /// </summary>
    /// <exception cref="ArgumentException">No item has <paramref name="value"/>.</exception>
    public static TSelf FromValue(TValue value) => TryFromValue(value, out TSelf? item)
        ? item
        : throw new ArgumentException(
            $"{typeof(TSelf).Name} has no item with the value {value}. Valid values: {string.Join(", ", GetAll().Select(item => item.Value))}.",
            nameof(value));

    /// <summary>
    /// Returns whether an item has <paramref name="value"/>, and the item if so.
    /// </summary>
    public static bool TryFromValue(TValue value, [NotNullWhen(true)] out TSelf? item)
    {
        ArgumentNullException.ThrowIfNull(value);

        if (items.Value.ByValue.TryGetValue(value, out var entry))
        {
            item = entry.Item;
            return true;
        }

        item = null;
        return false;
    }

    /// <summary>
    /// Returns the item named <paramref name="name"/>, such as <c>Status.Block</c> for <c>Block</c>.
    /// </summary>
    /// <param name="name">The name of the item.</param>
    /// <param name="ignoreCase">Whether to ignore the case of <paramref name="name"/>.</param>
    /// <exception cref="ArgumentException">No item is named <paramref name="name"/>.</exception>
    public static TSelf FromName(string name, bool ignoreCase = false) => TryFromName(name, ignoreCase, out TSelf? item)
        ? item
        : throw new ArgumentException(
            $"{typeof(TSelf).Name} has no item named {name}. Valid names: {string.Join(", ", GetAll().Select(item => item.Name))}.",
            nameof(name));

    /// <summary>
    /// Returns whether an item is named <paramref name="name"/>, and the item if so.
    /// </summary>
    /// <param name="name">The name of the item.</param>
    /// <param name="item">The item, or <see langword="null"/> if no item is named <paramref name="name"/>.</param>
    public static bool TryFromName(string name, [NotNullWhen(true)] out TSelf? item) => TryFromName(name, ignoreCase: false, out item);

    /// <summary>
    /// Returns whether an item is named <paramref name="name"/>, and the item if so.
    /// </summary>
    /// <param name="name">The name of the item.</param>
    /// <param name="ignoreCase">Whether to ignore the case of <paramref name="name"/>.</param>
    /// <param name="item">The item, or <see langword="null"/> if no item is named <paramref name="name"/>.</param>
    public static bool TryFromName(string name, bool ignoreCase, [NotNullWhen(true)] out TSelf? item)
    {
        ArgumentNullException.ThrowIfNull(name);
        StringComparison comparison = ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;

        foreach (var entry in items.Value.Entries)
        {
            if (string.Equals(entry.Name, name, comparison))
            {
                item = entry.Item;
                return true;
            }
        }

        item = null;
        return false;
    }

    /// <summary>
    /// Returns the items with their names, for baun to read parameters without knowing the enumeration type.
    /// </summary>
    internal static IReadOnlyList<(string Name, object Item)> GetNamedItems() =>
        [.. items.Value.Entries.Select(entry => (entry.Name, (object)entry.Item))];

    /// <summary>
    /// Returns the <see cref="Value"/> of <paramref name="enumeration"/>.
    /// </summary>
    public static implicit operator TValue(Enumeration<TSelf, TValue> enumeration)
    {
        ArgumentNullException.ThrowIfNull(enumeration);
        return enumeration.Value;
    }

    /// <summary>
    /// Returns whether <paramref name="left"/> and <paramref name="right"/> are the same item.
    /// </summary>
    public static bool operator ==(Enumeration<TSelf, TValue>? left, Enumeration<TSelf, TValue>? right) =>
        left is null ? right is null : left.Equals(right);

    /// <summary>
    /// Returns whether <paramref name="left"/> and <paramref name="right"/> are different items.
    /// </summary>
    public static bool operator !=(Enumeration<TSelf, TValue>? left, Enumeration<TSelf, TValue>? right) => !(left == right);

    /// <summary>
    /// Returns whether <paramref name="other"/> is of the same type and has the same value.
    /// </summary>
    public bool Equals(TSelf? other) => Equals((object?)other);

    /// <inheritdoc />
    public override bool Equals(object? obj) =>
        obj is Enumeration<TSelf, TValue> other
        && other.GetType() == GetType()
        && EqualityComparer<TValue>.Default.Equals(Value, other.Value);

    /// <inheritdoc />
    public override int GetHashCode() => EqualityComparer<TValue>.Default.GetHashCode(Value);

    /// <summary>
    /// Compares the values of the items.
    /// </summary>
    public int CompareTo(TSelf? other) => other is null ? 1 : Comparer<TValue>.Default.Compare(Value, other.Value);

    /// <summary>
    /// Returns the value of the item as text, so <c>$"--status {Status.Block}"</c> is <c>--status blocked</c>.
    /// </summary>
    public override string ToString() => Value.ToString() ?? string.Empty;

    private sealed record Entry(string Name, TSelf Item);

    private sealed class Items
    {
        public required IReadOnlyList<Entry> Entries { get; init; }

        public required IReadOnlyList<TSelf> All { get; init; }

        public required Dictionary<TValue, Entry> ByValue { get; init; }

        /// <summary>
        /// Reads the items from the static fields and properties of <typeparamref name="TSelf"/>. Reading them runs its
        /// static constructor, which a call such as <c>Status.FromValue</c> on this base class doesn't do by itself.
        /// </summary>
        public static Items Load()
        {
            const BindingFlags flags = BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly;
            Type type = typeof(TSelf);

            var fields = type.GetFields(flags)
                .Where(field => field.FieldType == type)
                .OrderBy(field => field.MetadataToken)
                .Select(field => (field.Name, Value: field.GetValue(null)));

            var properties = type.GetProperties(flags)
                .Where(property => property.PropertyType == type && property.CanRead && !property.CanWrite && property.GetIndexParameters().Length == 0)
                .OrderBy(property => property.MetadataToken)
                .Select(property => (property.Name, Value: property.GetValue(null)));

            var entries = new List<Entry>();
            var byValue = new Dictionary<TValue, Entry>();

            foreach ((string name, object? value) in fields.Concat(properties))
            {
                if (value is not TSelf item)
                {
                    continue;
                }

                var entry = new Entry(name, item);

                if (!byValue.TryAdd(item.Value, entry))
                {
                    throw new InvalidOperationException(
                        $"{type.Name}.{byValue[item.Value].Name} and {type.Name}.{name} have the same value {item.Value}. Each item needs its own value.");
                }

                entries.Add(entry);
            }

            return new Items { Entries = entries, All = [.. entries.Select(entry => entry.Item)], ByValue = byValue };
        }
    }
}

/// <summary>
/// Finds the items of an enumeration type that is only known at run time, such as the type of a parameter.
/// </summary>
internal static class Enumeration
{
    /// <summary>
    /// Returns the items of <paramref name="type"/> with their names, or <see langword="null"/> if it doesn't derive
    /// from <see cref="Enumeration{TSelf, TValue}"/>.
    /// </summary>
    public static IReadOnlyList<(string Name, object Item)>? TryGetNamedItems(Type type)
    {
        for (Type? current = type; current is not null; current = current.BaseType)
        {
            if (current.IsGenericType && current.GetGenericTypeDefinition() == typeof(Enumeration<,>))
            {
                var method = current.GetMethod(nameof(Enumeration<,>.GetNamedItems), BindingFlags.NonPublic | BindingFlags.Static)!;
                return (IReadOnlyList<(string Name, object Item)>)method.Invoke(null, BindingFlags.DoNotWrapExceptions, binder: null, parameters: null, culture: null)!;
            }
        }

        return null;
    }
}
