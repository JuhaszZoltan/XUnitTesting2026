#nullable disable
// Fénymásoló árszámítása. Jól működik, de SZÁNDÉKOSAN olvashatatlan: a te dolgod rendet tenni benne.
// Előbb rögzítsd tesztekkel, mit számol most, és csak utána nyúlj hozzá.
public static class CopyShop
{
    public static int P(int n, bool c, bool d, bool s)
    {
        int x = 0;
        if (c == true)
        {
            if (n < 50)
            {
                x = n * 90;
            }
            else
            {
                x = n * 70;
            }
        }
        else
        {
            if (n < 50)
            {
                x = n * 30;
            }
            else
            {
                if (n < 200)
                {
                    x = n * 25;
                }
                else
                {
                    x = n * 20;
                }
            }
        }
        if (d == true)
        {
            x = x - x / 10;
        }
        if (s == true)
        {
            if (x > 1000)
            {
                x = x - x / 5;
            }
        }
        return x;
    }
}
