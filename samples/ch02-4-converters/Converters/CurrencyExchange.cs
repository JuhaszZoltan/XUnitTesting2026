#nullable disable
// Pénz: decimal, mert annak pontosnak kell lennie. A fél forintot fölfelé kerekítjük.
public static class CurrencyExchange
{
    public static decimal ToForint(decimal amount, decimal rate)
    {
        return Math.Round(amount * rate, MidpointRounding.AwayFromZero);
    }
}
