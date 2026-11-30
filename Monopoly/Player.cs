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
        public bool IsInJail { get; set; } // New Property

        public Player(string name)
        {
            Name = name;
            Balance = 1500;
            Position = 0;
            Properties = new List<PropertyCell>();
            IsBankrupt = false;
            IsInJail = false;
        }

        public void Move(int steps, int boardSize)
        {
            if (this.Position + steps >= boardSize)
            {
                this.Receive(200);
            }

            this.Position = (this.Position + steps) % boardSize;
        }

        public void BuyProperty(PropertyCell property)
        {
            if (property.Cost > this.Balance || property.Owner != null)
            {
                return;
            }

            this.Properties.Add(property);
            this.Balance -= property.Cost;
            property.Owner = this;
        }

        public void Pay(int amount)
        {
            this.Balance -= amount;

            Console.WriteLine($"{this.Name} заплатил(а) {amount}$.");
        }

        public void Receive(int amount)
        {
            this.Balance += amount;

            Console.WriteLine($"{this.Name} получил(а) {amount}$.");
        }
    }
}