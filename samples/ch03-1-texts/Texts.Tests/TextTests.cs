#nullable disable
namespace Texts.Tests;

// Az első adatsor; a többi esetet a feladat sorolja fel.
public class TextTests
{
    [Theory]
    [InlineData(135, "2 óra 15 perc")]
    public void FormatMinutes_ReturnsHoursAndMinutes(int minutes, string expected)
    {
        Assert.Equal(expected, UnitConverter.FormatMinutes(minutes));
    }
}
