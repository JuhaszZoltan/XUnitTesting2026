#nullable disable
Album album = AlbumParser.FromCsv("Hazafelé;Borostyán;2019;41");
Console.WriteLine($"{album.Performer}: {album.Title} ({album.Year}), {album.Minutes} perc");
