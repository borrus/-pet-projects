using System;

namespace MonopolyGame
{
    public abstract class Cell
    {
        public string Name { get; set; }

        public Cell(string name)
        {
            Name = name;
        }

        public abstract void OnLand(Player player, Bank bank);
    }
}
