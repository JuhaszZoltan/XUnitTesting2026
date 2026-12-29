#nullable disable
namespace Quiz.Tests;

// Előbb gondold végig, melyik teszt lesz zöld, és melyik piros! Csak utána futtasd.
public class MonogramTests
{
    [Theory]
    [InlineData("Kis Anna", "K. A.")]           // A
    [InlineData("Őze Éva", "Ő. É.")]            // B
    [InlineData("kis anna", "K. A.")]           // C
    [InlineData("Nagy Kis Anna", "N. K. A.")]   // D
    [InlineData("Kis  Anna", "K. A.")]          // E: két szóköz
    [InlineData("Anna", "A.")]                  // F
    [InlineData("Szabó Csaba", "Sz. Cs.")]      // G
    public void From_Name_ReturnsMonogram(string name, string expected)
    {
        Assert.Equal(expected, Monogram.From(name));
    }
}
