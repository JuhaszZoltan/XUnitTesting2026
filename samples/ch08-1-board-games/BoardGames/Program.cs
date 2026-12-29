#nullable disable
// egy ideiglenes fájlba ment, és vissza is olvassa
string path = Path.Combine(Path.GetTempPath(), "board-games-sample.csv");
BoardGameFile file = new(path);
file.Save([new BoardGame("Piaci Nap", 2, 4, 30, 6490, 7.5)]);
foreach (BoardGame game in file.Load())
{
    Console.WriteLine($"{game.Title}: {game.MinPlayers}-{game.MaxPlayers} fő, {game.Price} Ft");
}
File.Delete(path);
