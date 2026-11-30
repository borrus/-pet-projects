using System;

namespace MonopolyGame
{
    public class JailCell : Cell
    {
        public JailCell(string name) : base(name) { }

        public override void OnLand(Player player, Bank bank)
        {
            Console.WriteLine($"{player.Name} попал(а) за решетку ({this.Name})!");
            Console.WriteLine("Полиция задержала вас за подозрительно крупные сделки с недвижимостью. Придется пропустить один ход.");

            player.IsInJail = true;
        }
    }
}