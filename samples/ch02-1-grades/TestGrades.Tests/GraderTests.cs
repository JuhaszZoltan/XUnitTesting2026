#nullable disable
namespace TestGrades.Tests;

// Egy metódus, több adatsor: minden InlineData-sor külön teszt. A hiányzó jegyek és a határértékek a te dolgod.
public class GraderTests
{
    [Theory]
    [InlineData(20, 1)]
    [InlineData(50, 2)]
    public void GradeFor_TypicalPoints_ReturnsGrade(int points, int expected)
    {
        Assert.Equal(expected, Grader.GradeFor(points));
    }
}
