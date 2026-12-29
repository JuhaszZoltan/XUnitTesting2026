#nullable disable
foreach (int points in new int[] { 20, 43, 88, 100 })
{
    Console.WriteLine($"{points} pont: {Grader.GradeFor(points)}");
}
