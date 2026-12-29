#nullable disable
namespace Invoice.Core;

// A számolás külön osztálykönyvtárban: nem tud az ablakról, ezért tesztelhető.
public static class VatCalculator
{
    // az áfa egész forintra kerekítve; a fél forint fölfelé
    public static int VatOf(int net, int percent)
    {
        if (net < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(net));
        }
        return (int)Math.Round(net * (percent / 100.0), MidpointRounding.AwayFromZero);
    }
}
