#nullable disable
Console.WriteLine("A szótár betöltése…");
WordList words = new();
Console.WriteLine($"alma: {words.IsKnown("alma")}, asztal: {words.IsKnown("asztal")}");
