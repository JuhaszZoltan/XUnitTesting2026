#nullable disable
// A „Zöld vagy piros?” kérdés osztálya; hiba is lehet benne.
public static class Monogram
{
    public static string From(string name)
    {
        string[] parts = name.Split(' ');
        return $"{parts[0][0]}. {parts[1][0]}.";
    }
}
