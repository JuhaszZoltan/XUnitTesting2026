#nullable disable
// Túraútvonal: a szakaszok hosszának összege.
public static class TrackFile
{
    // soronként egy szakasz: név;hossz
    public static int TotalLength(IEnumerable<string> lines)
    {
        return lines.Sum(line => int.Parse(line.Split(';')[1]));
    }
}
