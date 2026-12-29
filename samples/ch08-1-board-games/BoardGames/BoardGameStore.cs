#nullable disable
using System.Globalization;

// 8.2 feladat: mentés és betöltés. TextWriterrel és TextReaderrel dolgozik, így fájl helyett szöveget is kaphat.
public static class BoardGameStore
{
    public static void Save(TextWriter writer, List<BoardGame> games)
    {
        writer.WriteLine(BoardGameParser.Header);
        foreach (BoardGame game in games)
        {
            if (game.Title.Contains(','))
            {
                throw new ArgumentException($"A címben nem lehet vessző: {game.Title}", nameof(games));
            }
            string rating = game.Rating.ToString(CultureInfo.InvariantCulture);
            string players = $"{game.MinPlayers},{game.MaxPlayers}";
            writer.WriteLine($"{game.Title},{players},{game.Minutes},{game.Price},{rating}");
        }
    }

    public static List<BoardGame> Load(TextReader reader)
    {
        List<string> lines = [];
        // a ReadLine null értéket ad, ha elfogytak a sorok
        while (reader.ReadLine() is string line)
        {
            lines.Add(line);
        }
        return BoardGameParser.ParseLines(lines);
    }
}
