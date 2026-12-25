#nullable disable
namespace LibraryFees.Tests;

public class MembershipFeeTests
{
    [Theory]
    [InlineData(10, 0)]
    [InlineData(20, 1500)]
    [InlineData(40, 3000)]
    [InlineData(80, 0)]
    public void ForAge_TypicalAges(int age, int expected)
    {
        Assert.Equal(expected, MembershipFee.ForAge(age));
    }
}
