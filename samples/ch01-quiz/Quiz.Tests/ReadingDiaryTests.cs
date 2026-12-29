#nullable disable
namespace Quiz.Tests;

// Előbb gondold végig, melyik teszt lesz zöld, és melyik piros! Csak utána futtasd.
public class ReadingDiaryTests
{
    [Fact]
    public void A_NewDiary_IsZero()
    {
        ReadingDiary diary = new();

        Assert.Equal(0, diary.Pages);
    }

    [Fact]
    public void B_Read_Twice_AddsUp()
    {
        ReadingDiary diary = new();
        diary.Read(30);
        diary.Read(25);

        Assert.Equal(55, diary.Pages);
    }

    [Fact]
    public void C_IsGoalReached_ExactlyAtGoal()
    {
        ReadingDiary diary = new();
        diary.Read(100);

        Assert.True(diary.IsGoalReached());
    }

    [Fact]
    public void D_Missing_OverGoal_IsZero()
    {
        ReadingDiary diary = new();
        diary.Read(120);

        Assert.Equal(0, diary.Missing());
    }

    [Fact]
    public void E_Missing_NothingRead()
    {
        ReadingDiary diary = new();
        diary.Missing();
    }

    [Fact]
    public void F_Read_AfterTestB()
    {
        ReadingDiary diary = new();
        diary.Read(10);

        Assert.Equal(65, diary.Pages);
    }
}
