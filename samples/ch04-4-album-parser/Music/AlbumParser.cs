#nullable disable
// Egy sor szövegből album. Rossz sorra mindig FormatException jár: a mezők számára mi dobjuk, a rossz számra az int.Parse.
public static class AlbumParser
{
    // Cim;Eloado;Ev;Perc
    public static Album FromCsv(string line)
    {
        string[] parts = line.Split(';');
        if (parts.Length != 4)
        {
            throw new FormatException($"négy mező kell, {parts.Length} van");
        }
        return new Album(parts[0], parts[1], int.Parse(parts[2]), int.Parse(parts[3]));
    }
}
