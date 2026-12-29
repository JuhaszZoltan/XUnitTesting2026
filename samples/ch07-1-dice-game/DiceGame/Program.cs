#nullable disable
Game game = new(new RandomDice(), ["Anna", "Bence"]);              // élesben: igazi véletlen
while (game.Winner == null)
{
    game.PlayTurn();
}
Console.WriteLine($"A győztes: {game.Winner} ({game.ScoreOf(game.Winner)} pont)");
