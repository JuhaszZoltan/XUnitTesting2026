#nullable disable
namespace Reminders.Tests;

// Helyettesítő küldő: nem küld semmit, hanem feljegyzi, mit kellett volna. A BadPhone számra hibát játszik el.
public class RecordingSender : IMessageSender
{
    public List<string> Sent { get; } = [];
    public string BadPhone { get; set; }                // erre a számra nem sikerül a küldés

    public void Send(string phone, string text)
    {
        if (phone == BadPhone)
        {
            throw new InvalidOperationException("Nem létező szám.");
        }
        Sent.Add($"{phone}: {text}");
    }
}
