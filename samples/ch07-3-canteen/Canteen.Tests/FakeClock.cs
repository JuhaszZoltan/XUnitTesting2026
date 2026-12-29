#nullable disable
namespace Canteen.Tests;

// Próbaóra: a beállított időt mutatja, és csak akkor halad, ha a teszt előretekeri.
public class FakeClock : TimeProvider
{
    private DateTimeOffset now;

    public FakeClock(int year, int month, int day, int hour, int minute)
    {
        now = new DateTimeOffset(year, month, day, hour, minute, 0, TimeSpan.Zero);
    }

    public override DateTimeOffset GetUtcNow() => now;
    public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;      // az időzóna ne számítson

    public void Advance(TimeSpan time)
    {
        now += time;
    }
}
