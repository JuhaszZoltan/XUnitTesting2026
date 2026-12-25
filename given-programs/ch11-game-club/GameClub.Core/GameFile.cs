#nullable disable
namespace GameClub.Core;

public static class GameFile
{
    public static List<Game> ParseLines(IEnumerable<string> lines)
    {
        List<Game> games = [];
        int lineNumber = 0;
        foreach (string line in lines)
        {
            lineNumber++;
            if (lineNumber == 1 || line.Trim() == "")          // fejléc, illetve üres sor
            {
                continue;
            }

            string[] parts = line.Split(';');
            if (parts.Length != 3 || !int.TryParse(parts[2], out int minAge))
            {
                throw new FormatException($"{lineNumber}. sor: hibás adat: {line}");
            }
            games.Add(new Game(parts[0], parts[1], minAge));
        }
        return games;
    }

    public static List<Game> Load(string path)
    {
        return ParseLines(File.ReadLines(path));
    }
}
