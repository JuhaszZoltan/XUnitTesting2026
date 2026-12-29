#nullable disable
namespace DiceGame.Tests;

// Helyettesítő kocka: a tesztben előre megadott számokat „dob”, a megadott sorrendben.
public class ScriptedDice : IDice
{
    private readonly Queue<int> rolls;

    public ScriptedDice(params int[] rolls)
    {
        this.rolls = new Queue<int>(rolls);
    }

    public int Roll()
    {
        return rolls.Dequeue();              // ha elfogyott, InvalidOperationException
    }
}
