#nullable disable
namespace Work.Tests;

// A hibajegyből írt teszt piros: ez bizonyítja, hogy tényleg azt a hibát kerested meg. A javítás után is itt marad.
public class WorkTimeTests
{
    [Theory]
    [InlineData("08:00", "16:00", 480)]
    [InlineData("07:45", "12:10", 265)]
    [InlineData("09:00", "09:00", 0)]
    public void Minutes_SameDay_IsDifference(string from, string to, int expected)
    {
        Assert.Equal(expected, WorkTime.Minutes(from, to));
    }

    // 1. hibajegy: az éjszakai műszak munkaideje negatív volt
    [Fact]
    public void Minutes_NightShift_CrossesMidnight()
    {
        Assert.Equal(480, WorkTime.Minutes("22:00", "06:00"));
    }
}
