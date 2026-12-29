#nullable disable
// Szótár, amelyet lassú betölteni.
public class WordList
{
    private readonly HashSet<string> words = [];

    public int Count => words.Count;

    public WordList()
    {
        Thread.Sleep(1000);                          // egy nagy szótár betöltését utánozza
        words.Add("alma");
        words.Add("körte");
        words.Add("szilva");
    }

    public bool IsKnown(string word)
    {
        return words.Contains(word.ToLower());
    }
}
