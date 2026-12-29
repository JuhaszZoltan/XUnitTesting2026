#nullable disable
namespace Converters.Tests;

// Az InlineData-ban nem lehet decimal, de a tört szám a paraméternél átalakul.
public class CurrencyExchangeTests
{
    [Theory]
    [InlineData(100, 402.50, 40250)]
    public void ToForint_ReturnsRoundedForint(decimal amount, decimal rate, decimal expected)
    {
        Assert.Equal(expected, CurrencyExchange.ToForint(amount, rate));
    }
}
