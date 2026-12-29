#nullable disable
// Ennyit kell tudnia egy üzenetküldőnek. A teszt kicserélheti olyanra, amely nem küld semmit.
public interface IMessageSender
{
    void Send(string phone, string text);
}
