#nullable disable
namespace Reminders.Tests;

// A feljegyzett üzenetekből derül ki, kinek mi ment volna.
public class ReminderServiceTests
{
    private static readonly DateOnly Today = new(2027, 1, 14);
    private static readonly DateOnly Tomorrow = Today.AddDays(1);

    private readonly RecordingSender sender = new();
    private readonly ReminderService service;

    public ReminderServiceTests()
    {
        service = new ReminderService(sender);
    }

    [Fact]
    public void SendReminders_DueTomorrow_SendsTitle()
    {
        int failed = service.SendReminders([new("Tüskevár", "111", Tomorrow)], Today);

        Assert.Equal(["111: Holnap jár le: Tüskevár"], sender.Sent);
        Assert.Equal(0, failed);
    }
}
