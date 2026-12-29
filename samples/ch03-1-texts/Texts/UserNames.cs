#nullable disable
// Felhasználónév-javaslat: a vezetéknév és a keresztnév első két betűje, ékezet nélkül, kisbetűvel.
public static class UserNames
{
    private const string Accented = "áéíóöőúüű";
    private const string Plain = "aeiooouuu";

    public static string RemoveAccents(string text)
    {
        string plain = "";
        foreach (char c in text.ToLower())
        {
            // az ékezetes betű és a párja ugyanazon a helyen áll a két szövegben
            int index = Accented.IndexOf(c);
            plain += index >= 0 ? Plain[index] : c;
        }
        return plain;
    }

    public static string Suggest(string lastName, string firstName)
    {
        return RemoveAccents(lastName)[..2] + RemoveAccents(firstName)[..2];
    }
}
