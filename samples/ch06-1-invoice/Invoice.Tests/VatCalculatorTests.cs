#nullable disable
using Invoice.Core;

namespace Invoice.Tests;

// Az első adatsor; a többit a feladat táblázatából írd meg.
public class VatCalculatorTests
{
    [Theory]
    [InlineData(10000, 27, 2700)]
    public void VatOf_NetAndPercent_IsRoundedVat(int net, int percent, int expected)
    {
        Assert.Equal(expected, VatCalculator.VatOf(net, percent));
    }
}
