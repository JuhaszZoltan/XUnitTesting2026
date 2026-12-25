#nullable disable
// Könyvtári beiratkozási díj egy évre. A szabály:
//   - 15 éves korig ingyenes (a 15 évesnek is);
//   - 16-tól 25 éves korig 1 500 Ft;
//   - 26-tól 69 éves korig 3 000 Ft;
//   - 70 éves kortól ingyenes.
public static class MembershipFee
{
    public static int ForAge(int age)
    {
        if (age < 15 || age > 70)
        {
            return 0;
        }
        if (age <= 25)
        {
            return 1500;
        }
        return 3000;
    }
}
