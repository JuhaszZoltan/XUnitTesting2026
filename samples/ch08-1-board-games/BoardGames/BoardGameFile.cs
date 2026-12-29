#nullable disable
// 8.3 feladat: csak ez a vékony réteg nyúl igazi fájlhoz. A 6. lépés biztonságosabb mentését te írod meg.
public class BoardGameFile
{
    private readonly string path;

    public BoardGameFile(string path)
    {
        this.path = path;
    }

    public List<BoardGame> Load()
    {
        if (!File.Exists(path))
        {
            return [];
        }
        using StreamReader reader = new(path);
        return BoardGameStore.Load(reader);
    }

    public void Save(List<BoardGame> games)
    {
        using StreamWriter writer = new(path);
        BoardGameStore.Save(writer, games);
    }
}
