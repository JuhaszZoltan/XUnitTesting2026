#nullable disable
using Microsoft.Data.Sqlite;

namespace Rental.Core;

// Kajak- és SUP-kölcsönző SQLite-adatbázissal. Minden metódus új kapcsolatot nyit, és a végén bezárja.
// Minden adat paraméterként kerül az SQL-utasításba, sosem szövegként összefűzve.
public class RentalDb
{
    private readonly string connectionString;

    public RentalDb(string connectionString)
    {
        this.connectionString = connectionString;
    }

    public void CreateTables()
    {
        // az eszközök: kód és típus
        Execute("CREATE TABLE items (code TEXT PRIMARY KEY, type TEXT NOT NULL)");
        // a kölcsönzések: amíg az end_time NULL, az eszköz kint van
        Execute(@"CREATE TABLE rentals (id INTEGER PRIMARY KEY, item_code TEXT NOT NULL,
                                        start_time TEXT NOT NULL, end_time TEXT)");
    }

    public void AddItem(string code, string type)
    {
        Execute("INSERT INTO items (code, type) VALUES ($code, $type)", ("$code", code), ("$type", type));
    }

    public void StartRental(string code, TimeOnly start)
    {
        // ami kint van, vagy nem is létezik, azt nem lehet kiadni
        if (!GetFreeItems().Contains(code))
        {
            throw new InvalidOperationException($"A(z) {code} nem adható ki.");
        }
        Execute("INSERT INTO rentals (item_code, start_time) VALUES ($code, $start)",
            ("$code", code), ("$start", start.ToString("HH:mm")));
    }

    public void EndRental(string code, TimeOnly end)
    {
        // csak a még nyitott kölcsönzést zárja le
        Execute("UPDATE rentals SET end_time = $end WHERE item_code = $code AND end_time IS NULL",
            ("$code", code), ("$end", end.ToString("HH:mm")));
    }

    public string GetItemType(string code)
    {
        using SqliteConnection connection = Open();
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = "SELECT type FROM items WHERE code = $code";
        command.Parameters.AddWithValue("$code", code);
        // egyetlen érték kell: az első sor első oszlopa
        return (string)command.ExecuteScalar();
    }

    public List<string> GetFreeItems()
    {
        using SqliteConnection connection = Open();
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = @"
            SELECT code FROM items
            WHERE code NOT IN (SELECT item_code FROM rentals WHERE end_time IS NULL)
            ORDER BY code";
        using SqliteDataReader reader = command.ExecuteReader();
        List<string> codes = [];
        while (reader.Read())
        {
            codes.Add(reader.GetString(0));
        }
        return codes;
    }

    private SqliteConnection Open()
    {
        SqliteConnection connection = new(connectionString);
        connection.Open();
        return connection;
    }

    // közös segédmetódus az eredmény nélküli utasításokhoz
    private void Execute(string sql, params (string Name, string Value)[] parameters)
    {
        using SqliteConnection connection = Open();
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = sql;
        foreach ((string name, string value) in parameters)
        {
            command.Parameters.AddWithValue(name, value);
        }
        command.ExecuteNonQuery();
    }
}
