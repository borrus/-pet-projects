using System;
using System.Collections.Generic;

namespace MonopolyGame
{
    public class Player
    {
        public string Name { get; set; }
        public int Balance { get; set; }
        public int Position { get; set; }
        public List<PropertyCell> Properties { get; set; }
        public bool IsBankrupt { get; set; }
        public bool SkipNextTurn { get; set; } // Replaces IsInJail (point 4)

        public Player(string name)
        {
            Name = name;
            Balance = 1500;
            Position = 0;
            Properties = new List<PropertyCell>();
            IsBankrupt = false;
            SkipNextTurn = false;
        }

        // Returns true if the player crossed or landed on Start (point 2: salary is paid by Bank).
        public bool Move(int steps, int boardSize)
        {
            bool passedStart = this.Position + steps >= boardSize;
            this.Position = (this.Position + steps) % boardSize;
            return passedStart;
        }

        // Purchase goes through Bank.Deposit so the bank's ledger stays consistent (point 2).
        public bool BuyProperty(PropertyCell property, Bank bank)
        {
            if (property.Owner != null || property.Cost > this.Balance)
                return false;

            this.Properties.Add(property);
            this.Balance -= property.Cost;
            bank.Deposit(property.Cost, "property purchase");
            property.Owner = this;
            return true;
        }

        // Deducts no more than the current balance and returns the amount actually paid (point 2).
        public int PayUpTo(int amount)
        {
            int paid = Math.Min(amount, Math.Max(0, this.Balance));
            this.Balance -= paid;
            Console.WriteLine($"{this.Name} paid ${paid} out of ${amount}.");
            return paid;
        }

        public void Receive(int amount)
        {
            this.Balance += amount;
            Console.WriteLine($"{this.Name} received ${amount}.");
        }

        // Clears ownership of all properties and marks the player as bankrupt (point 1).
        public void GoBankrupt()
        {
            if (this.IsBankrupt) return;
            this.IsBankrupt = true;

            foreach (var prop in this.Properties)
            {
                prop.Owner = null;
            }
            this.Properties.Clear();

            Console.WriteLine($"\n💀 {this.Name} went bankrupt! All properties returned to the bank.");
        }
    }
}
