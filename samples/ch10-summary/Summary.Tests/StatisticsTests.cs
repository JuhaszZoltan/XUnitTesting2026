#nullable disable
namespace Summary.Tests;

// A 10. fejezet mintái: regressziós teszt a hibajegy számával.
public class StatisticsTests
{
    [Fact]
    public void Median_OddCount_IsMiddleOne()
    {
        Assert.Equal(3, Statistics.Median([5, 1, 3]));
    }

    // 7. hibajegy: páros darabszámnál egész lett az eredmény (2,5 helyett 2)
    [Fact]
    public void Median_EvenCount_CanBeHalf()
    {
        Assert.Equal(2.5, Statistics.Median([1, 2, 3, 4]));
    }
}
