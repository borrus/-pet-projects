using System;

namespace MonopolyGame
{
    public class ChanceCell : Cell
    {
        private static Random random = new Random();

        public ChanceCell(string name) : base(name) { }

        public override void OnLand(Player player, Bank bank)
        {
            Console.WriteLine($"{player.Name} landed on Chance! Fate has a surprise...");

            int eventType = random.Next(1, 5);

            switch (eventType)
            {
                case 1:
                    Console.WriteLine("Incredible luck! You found a wallet with $200. Being rich feels good!");
                    // Point 2: winnings come from the bank.
                    bank.PaySalary(player, 200);
                    break;
                case 2:
                    Console.WriteLine("Cameras caught you crossing on red. Fine: $100!");
                    // Point 2: fine follows the same rule as tax.
                    int paid = player.PayUpTo(100);
                    bank.CollectTax(paid);
                    if (paid < 100)
                        player.GoBankrupt();
                    break;
                case 3:
                    Console.WriteLine("You were thrown back to Start! Count it as a full lap.");
                    player.Position = 0;
                    bank.PaySalary(player, 200);
                    break;
                case 4:
                    // Point 4: traffic jam uses the shared skip flag, not IsInJail.
                    Console.WriteLine("You're stuck in traffic all day. Skip your next turn!");
                    player.SkipNextTurn = true;
                    break;
            }
        }
    }
}
