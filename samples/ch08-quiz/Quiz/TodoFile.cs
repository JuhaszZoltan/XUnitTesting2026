#nullable disable
// A „Zöld vagy piros?” kérdés osztálya; hiba is lehet benne.
public static class TodoFile
{
    public static string Save(List<TodoItem> items)
    {
        return string.Join('\n', items.Select(item => $"{item.Text};{item.Done}"));
    }

    public static List<TodoItem> Load(TextReader reader)
    {
        List<TodoItem> items = [];
        while (reader.ReadLine() is string line)
        {
            string[] parts = line.Split(';');
            items.Add(new TodoItem(parts[0], bool.Parse(parts[1])));
        }
        return items;
    }
}
