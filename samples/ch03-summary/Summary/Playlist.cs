#nullable disable
// Lejátszási lista. A First null, ha a lista üres.
public class Playlist
{
    private readonly List<string> titles = [];

    public List<string> Titles => titles;

    public void Add(string title)
    {
        titles.Add(title);
    }

    public string First()
    {
        return titles.Count > 0 ? titles[0] : null;
    }

    public string Describe()
    {
        return $"{titles.Count} szám: {string.Join(", ", titles)}";
    }
}
