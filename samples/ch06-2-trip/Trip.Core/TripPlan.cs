#nullable disable
using System.Globalization;

namespace Trip.Core;

// Évfolyamkirándulás: hány busz és hány szoba kell. Konzolról semmit sem olvas, és semmit sem ír ki.
public class TripPlan
{
    public const int SeatsPerBus = 45;
    public const int BedsPerRoom = 4;

    private static readonly CultureInfo Hungarian = new("hu-HU");

    public int Students { get; }

    public TripPlan(int students)
    {
        if (students <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(students));
        }
        Students = students;
    }

    public int Buses => (int)Math.Ceiling((double)Students / SeatsPerBus);
    public int Rooms => (int)Math.Ceiling((double)Students / BedsPerRoom);
    public int EmptyBeds => Rooms * BedsPerRoom - Students;
    public double StudentsPerBus => (double)Students / Buses;

    // a rögzített magyar formátum miatt minden gépen tizedesvessző áll benne
    public string BusText => $"{Buses} busz, átlagosan {StudentsPerBus.ToString("F2", Hungarian)} diák";
}
