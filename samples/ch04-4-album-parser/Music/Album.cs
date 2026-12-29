#nullable disable
// Egy zenei album adatai.
public class Album
{
    public string Title { get; }
    public string Performer { get; }
    public int Year { get; }
    public int Minutes { get; }

    public Album(string title, string performer, int year, int minutes)
    {
        Title = title;
        Performer = performer;
        Year = year;
        Minutes = minutes;
    }
}
