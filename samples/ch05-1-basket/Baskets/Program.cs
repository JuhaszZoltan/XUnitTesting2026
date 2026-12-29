#nullable disable
Basket basket = new();
basket.Add(500);
basket.Add(300);
Console.WriteLine($"{basket.Count} tétel, összesen {basket.Total} Ft");
