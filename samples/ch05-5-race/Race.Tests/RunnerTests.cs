#nullable disable
namespace Race.Tests;

// Külön-külön mindkét teszt zöld, együtt futtatva az egyik piros: egymás számlálóját léptetik.
public class RunnerTests
{
    [Fact]
    public void FirstRunner_GetsNumber1()
    {
        Runner anna = new("Anna");

        Assert.Equal(1, anna.Number);
    }

    [Fact]
    public void SecondRunner_GetsNumber2()
    {
        Runner anna = new("Anna");
        Runner bence = new("Bence");

        Assert.Equal(2, bence.Number);
    }
}
