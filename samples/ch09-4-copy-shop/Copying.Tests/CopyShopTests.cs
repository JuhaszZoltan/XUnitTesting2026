#nullable disable
namespace Copying.Tests;

// Rögzítő teszt: az elvárt érték most kivételesen a program mostani eredménye. Legalább tíz eset kell.
public class CopyShopTests
{
    [Theory]
    [InlineData(10, false, false, false, 300)]
    public void P_RecordedCases_StaySame(int pages, bool color, bool doubleSided, bool student, int expected)
    {
        Assert.Equal(expected, CopyShop.P(pages, color, doubleSided, student));
    }
}
