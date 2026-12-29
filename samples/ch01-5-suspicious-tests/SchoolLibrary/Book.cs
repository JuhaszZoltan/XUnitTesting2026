#nullable disable
// Az 1.4 feladat könyve, SZÁNDÉKOSAN elrontva: a Borrow és a Return metódusban is van egy hiba.
public class Book
{
    public string Title { get; }
    public string Author { get; }
    public int Year { get; }
    public bool IsBorrowed { get; private set; }
    public int BorrowCount { get; private set; }

    public Book(string title, string author, int year)
    {
        Title = title;
        Author = author;
        Year = year;
    }

    public bool Borrow()
    {
        BorrowCount++;
        if (IsBorrowed)
        {
            return false;
        }
        IsBorrowed = true;
        return true;
    }

    public bool Return()
    {
        if (!IsBorrowed)
        {
            return false;
        }
        return true;
    }

    public override string ToString()
    {
        string state = IsBorrowed ? " – kölcsönözve" : "";
        return $"{Author}: {Title} ({Year}){state}";
    }
}
