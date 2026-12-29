#nullable disable
// Könyvtár: könyvek listája, keresés cím szerint, a szabad könyvek kilistázása.
public class Library
{
    private readonly List<Book> books = [];

    public int Count => books.Count;

    public void Add(Book book)
    {
        books.Add(book);
    }

    public Book FindByTitle(string title)            // null, ha nincs ilyen című könyv
    {
        foreach (Book book in books)
        {
            if (book.Title == title)
            {
                return book;
            }
        }
        return null;
    }

    public List<Book> AvailableBooks()
    {
        List<Book> available = [];
        foreach (Book book in books)
        {
            if (!book.IsBorrowed)
            {
                available.Add(book);
            }
        }
        return available;
    }
}
