namespace MonopolyGame;

public class PropertyCell : Cell
{
    public string Name { get; }
    public int Cost { get; }
    public int Rent { get; }
    public Player? Owner { get; private set; }

    public bool IsOwned => Owner != null;

    public PropertyCell(int index, string name, int cost, int rent) : base(index)
    {
        Name = name;
        Cost = cost;
        Rent = rent;
    }

    public override void OnLand(Player player, Bank bank)
    {
        if (IsOwned && Owner != player)
        {
            Console.WriteLine($"{player.Name} pays rent ${Rent} to {Owner!.Name}.");
            player.PayUpTo(Rent, bank);
            Owner.Receive(Rent, bank);
            return;
        }

        if (IsOwned)
        {
            Console.WriteLine($"{player.Name} is on their own property {Name}.");
            return;
        }

        Console.Write($"Do you want to buy {Name} for ${Cost}? (y/n): ");
        string? input = Console.ReadLine();
        if (input == null)
            return; //

        if (input.Trim().ToLowerInvariant() == "y")
        {
            if (player.BuyProperty(this, bank))
                Console.WriteLine($"{player.Name} bought {Name} for ${Cost}.");
            else
                Console.WriteLine($"{player.Name} cannot afford {Name}.");
        }
    }

 
    internal void ReleaseOwnership() => Owner = null;
}
