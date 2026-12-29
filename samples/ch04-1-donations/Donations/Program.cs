#nullable disable
Donation donation = new("Galambos Petra", new DateOnly(2027, 1, 14), 5000);
Console.WriteLine($"{donation.Name}: {donation.Amount} Ft");
try
{
    Donation wrong = new("Galambos Petra", new DateOnly(2027, 1, 14), -500);
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"Nem fogadható el: {ex.ParamName}");
}
