#nullable disable
namespace GameClub.Core;

public record Member(string Name, DateOnly BirthDate)
{
    public int AgeOn(DateOnly day)
    {
        return day.Year - BirthDate.Year;
    }
}
