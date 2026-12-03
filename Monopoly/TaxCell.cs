using System;

namespace MonopolyGame
{
    public class TaxCell : Cell
    {
        public int TaxAmount { get; set; }

        public TaxCell(string name, int taxAmount) : base(name)
        {
            TaxAmount = taxAmount;
        }

        public override void OnLand(Player player, Bank bank)
        {
            Console.WriteLine($"{player.Name} caught by the tax inspector ({this.Name})!");
            Console.WriteLine($"The inspector demands ${this.TaxAmount}. Resistance is futile.");

            int paid = player.PayUpTo(this.TaxAmount);
            bank.CollectTax(paid);

            if (paid < this.TaxAmount)
            {
                player.GoBankrupt();
            }
            else
            {
                Console.WriteLine($"The state thanks {player.Name} for contributing to infrastructure.");
            }
        }
    }
}
