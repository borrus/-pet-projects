namespace MonopolyGame;

public class StartCell : Cell
{
    public StartCell(int index) : base(index) { }

    public override void OnLand(Player player, Bank bank)
    {
        Console.WriteLine($"{player.Name} is on the Start cell.");
    }
}
