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
            Console.WriteLine($"{player.Name} попал в лапы налоговой инспекции ({this.Name})!");
            Console.WriteLine($"Инспектор строго смотрит на вас и требует {this.TaxAmount}$. Сопротивление бесполезно.");

            player.Pay(this.TaxAmount);
            bank.CollectTax(this.TaxAmount);

            Console.WriteLine($"Государство благодарит {player.Name} за вклад в развитие инфраструктуры. До свидания!");
        }
    }
}