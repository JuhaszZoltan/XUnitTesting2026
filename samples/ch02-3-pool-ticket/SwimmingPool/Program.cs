#nullable disable
PoolTicket ticket = new(TicketKind.Student, new TimeOnly(18, 30));
Console.WriteLine($"Diákjegy 18:30-kor: {ticket.Price} Ft");
