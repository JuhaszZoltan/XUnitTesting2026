#nullable disable
Console.WriteLine($"Nappali műszak: {WorkTime.Minutes("08:00", "16:00")} perc");
Console.WriteLine($"Éjszakai műszak: {WorkTime.Minutes("22:00", "06:00")} perc");      // ez a hibajegy
