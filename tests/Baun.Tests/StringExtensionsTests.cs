namespace Baun.Tests;

public class StringExtensionsTests
{
    [Theory]
    [InlineData(null, true, true)]
    [InlineData("", true, true)]
    [InlineData("  ", true, false)]
    [InlineData("baun", false, false)]
    public void NullOr_checks_return_whether_the_text_has_content(string? value, bool isNullOrWhiteSpace, bool isNullOrEmpty)
    {
        Assert.Equal(isNullOrWhiteSpace, value.IsNullOrWhiteSpace());
        Assert.Equal(isNullOrEmpty, value.IsNullOrEmpty());
    }

    [Fact]
    public void IsEmpty_is_true_only_for_no_characters_and_throws_on_null()
    {
        string missing = null!;

        Assert.True("".IsEmpty());
        Assert.False("  ".IsEmpty());
        Assert.False("baun".IsEmpty());
        Assert.Throws<ArgumentNullException>(() => missing.IsEmpty());
    }

    [Theory]
    [InlineData(null, "Assertion failed: value is null")]
    [InlineData("", "Assertion failed: value is empty")]
    [InlineData("  ", "Assertion failed: value is white space")]
    public void NotNullOrWhiteSpace_fails_on_text_without_content(string? value, string message)
    {
        Assert.Equal(message, Assert.Throws<AssertionException>(() => value.NotNullOrWhiteSpace()).Message);
    }

    [Theory]
    [InlineData(null, "Assertion failed: value is null")]
    [InlineData("", "Assertion failed: value is empty")]
    public void NotNullOrEmpty_fails_on_null_or_empty_text(string? value, string message)
    {
        Assert.Equal(message, Assert.Throws<AssertionException>(() => value.NotNullOrEmpty()).Message);
    }

    [Fact]
    public void NotEmpty_fails_on_empty_text_and_on_null()
    {
        string empty = "";
        string missing = null!;

        Assert.Equal("  ", "  ".NotEmpty());
        Assert.Equal("Assertion failed: empty is empty", Assert.Throws<AssertionException>(() => empty.NotEmpty()).Message);
        Assert.Equal("Assertion failed: missing is null", Assert.Throws<AssertionException>(() => missing.NotEmpty()).Message);
    }

    [Fact]
    public void Not_methods_return_the_text()
    {
        string? version = "1.0.0";
        string? blank = "  ";

        string checkedVersion = version.NotNullOrWhiteSpace();
        string checkedBlank = blank.NotNullOrEmpty();

        Assert.Equal("1.0.0", checkedVersion);
        Assert.Equal("  ", checkedBlank);
        Assert.Equal("1.0.0", checkedVersion.NotEmpty());
    }

    [Fact]
    public void Not_methods_use_the_custom_message_instead_of_the_default()
    {
        string? version = null;

        Assert.Equal("No version", Assert.Throws<AssertionException>(() => version.NotNullOrWhiteSpace("No version")).Message);
        Assert.Equal("No version", Assert.Throws<AssertionException>(() => version.NotNullOrEmpty("No version")).Message);
        Assert.Equal("No version", Assert.Throws<AssertionException>(() => "".NotEmpty("No version")).Message);
    }
}
