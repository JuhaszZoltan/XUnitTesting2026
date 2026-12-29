#nullable disable
// Emlékeztetők küldése. Ha egy küldés nem sikerül, a többi attól még elmegy.
public class ReminderService
{
    private readonly IMessageSender sender;

    public ReminderService(IMessageSender sender)
    {
        this.sender = sender;
    }

    // aki holnapig hozhatja vissza a könyvet, üzenetet kap; visszaadja, hány küldés nem sikerült
    public int SendReminders(List<BorrowedBook> books, DateOnly today)
    {
        int failed = 0;
        foreach (BorrowedBook book in books)
        {
            if (book.Due == today.AddDays(1))
            {
                try
                {
                    sender.Send(book.Phone, $"Holnap jár le: {book.Title}");
                }
                catch (InvalidOperationException)
                {
                    failed++;
                }
            }
        }
        return failed;
    }
}
