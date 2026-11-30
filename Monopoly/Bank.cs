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

        public void CollectTax(int amount)
        {
            TotalMoney += amount;
            Console.WriteLine($"Банк получил {amount}$ в виде налогов.");
        }

        public void PaySalary(Player player, int amount)
        {
            if (TotalMoney >= amount)
            {
                TotalMoney -= amount;
                player.Receive(amount);
                Console.WriteLine($"Банк выплатил {player.Name} {amount}$.");
            }
            else
            {
                Console.WriteLine("В банке недостаточно средств для выплаты зарплаты.");
            }
        }
    }
}