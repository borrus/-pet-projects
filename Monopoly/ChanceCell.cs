using System;

namespace MonopolyGame
{
    public class ChanceCell : Cell
    {
        private static Random random = new Random();

        public ChanceCell(string name) : base(name) { }

        public override void OnLand(Player player, Bank bank)
        {
            Console.WriteLine($"{player.Name} наступил на клетку Шанс! Судьба готовит сюрприз...");

            int eventType = random.Next(1, 5);

            switch (eventType)
            {
                case 1:
                    Console.WriteLine("Невероятная удача! Вы нашли кошелек с 200$ прямо на асфальте. Богатым быть приятно!");
                    player.Receive(200);
                    break;
                case 2:
                    Console.WriteLine("Камеры зафиксировали, что вы перебежали дорогу на красный свет. Штраф 100$!");
                    player.Pay(100);
                    bank.CollectTax(100);
                    break;
                case 3:
                    Console.WriteLine("Вас затянуло в черную дыру и выбросило прямо на Старт! Считайте, что прошли полный круг.");
                    player.Position = 0;
                    player.Receive(200);
                    break;
                case 4:
                    Console.WriteLine("Вы застряли в пробке на целый день. Пропускаете следующий ход!");
                    player.IsInJail = true;
                    break;
            }
        }
    }
}