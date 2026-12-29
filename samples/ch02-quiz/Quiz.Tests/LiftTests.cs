#nullable disable
namespace Quiz.Tests;

// Előbb gondold végig, melyik adatsor lesz zöld, és melyik piros! Csak utána futtasd.
public class LiftTests
{
    [Theory]
    [InlineData(3, 210, true)]      // A
    [InlineData(6, 420, true)]      // B
    [InlineData(7, 440, false)]     // C
    [InlineData(5, 450, true)]      // D
    [InlineData(5, 451, false)]     // E
    [InlineData(0, 0, false)]       // F
    public void CanStart_ReturnsExpected(int people, int totalKg, bool expected)
    {
        Assert.Equal(expected, Lift.CanStart(people, totalKg));
    }
}
