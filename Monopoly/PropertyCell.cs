using System;

namespace MonopolyGame
{
    public class PropertyCell : Cell
    {
        public int Cost { get; set; }
        public Player Owner { get; set; }
        public int Rent { get; set; }

        public PropertyCell(string name, int cost, int rent) : base(name)
        {
            Cost = cost;
            Rent = rent;
            Owner = null;
        }

        public override void OnLand(Player player, Bank bank)
        {
            if (this.Owner != null)
            {
                if (this.Owner != player)
                {
                    // Point 2: creditor receives only what the debtor could actually pay.
                    Console.WriteLine($"{player.Name} landed on someone else's property! Rent to {this.Owner.Name} for ({this.Name}) is ${this.Rent}.");
                    int paid = player.PayUpTo(this.Rent);
                    this.Owner.Receive(paid);

                    // Point 2: underpayment triggers bankruptcy.
                    if (paid < this.Rent)
                    {
                        player.GoBankrupt();
                    }
                }
                else
                {
                    Console.WriteLine($"{player.Name} landed on their own property ({this.Name}). Home sweet home!");
                }

                return;
            }

            Console.WriteLine($"Unowned property! {this.Name} has no owner yet.");
            Console.WriteLine($"Property price: ${this.Cost} | Your balance: ${player.Balance}");
            Console.WriteLine("Press '+' to buy, or Enter to skip:");

            var answer = Console.ReadLine();

            if (answer == "+")
            {
                // Point 2: purchase deposits the money into the bank.
                if (player.BuyProperty(this, bank))
                {
                    Console.WriteLine($"{player.Name} now owns {this.Name}! Your empire grows.");
                }
                else
                {
                    Console.WriteLine("Not enough money to buy.");
                }
            }
            else
            {
                Console.WriteLine($"{player.Name} walked past.");
            }
        }
    }
}
