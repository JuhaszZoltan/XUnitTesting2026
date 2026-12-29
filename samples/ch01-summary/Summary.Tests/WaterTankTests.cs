#nullable disable
namespace Summary.Tests;

// Az 1. fejezet mintái egy tesztosztályban.
public class WaterTankTests                            // a tesztosztály nyilvános
{
    [Fact]                                             // ez a metódus teszt
    public void Fill_ExactlyFull_Succeeds()            // metódus_helyzet_elvárás
    {
        WaterTank tank = new(200);                     // Arrange: saját objektum
        tank.Fill(150);

        bool success = tank.Fill(50);                  // Act: egyetlen művelet

        Assert.True(success);                          // Assert: elvárt, tényleges
        Assert.Equal(200, tank.Liters);
    }

    [Fact]
    public void Fill_TooMuch_LevelStaysTheSame()
    {
        WaterTank tank = new(200);
        tank.Fill(150);

        bool success = tank.Fill(51);

        Assert.False(success);
        Assert.Equal(150, tank.Liters);
    }
}
