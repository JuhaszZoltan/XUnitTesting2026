#nullable disable
Product milk = new("tej", 450, 3);
Register register = new();
register.Sell(milk, 2);
Console.WriteLine($"Bevétel: {register.Revenue} Ft, maradt: {milk.Stock} db");
