#nullable disable
namespace Canteen.Tests;

// 2027. január 14. csütörtök. A pénteki, a nyitvatartásos és a várakozós tesztet te írod meg.
public class OrderDeskTests
{
    [Fact]
    public void Order_Thursday_IsForFriday()
    {
        OrderDesk desk = new(new FakeClock(2027, 1, 14, 8, 0));

        Assert.Equal(new DateOnly(2027, 1, 15), desk.Order("Anna"));
    }
}
