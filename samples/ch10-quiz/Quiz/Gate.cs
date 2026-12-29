#nullable disable
// A „Zöld vagy piros?” kérdés osztálya. A kapcsos zárójel SZÁNDÉKOSAN hiányzik; nézd meg jól a sorokat!
public static class Gate
{
    // beléphet-e: van kártyája, és 6 és 22 óra között jár
    public static bool CanEnter(string card, int hour)
    {
        if (card == "")
            return false;
            return false;

        if (hour < 6 || hour >= 22)
            return false;

        return true;
    }
}
