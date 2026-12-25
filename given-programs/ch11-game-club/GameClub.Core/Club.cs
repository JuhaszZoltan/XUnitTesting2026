#nullable disable
namespace GameClub.Core;

public class Club
{
    public const int MaxLoans = 2;

    private readonly List<Game> games;
    private readonly List<Loan> loans = [];

    public Club(List<Game> games)
    {
        this.games = games;
    }

    public List<Game> GetFreeGames()
    {
        return games.Where(g => !IsLent(g)).OrderBy(g => g.Title).ToList();
    }

    public List<Game> Search(string text)
    {
        return games.Where(g => g.Title.Contains(text)).OrderBy(g => g.Title).ToList();
    }

    public Loan Lend(string code, Member member, DateOnly today)
    {
        Game game = FindGame(code);
        if (IsLent(game))
        {
            throw new InvalidOperationException($"{game.Title}: már ki van kölcsönözve.");
        }
        if (loans.Count(l => l.Member == member) > MaxLoans)
        {
            throw new InvalidOperationException($"Egy tagnál legfeljebb {MaxLoans} játék lehet.");
        }
        if (member.AgeOn(today) < game.MinAge)
        {
            throw new InvalidOperationException($"{game.Title}: {game.MinAge} éves kortól kölcsönözhető.");
        }

        Loan loan = new(game, member, today);
        loans.Add(loan);
        return loan;
    }

    // visszaadja a késedelmi díjat
    public int Return(string code, DateOnly today)
    {
        Loan loan = FindLoan(code);
        loans.Remove(loan);
        return loan.FeeOn(today);
    }

    public Loan FindLoan(string code)
    {
        Loan loan = loans.FirstOrDefault(l => l.Game.Code == code);
        if (loan == null)
        {
            throw new InvalidOperationException($"{code}: nincs kikölcsönözve.");
        }
        return loan;
    }

    private Game FindGame(string code)
    {
        Game game = games.FirstOrDefault(g => g.Code == code);
        if (game == null)
        {
            throw new ArgumentException($"Nincs ilyen kódú játék: {code}");
        }
        return game;
    }

    private bool IsLent(Game game)
    {
        return loans.Any(l => l.Game == game);
    }
}
