#nullable disable
using GameClub.Core;

Club club = new(GameFile.Load("games.csv"));
DateOnly today = DateOnly.FromDateTime(DateTime.Now);

Console.WriteLine($"Társasjáték-klub, {today:yyyy-MM-dd}");
string choice;
do
{
    Console.WriteLine();
    Console.WriteLine("1 szabad játékok  2 keresés  3 kölcsönzés  4 hosszabbítás  5 visszahozás  0 kilépés");
    choice = Ask("Választás");
    try
    {
        switch (choice)
        {
            case "1":
                WriteGames(club.GetFreeGames());
                break;
            case "2":
                WriteGames(club.Search(Ask("A cím részlete")));
                break;
            case "3":
                string code = Ask("A játék kódja");
                Member member = new(Ask("A tag neve"), DateOnly.Parse(Ask("Születési dátum (éééé-hh-nn)")));
                Loan loan = club.Lend(code, member, today);
                Console.WriteLine($"Kiadva. Határidő: {loan.DueDate:yyyy-MM-dd}");
                break;
            case "4":
                Loan extended = club.FindLoan(Ask("A játék kódja"));
                extended.Extend(today);
                Console.WriteLine($"Meghosszabbítva. Az új határidő: {extended.DueDate:yyyy-MM-dd}");
                break;
            case "5":
                Console.WriteLine($"Visszavéve. Késedelmi díj: {club.Return(Ask("A játék kódja"), today)} Ft");
                break;
        }
    }
    catch (Exception ex)                                   // bármi a hiba, a menü fusson tovább
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(ex.Message);
        Console.ResetColor();
    }
}
while (choice != "0");

static string Ask(string question)
{
    Console.Write($"{question}: ");
    return Console.ReadLine();
}

static void WriteGames(List<Game> games)
{
    foreach (Game game in games)
    {
        Console.WriteLine($"{game.Code,-4} {game.Title,-22} {game.MinAge}+");
    }
}
