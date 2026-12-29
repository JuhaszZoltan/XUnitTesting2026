#nullable disable
// Kikölcsönzött könyv: a cím, a kölcsönző telefonszáma és a határidő.
public record BorrowedBook(string Title, string Phone, DateOnly Due);
