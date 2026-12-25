#nullable disable

// Ajándékkártya: a tesztek készen vannak, a GiftCard osztályt te írod meg.
//
// A szabály:
// - A kártya egy kezdő egyenleggel és egy utolsó érvényes nappal készül.
// - A Pay a kártyáról fizet. Ha az egyenleg kevés, elfogyasztja, és visszaadja, mennyit kell még készpénzben fizetni.
// - Az utolsó napon a kártya még érvényes. Utána a fizetés kivételt dob, az egyenleg nem változik.
// - Fizetni és feltölteni csak pozitív összeget lehet.
// - A TopUp feltölti a kártyát. Az egyenleg legfeljebb 50 000 Ft lehet; ami fölé vinné, azt elutasítja.

namespace Gifts.Tests;

public class GiftCardTests
{
    private static readonly DateOnly lastDay = new(2027, 6, 30);
    private readonly GiftCard card = new(10_000, lastDay);

    [Fact]
    public void NewCard_KeepsBalance()
    {
        Assert.Equal(10_000, card.Balance);
    }

    [Fact]
    public void Pay_EnoughBalance_NothingLeftToPay()
    {
        int left = card.Pay(4_000, lastDay.AddDays(-30));

        Assert.Equal(0, left);
        Assert.Equal(6_000, card.Balance);
    }

    [Fact]
    public void Pay_MoreThanBalance_ReturnsRest()
    {
        int left = card.Pay(12_500, lastDay.AddDays(-30));

        Assert.Equal(2_500, left);
        Assert.Equal(0, card.Balance);
    }

    [Fact]
    public void Pay_OnLastDay_IsAccepted()
    {
        Assert.Equal(0, card.Pay(1_000, lastDay));
    }

    [Fact]
    public void Pay_AfterLastDay_ThrowsAndKeepsBalance()
    {
        Assert.Throws<InvalidOperationException>(() => card.Pay(1_000, lastDay.AddDays(1)));
        Assert.Equal(10_000, card.Balance);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-500)]
    public void Pay_NotPositive_Throws(int amount)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => card.Pay(amount, lastDay.AddDays(-30)));
    }
}
