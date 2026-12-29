#nullable disable
// Egy társasjáték adatai. Rekord, ezért két ugyanolyan adatú játék egyenlő: a tesztben listákat is össze lehet hasonlítani.
public record BoardGame(string Title, int MinPlayers, int MaxPlayers, int Minutes, int Price, double Rating);
