#nullable disable
// Könyvtári könyv: kölcsönözni csak azt lehet, ami bent van, visszahozni csak azt, ami kint.
// A két metódus eredménye megmondja, sikerült-e; ha nem, a könyv állapota nem változik.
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
        if (IsBorrowed)
        {
            return false;
        }
        IsBorrowed = true;
        BorrowCount++;
        return true;
    }

    public bool Return()
    {
        if (!IsBorrowed)
        {
            return false;
        }
        IsBorrowed = false;
        return true;
    }

    public override string ToString()
    {
        string state = IsBorrowed ? " – kölcsönözve" : "";
        return $"{Author}: {Title} ({Year}){state}";
    }
}
