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
                    Console.WriteLine($"{player.Name} вляпался в долги! Попал на чужую недвижимость ({this.Name}). Хозяин {this.Owner.Name} требует аренду в размере {this.Rent}$.");
                    player.Pay(this.Rent);
                    this.Owner.Receive(this.Rent);
                }
                else
                {
                    Console.WriteLine($"{player.Name} вернулся на свою собственность ({this.Name})и прошептал: \"Моя прелесть!\"");
                }

                return;
            }

            Console.WriteLine($"Свободная территория! {this.Name} ждет нового хозяина.");
            Console.WriteLine($"Цена вопроса: {this.Cost}$ | В вашем кошельке: {player.Balance}$");
            Console.WriteLine("Жмите '+' чтобы стать владельцем, или Enter, если вы жадный (пропуск):");

            var answer = Console.ReadLine();

            if (answer == "+")
            {
                if (this.Cost <= player.Balance)
                {
                    player.BuyProperty(this);
                    Console.WriteLine($"{player.Name} с гордостью приобрел(а) {this.Name}! Теперь тут будут элитные апартаменты.");
                }
                else
                {
                    Console.WriteLine("Налички на такую покупку не хватает.");
                }
            }
            else
            {
                Console.WriteLine($"{player.Name} прошел мимо");
            }
        }
    }
}