#nullable disable
// Meteorológiai állomás: a weather.csv fájl napi középhőmérsékleteiből készít jelentést.
//   - a fájl első sora fejléc; utána soronként: dátum;hőmérséklet (tizedesponttal), például 2027-01-14;-3.5
//   - az üres sorokat ki kell hagyni;
//   - WarmestDay: a legmelegebb nap dátuma (ha több is van, az első);
//   - FrostDayCount: a 0 fok alatti napok száma; Average: az átlag.
public class WeatherStation
{
    public string WarmestDay { get; private set; } = "";
    public int FrostDayCount { get; private set; }
    public double Average { get; private set; }

    public WeatherStation()
    {
        string[] lines = File.ReadAllLines("weather.csv");
        double sum = 0;
        double max = 0;
        for (int i = 1; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split(';');
            double temperature = double.Parse(parts[1]);
            sum += temperature;
            if (temperature > max)
            {
                max = temperature;
                WarmestDay = parts[0];
            }
            if (temperature < 0)
            {
                FrostDayCount++;
            }
        }
        Average = sum / (lines.Length - 1);
    }
}
