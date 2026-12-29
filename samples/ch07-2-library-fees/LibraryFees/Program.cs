#nullable disable
Loan loan = new("Tüskevár", new DateOnly(2027, 1, 20));
Console.WriteLine($"Ma visszahozva: {loan.LateFee(DateOnly.FromDateTime(DateTime.Now))} Ft");      // a mai nap itt derül ki
Console.WriteLine($"Két nap késéssel: {loan.LateFee(new DateOnly(2027, 1, 22))} Ft");
