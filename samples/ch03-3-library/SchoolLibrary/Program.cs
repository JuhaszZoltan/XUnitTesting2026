#nullable disable
Library library = new();
library.Add(new Book("Tüskevár", "Fekete István", 1957));
library.Add(new Book("Egri csillagok", "Gárdonyi Géza", 1899));
library.FindByTitle("Tüskevár").Borrow();
Console.WriteLine($"Szabad könyvek: {string.Join("; ", library.AvailableBooks())}");
