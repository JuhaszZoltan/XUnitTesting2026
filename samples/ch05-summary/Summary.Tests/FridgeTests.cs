#nullable disable
namespace Summary.Tests;

// Az 5. fejezet mintái: közös előkészítés a konstruktorban, adatsorok TheoryData-ból.
public class FridgeTests
{
    private readonly Fridge fridge = new();                  // minden tesztnek új hűtő

    public FridgeTests()                                     // közös előkészítés
    {
        fridge.Put("tej", new DateOnly(2026, 12, 24));
    }

    public static TheoryData<DateOnly, bool> Days => new()   // nem állandó értékek adatsorai
    {
        { new DateOnly(2026, 12, 23), false },
        { new DateOnly(2026, 12, 24), false },
        { new DateOnly(2026, 12, 25), true },
    };

    [Theory]
    [MemberData(nameof(Days))]
    public void IsExpired_AroundBestBefore(DateOnly today, bool expected)
    {
        Assert.Equal(expected, fridge.IsExpired("tej", today));
    }

    [Fact]
    public void Put_AnotherFood_CountIsTwo()
    {
        fridge.Put("sajt", new DateOnly(2027, 1, 10));

        Assert.Equal(2, fridge.Count);
    }
}
