#nullable disable
using TestScores;

namespace TestScores.Tests;

// 78 és 65 átlaga 71,5: a teszt kiszűri, ha valahol egész osztás maradt.
public class ScoreSheetTests
{
    private readonly ScoreSheet sheet = new();

    [Fact]
    public void Average_TwoScores_IsNotTruncated()
    {
        sheet.Record(78);
        sheet.Record(65);

        Assert.Equal(71.5, sheet.Average());
    }
}
