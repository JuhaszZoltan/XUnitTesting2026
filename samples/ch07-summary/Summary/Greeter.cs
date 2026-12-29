#nullable disable
// Napszaknak megfelelő köszönés: az órát kívülről kapja.
public class Greeter
{
    private readonly TimeProvider clock;

    public Greeter(TimeProvider clock)
    {
        this.clock = clock;
    }

    public string Greet(string name)
    {
        int hour = clock.GetLocalNow().Hour;
        if (hour < 10)
        {
            return $"Jó reggelt, {name}!";
        }
        if (hour < 18)
        {
            return $"Jó napot, {name}!";
        }
        return $"Jó estét, {name}!";
    }
}
