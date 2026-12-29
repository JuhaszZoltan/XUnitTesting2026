#nullable disable
// Hűtő: étel neve és szavatossága. A mai napot az IsExpired paraméterben kapja.
public class Fridge
{
    private readonly Dictionary<string, DateOnly> foods = [];

    public int Count => foods.Count;

    public void Put(string name, DateOnly bestBefore)
    {
        foods[name] = bestBefore;
    }

    public bool IsExpired(string name, DateOnly today)
    {
        return today > foods[name];
    }
}
