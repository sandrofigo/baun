namespace Baun.Tests;

public sealed class EnumerationTests
{
    [Fact]
    public void Converts_implicitly_to_the_value()
    {
        string value = Status.Block;

        Assert.Equal("blocked", value);
        Assert.Equal("blocked", Status.Block.Value);
    }

    [Fact]
    public void Names_items_after_their_member()
    {
        Assert.Equal("Block", Status.Block.Name);
        Assert.Equal("Allow", Status.Allow.Name);
        Assert.Equal("Default", Status.Default.Name);
    }

    [Fact]
    public void Returns_all_items_in_declaration_order_with_properties_after_fields()
    {
        Assert.Equal([Status.Block, Status.Allow, Status.All, Status.Default], Status.GetAll());
    }

    [Fact]
    public void Allows_an_item_named_All()
    {
        Assert.Equal("all", Status.All.Value);
        Assert.Equal("All", Status.All.Name);
    }

    [Fact]
    public void Finds_items_by_value()
    {
        Assert.Same(Status.Allow, Status.FromValue("allowed"));
        Assert.True(Status.TryFromValue("blocked", out var item));
        Assert.Same(Status.Block, item);
        Assert.False(Status.TryFromValue("nope", out item));
        Assert.Null(item);

        var exception = Assert.Throws<ArgumentException>(() => Status.FromValue("nope"));
        Assert.StartsWith("Status has no item with the value nope. Valid values: blocked, allowed, all, default.", exception.Message);
    }

    [Fact]
    public void Finds_items_by_name()
    {
        Assert.Same(Status.Block, Status.FromName("Block"));
        Assert.Same(Status.Block, Status.FromName("block", ignoreCase: true));
        Assert.False(Status.TryFromName("block", out _));
        Assert.True(Status.TryFromName("BLOCK", ignoreCase: true, out var item));
        Assert.Same(Status.Block, item);

        var exception = Assert.Throws<ArgumentException>(() => Status.FromName("blocked"));
        Assert.StartsWith("Status has no item named blocked. Valid names: Block, Allow, All, Default.", exception.Message);
    }

    [Fact]
    public void Finds_items_before_any_item_was_used()
    {
        // FromValue is called on the base class, so the items are only initialized by reading them.
        Assert.Equal("Low", Untouched.FromValue(1).Name);
    }

    [Fact]
    public void Supports_values_of_any_type()
    {
        int value = Priority.High;

        Assert.Equal(10, value);
        Assert.Same(Priority.Low, Priority.FromValue(1));
        Assert.Equal("10", Priority.High.ToString());
        Assert.True(Priority.Low.CompareTo(Priority.High) < 0);
    }

    [Fact]
    public void Fails_for_two_items_with_the_same_value()
    {
        var exception = Assert.Throws<InvalidOperationException>(() => Duplicate.GetAll());

        Assert.Equal("Duplicate.First and Duplicate.Second have the same value x. Each item needs its own value.", exception.Message);
    }

    [Fact]
    public void Compares_items_by_type_and_value()
    {
        Assert.Equal(Status.Block, new Status("blocked"));
        Assert.True(Status.Block == new Status("blocked"));
        Assert.True(Status.Block != Status.Allow);
        Assert.False(Status.Block == null);
        Assert.Equal(Status.Block.GetHashCode(), new Status("blocked").GetHashCode());
        Assert.False(Status.Block.Equals(new OtherStatus("blocked")));
    }

    [Fact]
    public void Formats_as_the_value()
    {
        Assert.Equal("--status blocked", $"--status {Status.Block}");
    }

    [Fact]
    public void Fails_to_name_an_item_that_was_not_declared()
    {
        Assert.Throws<InvalidOperationException>(() => new Status("other").Name);
    }

    [Fact]
    public void Finds_the_named_items_of_a_type_known_at_run_time()
    {
        Assert.Equal(["Low", "High"], Enumeration.TryGetNamedItems(typeof(Priority))!.Select(entry => entry.Name));
        Assert.Null(Enumeration.TryGetNamedItems(typeof(string)));
    }
}

internal sealed class Status(string value) : Enumeration<Status, string>(value)
{
    public static readonly Status Block = new("blocked");
    public static readonly Status Allow = new("allowed");
    public static readonly Status All = new("all");

    public static Status Default { get; } = new("default");

    // Not items: not of the type, or not static.
    public static readonly string Text = "text";
    public Status? Self => this;
}

internal sealed class OtherStatus(string value) : Enumeration<OtherStatus, string>(value)
{
    public static readonly OtherStatus Block = new("blocked");
}

internal sealed class Priority(int value) : Enumeration<Priority, int>(value)
{
    public static readonly Priority Low = new(1);
    public static readonly Priority High = new(10);
}

internal sealed class Untouched(int value) : Enumeration<Untouched, int>(value)
{
    public static readonly Untouched Low = new(1);
}

internal sealed class Duplicate(string value) : Enumeration<Duplicate, string>(value)
{
    public static readonly Duplicate First = new("x");
    public static readonly Duplicate Second = new("x");
}
