#nullable disable
namespace LeapYear.Tests;

// Az 1.2 feladat első tesztje. A másik hármat (2026, 1900, 2000) te írod meg.
public class YearCalculatorTests
{
    [Fact]
    // név: metódus_helyzet_elvárás
    public void FebruaryDays_DivisibleBy4_Returns29()
    {
        Assert.Equal(29, YearCalculator.FebruaryDays(2024));
    }
}
