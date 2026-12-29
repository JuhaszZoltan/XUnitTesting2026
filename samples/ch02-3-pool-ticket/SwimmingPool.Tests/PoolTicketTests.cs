#nullable disable
namespace SwimmingPool.Tests;

// A döntési tábla első esete. A másik három a tábla többi oszlopából jön.
public class PoolTicketTests
{
    [Theory]
    [InlineData(TicketKind.Adult, 17, 59, 2400)]
    public void Price_KindAndTime_ReturnsPrice(TicketKind kind, int hour, int minute, int expected)
    {
        PoolTicket ticket = new(kind, new TimeOnly(hour, minute));

        Assert.Equal(expected, ticket.Price);
    }
}
