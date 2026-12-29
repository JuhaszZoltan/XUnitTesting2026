#nullable disable
namespace SchoolLibrary.Tests;

// Assert.Same: nem elég egy ugyanolyan könyv, pontosan azt kell visszakapni, amelyiket betettük.
public class LibraryTests
{
    [Fact]
    public void FindByTitle_ExistingTitle_ReturnsTheBook()
    {
        Book tuskevar = new("Tüskevár", "Fekete István", 1957);
        Library library = new();
        library.Add(new Book("Egri csillagok", "Gárdonyi Géza", 1899));
        library.Add(tuskevar);

        Book found = library.FindByTitle("Tüskevár");

        Assert.Same(tuskevar, found);
    }
}
