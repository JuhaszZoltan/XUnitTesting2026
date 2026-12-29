#nullable disable
// A „Zöld vagy piros?” kérdés osztálya; hiba is lehet benne.
public static class Lift
{
    // legfeljebb 6 fő ÉS legfeljebb 450 kg
    public static bool CanStart(int people, int totalKg)
    {
        return people > 0 && people < 6 && totalKg <= 450;
    }
}
