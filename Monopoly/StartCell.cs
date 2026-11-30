using System;

namespace MonopolyGame
{
    public class StartCell : Cell
    {
        public StartCell(string name) : base(name) { }

        public override void OnLand(Player player, Bank bank)
        {
            Console.WriteLine($"{player.Name} находится на стартовой клетке.");
            
        }
    }
}