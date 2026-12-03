using System;

namespace MonopolyGame
{
    public class Bank
    {
        public int TotalMoney { get; set; }

        public Bank()
        {
            TotalMoney = 100000;
        }

        public void Deposit(int amount, string reason)
        {
            if (amount <= 0) return;
            TotalMoney += amount;
            Console.WriteLine($"Bank received ${amount} ({reason}).");
        }

        public void CollectTax(int amount)
        {
            Deposit(amount, "taxes");
        }

        public void PaySalary(Player player, int amount)
        {
            if (TotalMoney >= amount)
            {
                TotalMoney -= amount;
                player.Receive(amount);
                Console.WriteLine($"Bank paid {player.Name} ${amount}.");
            }
            else
            {
                Console.WriteLine("Bank has insufficient funds to pay.");
            }
        }
    }
}
