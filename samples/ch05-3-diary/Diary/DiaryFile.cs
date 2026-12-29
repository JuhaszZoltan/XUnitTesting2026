#nullable disable
// Napló szövegfájlban. Az útvonalat kívülről kapja, ezért a teszt saját, ideiglenes fájlt adhat neki.
public class DiaryFile
{
    private readonly string path;

    public DiaryFile(string path)
    {
        this.path = path;
    }

    public void Append(string entry)
    {
        File.AppendAllLines(path, [entry]);
    }

    public List<string> ReadAll()                    // üres lista, ha még nincs fájl
    {
        return File.Exists(path) ? File.ReadAllLines(path).ToList() : [];
    }
}
