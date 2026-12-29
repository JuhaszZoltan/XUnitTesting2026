#nullable disable
// Összeköti a másik kettőt. Mindkettő jó magában, együtt mégis rossz eredményt adnak: keresd meg, miért!
public static class HikeReport
{
    // a túra adatfájljából kiszámolja, hány percig tart az út
    public static int MinutesFromLines(IEnumerable<string> lines)
    {
        return HikePlanner.MinutesFor(TrackFile.TotalLength(lines));
    }
}
