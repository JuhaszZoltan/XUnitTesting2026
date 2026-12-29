#nullable disable
namespace Hiking.Tests;

// Egységteszt: a HikePlanner magában jól működik. Az összekötést egyik teszt sem nézi.
public class HikePlannerTests
{
    [Theory]
    [InlineData(4, 60)]
    [InlineData(6, 90)]
    [InlineData(0.5, 8)]
    public void MinutesFor_Distance_ReturnsTime(double distance, int expected)
    {
        Assert.Equal(expected, HikePlanner.MinutesFor(distance));
    }
}
