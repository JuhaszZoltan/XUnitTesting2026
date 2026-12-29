#nullable disable
namespace SchoolLibrary.Tests;

// Az 1.4 feladat hat tesztje közül az, amelyet a jegyzet megmutat. A többi öt nevét és lépéseit a feladat táblázata írja le.
public class BookTests
{
    [Fact]
    public void Borrow_AlreadyBorrowed_IsRefused()
    {
        // Arrange
        Book book = new("Tüskevár", "Fekete István", 1957);
        book.Borrow();

        // Act
        bool success = book.Borrow();

        // Assert
        Assert.False(success);
        Assert.Equal(1, book.BorrowCount);
    }
}
