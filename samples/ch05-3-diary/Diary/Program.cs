#nullable disable
string path = Path.Combine(Path.GetTempPath(), "diary-sample.txt");
DiaryFile diary = new(path);
diary.Append("hétfő: 5 km futás");
Console.WriteLine(string.Join(Environment.NewLine, diary.ReadAll()));
File.Delete(path);
