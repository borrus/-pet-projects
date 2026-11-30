using System;
using System.Collections.Generic;

namespace MonopolyGame
{
    public class Game
    {
        private List<Player> players;
        private Board board;
        private Bank bank;
        private Dice dice;

        public void Initialize()
        {
            players = new List<Player>();

            Console.WriteLine("=== Добро пожаловать в Монополию! ===");
            Console.Write("Сколько магнатов будет играть сегодня? Введите число: ");

            int playerCount;
            while (!int.TryParse(Console.ReadLine(), out playerCount) || playerCount < 2)
            {
                Console.Write("Нужно хотя бы два игрока! Попробуйте еще раз: ");
            }

            for (int i = 1; i <= playerCount; i++)
            {
                Console.Write($"Введите имя игрока {i}: ");
                string name = Console.ReadLine();
                players.Add(new Player(name));
            }

            board = new Board();
            bank = new Bank();
            dice = new Dice();

            Console.WriteLine("\nИгра начинается! Да пребудет с вами удача.\n");
        }

        public void Start()
        {
            bool gameOver = false;

            while (!gameOver)
            {
                foreach (var player in players)
                {
                    if (player.IsBankrupt)
                        continue;

                    if (player.IsInJail)
                    {
                        Console.WriteLine($"{player.Name} сидит в тюрьме и пропускает ход.");
                        player.IsInJail = false;
                        continue;
                    }

                    Console.WriteLine($"\n--- Ход игрока {player.Name} ---");
                    Console.WriteLine($"Ваш баланс: {player.Balance}$");
                    Console.WriteLine("Нажмите любую клавишу, чтобы бросить кубики...");


                    int index = 1;

                    foreach (var prop in player.Properties)
                    {
                        if (player.Properties == null) return;

                        
                        Console.WriteLine($" { index}) Name: {prop.Name}, Rent: {prop.Rent}\n");
                        ++index;
                    }

                    Console.ReadKey();

                    int steps = dice.Roll();
                    Console.WriteLine($"\n{player.Name} выбросил {steps}.");

                    player.Move(steps, board.Cells.Count);



                    Cell currentCell = board.GetCell(player.Position);
                    Console.WriteLine($"{player.Name} перемещается на клетку: {currentCell.Name}.");

                    currentCell.OnLand(player, bank);

                    if (player.Balance < 0)
                    {
                        player.IsBankrupt = true;
                        Console.WriteLine($"\n💀 {player.Name} вляпался в долги и обанкротился! Банк забирает все имущество.");
                    }

                    int activePlayers = 0;
                    Player lastPlayer = null;

                    foreach (var p in players)
                    {
                        if (!p.IsBankrupt)
                        {
                            activePlayers++;
                            lastPlayer = p;
                        }
                    }

                    if (activePlayers == 1)
                    {
                        Console.WriteLine($"\n🏆 Игра окончена! Победитель: {lastPlayer.Name}!");
                        Console.WriteLine("Он скупил всю улицу и теперь диктует моду. Поздравляем!");
                        gameOver = true;
                        break;
                    }
                }
            }
        }
    }
}