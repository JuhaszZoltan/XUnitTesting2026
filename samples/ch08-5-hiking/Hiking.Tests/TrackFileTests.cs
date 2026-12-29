#nullable disable
namespace Hiking.Tests;

// Egységteszt: a TrackFile magában jól működik.
public class TrackFileTests
{
    [Fact]
    public void TotalLength_ThreeParts_IsSum()
    {
        Assert.Equal(6000, TrackFile.TotalLength(["Kilátó;1500", "Forrás;2500", "Turistaház;2000"]));
    }
}
