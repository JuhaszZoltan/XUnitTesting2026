#nullable disable
namespace Durations.Tests;

// A tesztlista, ahogy körről körre bővült.
public class DurationTextTests
{
    [Theory]
    // 1. kör
    [InlineData(45, "45 perc")]
    // 2. kör
    [InlineData(5, "5 perc")]
    // 3. kör
    [InlineData(60, "1 óra")]
    [InlineData(120, "2 óra")]
    // 4. kör
    [InlineData(75, "1 óra 15 perc")]
    // 5. kör
    [InlineData(0, "0 perc")]
    public void Format_Minutes_ReturnsText(int minutes, string expected)
    {
        Assert.Equal(expected, DurationText.Format(minutes));
    }

    [Fact]
    public void Format_Negative_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => DurationText.Format(-1));
    }
}
