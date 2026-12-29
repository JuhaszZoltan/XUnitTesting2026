#nullable disable
namespace Buses.Tests;

// A hibajegyből írt teszt. Piros, de még nem mondja meg, melyik indulás tűnt el: kicsinyítsd!
public class TimetableTests
{
    [Fact]
    public void Merge_TwoLines_KeepsEveryDeparture()
    {
        List<int> line1 = [305, 320, 335, 350, 365, 380, 395, 410];
        List<int> line2 = [300, 312, 324, 336, 348, 360, 372, 380, 396, 408];

        List<int> all = Timetable.Merge(line1, line2);

        Assert.Equal(18, all.Count);
    }
}
