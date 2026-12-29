#nullable disable
// a kész programban itt igazi üzenetküldő állna; ez csak a képernyőre ír
ReminderService service = new(new ConsoleSender());
DateOnly today = new(2027, 1, 14);
service.SendReminders([new BorrowedBook("Tüskevár", "+36 1 555 0101", today.AddDays(1))], today);

public class ConsoleSender : IMessageSender
{
    public void Send(string phone, string text)
    {
        Console.WriteLine($"{phone}: {text}");
    }
}
