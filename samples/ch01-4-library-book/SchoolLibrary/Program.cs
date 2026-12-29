#nullable disable
Book book = new("Tüskevár", "Fekete István", 1957);
Console.WriteLine($"Első kölcsönzés: {book.Borrow()}");
Console.WriteLine($"Második kölcsönzés: {book.Borrow()}");          // már kint van, ezért hamis
Console.WriteLine($"Kölcsönzések száma: {book.BorrowCount}");
