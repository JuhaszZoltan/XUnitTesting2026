#nullable disable
namespace SchoolLibrary.Tests;

// Négy zöld teszt egy hibás programhoz. Melyik miért nem veszi észre a hibát?
// A feladat: párosítsd össze őket a jegyzet táblázatának négy sorával, aztán írj helyettük jókat.
public class SuspiciousTests
{
    [Fact]
    public void Test1()
    {
        Book book = new("Tüskevár", "Fekete István", 1957);
        book.Borrow();
        book.Return();
    }

    [Fact]
    public void Return_BorrowedBook_Succeeds()
    {
        Book book = new("Tüskevár", "Fekete István", 1957);
        book.Borrow();

        Assert.True(book.Return());
    }

    [Fact]
    public void BorrowCount_StaysTheSame()
    {
        Book book = new("Tüskevár", "Fekete István", 1957);
        book.Borrow();
        book.Borrow();

        int expected = book.BorrowCount;
        Assert.Equal(expected, book.BorrowCount);
    }

    [Fact]
    public void Borrow_Twice_CountIsTwo()
    {
        Book book = new("Tüskevár", "Fekete István", 1957);
        book.Borrow();
        book.Borrow();

        Assert.Equal(2, book.BorrowCount);
    }
}
