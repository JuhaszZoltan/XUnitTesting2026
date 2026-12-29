#nullable disable
Lesson maths = new(new TimeOnly(8, 0), new TimeOnly(8, 45));
Lesson history = new(new TimeOnly(8, 45), new TimeOnly(9, 30));
Console.WriteLine($"Ütköznek? {maths.Overlaps(history)}");
Console.WriteLine($"A leghosszabb szünet: {Timetable.LongestBreak([10, 15, 20])} perc");
