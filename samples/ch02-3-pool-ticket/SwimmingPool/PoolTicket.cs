#nullable disable
// Uszodabelépő: a jegyfajta és a belépés ideje dönti el az árat. 18 órától (a 18:00 is) 30% kedvezmény jár.
public class PoolTicket
{
    public const int AdultPrice = 2400;
    public const int StudentPrice = 1500;
    public const int EveningDiscountPercent = 30;

    public static readonly TimeOnly EveningFrom = new(18, 0);

    public TicketKind Kind { get; }
    public TimeOnly EnteredAt { get; }

    public PoolTicket(TicketKind kind, TimeOnly enteredAt)
    {
        Kind = kind;
        EnteredAt = enteredAt;
    }

    public bool IsEvening => EnteredAt >= EveningFrom;

    public int Price
    {
        get
        {
            int full = Kind == TicketKind.Adult ? AdultPrice : StudentPrice;
            return IsEvening ? full * (100 - EveningDiscountPercent) / 100 : full;
        }
    }
}
