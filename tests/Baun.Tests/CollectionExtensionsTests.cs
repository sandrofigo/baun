namespace Baun.Tests;

public class CollectionExtensionsTests
{
    [Fact]
    public void IsNullOrEmpty_checks_for_null_or_no_items()
    {
        int[]? missing = null;
        int[] empty = [];
        List<int> items = [1];

        Assert.True(missing.IsNullOrEmpty());
        Assert.True(empty.IsNullOrEmpty());
        Assert.False(items.IsNullOrEmpty());
    }

    [Fact]
    public void IsEmpty_checks_for_no_items_and_throws_on_null()
    {
        int[] missing = null!;
        int[] empty = [];
        List<int> items = [1];

        Assert.True(empty.IsEmpty());
        Assert.False(items.IsEmpty());
        Assert.Throws<ArgumentNullException>(() => missing.IsEmpty());
    }

    [Fact]
    public void Is_methods_read_only_the_first_item_of_a_lazy_collection()
    {
        int read = 0;

        IEnumerable<int> Numbers()
        {
            read++;
            yield return 1;
            read++;
            yield return 2;
        }

        Assert.False(Numbers().IsEmpty());
        Assert.False(Numbers().IsNullOrEmpty());
        Assert.True(Enumerable.Empty<int>().IsEmpty());
        Assert.Equal(2, read);
    }

    [Fact]
    public void NotNullOrEmpty_returns_the_collection_and_fails_on_null_or_no_items()
    {
        List<string>? projects = ["App"];
        List<string>? missing = null;
        List<string> empty = [];

        List<string> checkedProjects = projects.NotNullOrEmpty();

        Assert.Same(projects, checkedProjects);
        Assert.Equal("Assertion failed: missing is null", Assert.Throws<AssertionException>(() => missing.NotNullOrEmpty()).Message);
        Assert.Equal("Assertion failed: empty is empty", Assert.Throws<AssertionException>(() => empty.NotNullOrEmpty()).Message);
    }

    [Fact]
    public void NotEmpty_returns_the_collection_and_fails_on_no_items_and_on_null()
    {
        int[] items = [1];
        int[] missing = null!;
        int[] empty = [];

        Assert.Same(items, items.NotEmpty());
        Assert.Equal("Assertion failed: empty is empty", Assert.Throws<AssertionException>(() => empty.NotEmpty()).Message);
        Assert.Equal("Assertion failed: missing is null", Assert.Throws<AssertionException>(() => missing.NotEmpty()).Message);
    }

    [Fact]
    public void Not_methods_use_the_custom_message_instead_of_the_default()
    {
        int[] empty = [];

        Assert.Equal("No packages", Assert.Throws<AssertionException>(() => empty.NotNullOrEmpty("No packages")).Message);
        Assert.Equal("No packages", Assert.Throws<AssertionException>(() => empty.NotEmpty("No packages")).Message);
    }

    [Fact]
    public void Text_uses_the_string_checks()
    {
        string blank = "  ";

        Assert.True(blank.IsNullOrWhiteSpace());
        Assert.False(blank.IsEmpty());
        Assert.Equal("Assertion failed: blank is white space", Assert.Throws<AssertionException>(() => blank.NotNullOrWhiteSpace()).Message);
        Assert.Equal("  ", blank.NotEmpty());
    }
}
