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

            Console.WriteLine("=== Welcome to Monopoly! ===");
            Console.Write("How many tycoons are playing today? Enter a number: ");

            while (true)
            {
                // Point 5: null means the input stream ended — exit instead of looping forever.
                string countInput = Console.ReadLine();
                if (countInput == null)
                {
                    Console.WriteLine("\nInput stream ended. Exiting game.");
                    Environment.Exit(0);
                }

                if (int.TryParse(countInput, out int pc) && pc >= 2)
                {
                    for (int i = 1; i <= pc; i++)
                    {
                        string name;
                        do
                        {
                            Console.Write($"Enter player {i} name: ");
                            name = Console.ReadLine();
                            if (name == null)
                            {
                                Console.WriteLine("\nInput stream ended. Exiting game.");
                                Environment.Exit(0);
                            }
                        } while (string.IsNullOrWhiteSpace(name)); // Point 5: retry on blank name.

                        players.Add(new Player(name.Trim()));
                    }
                    break;
                }

                Console.Write("At least two players required! Try again: ");
            }

            board = new Board();
            bank = new Bank();
            dice = new Dice();

            Console.WriteLine("\nGame starts! May luck be with you.\n");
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

                    // Point 4: single skip flag covers both jail and traffic jam.
                    if (player.SkipNextTurn)
                    {
                        Console.WriteLine($"{player.Name} skips a turn.");
                        player.SkipNextTurn = false;
                        continue;
                    }

                    Console.WriteLine($"\n--- {player.Name}'s turn ---");
                    Console.WriteLine($"Balance: {player.Balance}$");

                    // Point 5: removed the redundant "Properties == null" check — the constructor always creates the list.
                    int index = 1;
                    foreach (var prop in player.Properties)
                    {
                        Console.WriteLine($" {index}) Name: {prop.Name}, Rent: {prop.Rent}\n");
                        ++index;
                    }

                    Console.WriteLine("Press any key to roll the dice...");
                    Console.ReadKey();

                    int steps = dice.Roll();
                    Console.WriteLine($"\n{player.Name} rolled {steps}.");

                    // Point 2: start salary is paid by the bank, not added directly to the player.
                    bool passedStart = player.Move(steps, board.Cells.Count);
                    if (passedStart && !player.IsBankrupt)
                        bank.PaySalary(player, 200);

                    Cell currentCell = board.GetCell(player.Position);
                    Console.WriteLine($"{player.Name} moves to: {currentCell.Name}.");

                    currentCell.OnLand(player, bank);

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
                        Console.WriteLine($"\n🏆 Game over! Winner: {lastPlayer.Name}!");
                        gameOver = true;
                        break;
                    }
                }
            }
        }
    }
}
