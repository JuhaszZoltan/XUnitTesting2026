#nullable disable
// Szerencsekerék egy kávézóban
//   - 8 és 20 óra között lehet pörgetni (20:00-kor már nem), máskor InvalidOperationException jár;
//   - a kerék 1 és 10 közötti számot ad: 1 = ingyen kávé, 2-4 = 20% kupon, a többi = nem nyert;
//   - pénteken 18 órától jobb az esély: 1-2 = ingyen kávé, 3-7 = 20% kupon.
public class LuckyWheel
{
    public string Spin()
    {
        DateTime now = DateTime.Now;
        if (now.Hour < 8 || now.Hour > 20)
        {
            throw new InvalidOperationException("A kerék 8 és 20 óra között forog.");
        }

        int number = new Random().Next(1, 10);
        bool isFridayEvening = now.DayOfWeek == DayOfWeek.Friday && now.Hour > 18;

        if (number <= (isFridayEvening ? 2 : 1))
        {
            return "ingyen kávé";
        }
        if (number <= (isFridayEvening ? 7 : 4))
        {
            return "20% kupon";
        }
        return "nem nyert";
    }
}
