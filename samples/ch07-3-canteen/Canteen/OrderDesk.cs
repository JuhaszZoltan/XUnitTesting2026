#nullable disable
// Ebédrendelés 7 és 10 óra között. Az időt mindig a kapott órától kérdezi, a gép óráját közvetlenül sehol.
public class OrderDesk
{
    private static readonly TimeOnly Opening = new(7, 0);
    private static readonly TimeOnly Closing = new(10, 0);

    private readonly TimeProvider clock;
    private readonly List<string> names = [];

    public int Count => names.Count;

    public OrderDesk(TimeProvider clock)
    {
        this.clock = clock;
    }

    public bool IsOpen
    {
        get
        {
            TimeOnly time = TimeOnly.FromDateTime(clock.GetLocalNow().DateTime);
            return time >= Opening && time < Closing;
        }
    }

    // ebédet a következő tanítási napra lehet rendelni; visszaadja, melyik napra szól
    public DateOnly Order(string name)
    {
        if (!IsOpen)
        {
            throw new InvalidOperationException("Rendelni 7 és 10 óra között lehet.");
        }
        names.Add(name);

        DateOnly day = DateOnly.FromDateTime(clock.GetLocalNow().DateTime).AddDays(1);
        // hétvégén nincs ebéd: szombatról és vasárnapról is hétfőre lép
        while (day.DayOfWeek == DayOfWeek.Saturday || day.DayOfWeek == DayOfWeek.Sunday)
        {
            day = day.AddDays(1);
        }
        return day;
    }
}
