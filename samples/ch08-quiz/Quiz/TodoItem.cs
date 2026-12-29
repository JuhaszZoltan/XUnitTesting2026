#nullable disable
// Egy teendő. Osztály, nem rekord: ennek jelentősége van.
public class TodoItem
{
    public string Text { get; }
    public bool Done { get; }

    public TodoItem(string text, bool done)
    {
        Text = text;
        Done = done;
    }
}
