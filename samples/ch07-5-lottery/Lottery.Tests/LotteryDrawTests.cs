#nullable disable
namespace Lottery.Tests;

// Nem egyetlen húzást hasonlítunk, hanem ezer húzásnál nézzük meg, hogy a szabály mindig teljesül-e.
public class LotteryDrawTests
{
    private const int Runs = 1000;

    [Fact]
    public void Draw_ManyTimes_FollowsRules()
    {
        Random random = new(1);
        for (int i = 0; i < Runs; i++)
        {
            List<int> numbers = LotteryDraw.Draw(random);

            Assert.Equal(5, numbers.Count);
            Assert.All(numbers, number => Assert.InRange(number, 1, 90));
            Assert.Distinct(numbers);
            Assert.Equal(numbers.Order(), numbers);
        }
    }
}
