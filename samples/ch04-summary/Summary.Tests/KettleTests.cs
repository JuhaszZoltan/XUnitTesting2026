#nullable disable
namespace Summary.Tests;

// A 4. fejezet mintái: a kivétel típusa, a paraméter neve, a változatlan állapot.
public class KettleTests
{
    [Fact]
    public void Fill_TooMuch_ThrowsAndLevelIsUnchanged()
    {
        Kettle kettle = new();
        kettle.Fill(1000);                                        // előkészítés: a lambdán kívül

        InvalidOperationException ex =                            // a teszt megkapja a kivételt
            Assert.Throws<InvalidOperationException>(() => kettle.Fill(701));

        Assert.Contains("700 ml", ex.Message);                    // jó üzenet
        Assert.Equal(1000, kettle.WaterMl);                       // változatlan állapot
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Fill_NotPositive_Throws(int ml)
    {
        Kettle kettle = new();

        Assert.Throws<ArgumentOutOfRangeException>("ml", () => kettle.Fill(ml));   // a paraméter neve is
    }
}
