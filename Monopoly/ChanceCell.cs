using System;

namespace MonopolyGame
{
    public class ChanceCell : Cell
    {
        private readonly Func<int, int, int> _nextRandom;

        // Optional randomNext lets tests pin the outcome; production uses Random.
        public ChanceCell(string name, Func<int, int, int> randomNext = null) : base(name)
        {
            if (randomNext != null)
            {
                _nextRandom = randomNext;
            }
            else
            {
                var rnd = new Random();
                _nextRandom = (min, max) => rnd.Next(min, max);
            }
        }

        public override void OnLand(Player player, Bank bank)
        {
            Console.WriteLine($"{player.Name} landed on Chance! Fate has a surprise...");

            int eventType = _nextRandom(1, 5);

            switch (eventType)
            {
                case 1:
                    Console.WriteLine("Incredible luck! You found a wallet with $200. Being rich feels good!");
                    bank.PaySalary(player, 200);
                    break;
                case 2:
                    Console.WriteLine("Cameras caught you crossing on red. Fine: $100!");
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
                    Console.WriteLine("You're stuck in traffic all day. Skip your next turn!");
                    player.SkipNextTurn = true;
                    break;
            }
        }
    }
}
