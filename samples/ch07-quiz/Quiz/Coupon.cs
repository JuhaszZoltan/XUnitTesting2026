#nullable disable
// A „Zöld vagy piros?” kérdés osztálya. A mai napot maga kérdezi le.
public class Coupon
{
    public DateTime ValidUntil { get; }

    public Coupon(DateTime validUntil)
    {
        ValidUntil = validUntil;
    }

    public bool IsValid => DateTime.Today <= ValidUntil;
}
