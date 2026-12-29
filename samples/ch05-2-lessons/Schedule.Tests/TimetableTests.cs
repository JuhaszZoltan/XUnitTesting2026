#nullable disable
namespace Schedule.Tests;

// TheoryData: olyan adatsorok, amelyek nem férnek bele az InlineData-ba (lista, dátum, időpont).
public class TimetableTests
{
    public static TheoryData<List<int>, int> Breaks => new()
    {
        { [], 0 },
        { [10], 10 },
        { [10, 15, 20], 20 },
        { [20, 15, 10], 20 },
    };

    [Theory]
    [MemberData(nameof(Breaks))]
    public void LongestBreak_ReturnsLargest(List<int> breaks, int expected)
    {
        Assert.Equal(expected, Timetable.LongestBreak(breaks));
    }
}
