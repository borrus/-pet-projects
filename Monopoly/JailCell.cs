using System;

namespace MonopolyGame
{
    public class JailCell : Cell
    {
        public JailCell(string name) : base(name) { }

        public override void OnLand(Player player, Bank bank)
        {
            Console.WriteLine($"{player.Name} thrown in jail ({this.Name})!");
            Console.WriteLine("Police detained you over suspicious property deals. You skip one turn.");

            // Point 4: both jail and traffic jam use SkipNextTurn.
            player.SkipNextTurn = true;
        }
    }
}
