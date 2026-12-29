#nullable disable
// Tanóra kezdete és vége.
public class Lesson
{
    public TimeOnly Start { get; }
    public TimeOnly End { get; }

    public Lesson(TimeOnly start, TimeOnly end)
    {
        Start = start;
        End = end;
    }

    // két óra akkor ütközik, ha van közös percük; az egyik vége lehet a másik kezdete
    public bool Overlaps(Lesson other)
    {
        return Start < other.End && other.Start < End;
    }
}
