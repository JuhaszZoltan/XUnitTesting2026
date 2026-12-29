#nullable disable
// Ranglista: TextReaderből olvas, így a tesztben elég egy szöveg.
public static class HighScores
{
    // soronként: név;pont; az eredmény pont szerint csökkenő
    public static List<string> TopNames(TextReader reader, int count)
    {
        List<(string Name, int Points)> scores = [];
        while (reader.ReadLine() is string line)
        {
            if (line.Trim() != "")
            {
                string[] parts = line.Split(';');
                scores.Add((parts[0], int.Parse(parts[1])));
            }
        }
        return scores.OrderByDescending(score => score.Points).Take(count).Select(score => score.Name).ToList();
    }
}
