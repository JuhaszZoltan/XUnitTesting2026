#nullable disable
namespace Numbers.Tests;

// Teljes lista összehasonlítása: az elemek és a sorrendjük is számít.
public class NumberToolsTests
{
    [Fact]
    public void Divisors_Of12_InIncreasingOrder()
    {
        List<int> expected = [1, 2, 3, 4, 6, 12];

        Assert.Equal(expected, NumberTools.Divisors(12));
    }
}
