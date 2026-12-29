#nullable disable
using System.Globalization;

// 8.1 feladat: sorokból játékok. Nem tudja, honnan jönnek a sorok, ezért fájl nélkül is tesztelhető.
public static class BoardGameParser
{
    public const string Header = "Cim,MinFo,MaxFo,Perc,Ar_Ft,Ertekeles";

    public static List<BoardGame> ParseLines(IEnumerable<string> lines)
    {
        List<BoardGame> games = [];
        int lineNumber = 0;
        foreach (string line in lines)
        {
            lineNumber++;
            if (lineNumber == 1 || line.Trim() == "")          // fejléc, illetve üres sor
            {
                continue;
            }

            string[] parts = line.Split(',');
            if (parts.Length != 6)
            {
                throw new FormatException($"{lineNumber}. sor: hat mező kell, de {parts.Length} van.");
            }
            games.Add(new BoardGame(parts[0], int.Parse(parts[1]), int.Parse(parts[2]), int.Parse(parts[3]),
                // a fájlban tizedespont áll, akármilyen nyelvű a Windows
                int.Parse(parts[4]), double.Parse(parts[5], CultureInfo.InvariantCulture)));
        }
        return games;
    }
}
