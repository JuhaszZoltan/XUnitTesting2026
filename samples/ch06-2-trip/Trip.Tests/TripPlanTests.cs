#nullable disable
using Trip.Core;

namespace Trip.Tests;

// Az első adatsor; a határértékek (45, 46…) a te dolgod.
public class TripPlanTests
{
    [Theory]
    [InlineData(1, 1)]
    public void Buses_EveryoneHasSeat(int students, int expected)
    {
        TripPlan plan = new(students);

        Assert.Equal(expected, plan.Buses);
    }
}
