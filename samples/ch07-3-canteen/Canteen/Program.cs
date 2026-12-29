#nullable disable
OrderDesk desk = new(TimeProvider.System);                          // élesben: a gép órája
Console.WriteLine(desk.IsOpen ? $"Az ebéd napja: {desk.Order("Anna")}" : "Rendelni 7 és 10 óra között lehet.");
