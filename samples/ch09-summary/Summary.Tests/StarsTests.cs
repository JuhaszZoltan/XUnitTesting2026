#nullable disable
namespace Summary.Tests;

// A 9. fejezet mintái: előbb ezek voltak meg.
public class StarsTests
{
    // Tesztlista:
    // [x] 3 -> három csillag, két kötőjel
    // [x] 0 és 5: a két széle
    // [x] -1 és 6: kivétel

    [Theory]
    [InlineData(3, "***--")]
    [InlineData(0, "-----")]
    [InlineData(5, "*****")]
    public void Of_Rating_ReturnsFiveSigns(int rating, string expected)
    {
        Assert.Equal(expected, Stars.Of(rating));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(6)]
    public void Of_OutOfRange_Throws(int rating)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Stars.Of(rating));
    }
}
