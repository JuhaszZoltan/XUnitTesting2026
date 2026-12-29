#nullable disable
using Trip.Core;

// a főprogram csak kérdez és kiír; minden szám a TripPlan osztályból jön
Console.Write("Hány diák megy? ");
TripPlan plan = new(int.Parse(Console.ReadLine()));

Console.WriteLine(plan.BusText);
Console.WriteLine($"Szoba: {plan.Rooms}, üres ágy: {plan.EmptyBeds}");
