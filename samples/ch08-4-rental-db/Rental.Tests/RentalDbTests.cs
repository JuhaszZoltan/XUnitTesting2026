#nullable disable
using Microsoft.Data.Sqlite;
using Rental.Core;

namespace Rental.Tests;

// Minden teszt saját, memóriában élő adatbázist kap. A többi négy tesztet a feladat írja le.
public class RentalDbTests : IDisposable
{
    private readonly SqliteConnection keepAlive;
    private readonly RentalDb db;

    public RentalDbTests()
    {
        string connectionString = $"Data Source={Guid.NewGuid()};Mode=Memory;Cache=Shared";
        keepAlive = new SqliteConnection(connectionString);
        keepAlive.Open();                                  // amíg ez nyitva van, az adatbázis is megvan

        db = new RentalDb(connectionString);
        db.CreateTables();
        db.AddItem("K1", "kajak");
        db.AddItem("S1", "SUP");
    }

    public void Dispose()
    {
        keepAlive.Dispose();
    }

    [Fact]
    public void GetFreeItems_NoRentals_AllAreFree()
    {
        Assert.Equal(["K1", "S1"], db.GetFreeItems());
    }
}
