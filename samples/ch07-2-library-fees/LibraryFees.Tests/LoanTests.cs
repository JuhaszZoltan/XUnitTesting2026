#nullable disable
namespace LibraryFees.Tests;

// Dátum nem írható InlineData-ba, ezért TheoryData adja az adatsorokat (5.2). Ez az első sor; a többi dátumpárt a feladat írja le.
public class LoanTests
{
    public static TheoryData<DateOnly, DateOnly, int> Returns => new()
    {
        { new DateOnly(2027, 1, 20), new DateOnly(2027, 1, 10), 0 },       // jóval előbb
    };

    [Theory]
    [MemberData(nameof(Returns))]
    public void LateFee_ReturnsExpected(DateOnly due, DateOnly today, int expected)
    {
        Loan loan = new("Tüskevár", due);

        Assert.Equal(expected, loan.LateFee(today));
    }
}
