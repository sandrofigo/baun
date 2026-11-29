namespace Baun.Tests;

/// <summary>
/// Makes <c>Assert</c> in the tests mean the assertions of xUnit rather than <see cref="Baun.Assert"/>, which would
/// otherwise win because the tests are in a namespace inside <c>Baun</c>.
/// </summary>
internal sealed class Assert : Xunit.Assert;
