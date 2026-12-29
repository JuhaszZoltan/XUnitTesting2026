#nullable disable
Console.WriteLine($"100 km = {UnitConverter.KmToMiles(100):F2} mérföld");
Console.WriteLine($"36,6 °C = {UnitConverter.CelsiusToFahrenheit(36.6):F1} °F");
Console.WriteLine($"100 euró 402,50-es árfolyamon: {CurrencyExchange.ToForint(100, 402.50m)} Ft");
