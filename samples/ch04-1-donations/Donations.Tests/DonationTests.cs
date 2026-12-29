#nullable disable
namespace Donations.Tests;

// A jegyzetben megmutatott két teszt: milyen típusú a kivétel, és melyik paraméterről szól.
public class DonationTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(-500)]
    public void NewDonation_NotPositiveAmount_Throws(int amount)
    {
        DateOnly date = new(2026, 11, 5);

        Assert.Throws<ArgumentOutOfRangeException>(() => new Donation("Galambos Petra", date, amount));
    }

    [Fact]
    public void NewDonation_NegativeAmount_TellsWhichParameterIsWrong()
    {
        DateOnly date = new(2026, 11, 5);

        ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(
            () => new Donation("Galambos Petra", date, -500));

        Assert.Equal("amount", ex.ParamName);
        Assert.Equal(-500, ex.ActualValue);
        Assert.StartsWith("Az adomány csak pozitív lehet.", ex.Message);
    }
}
