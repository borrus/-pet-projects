using System;
using System.Collections.Generic;

namespace MonopolyGame
{
    public class Game
    {
        private List<Player> players;
        private Board board;
        private Bank bank;
        private readonly Func<int> rollDice;
        private readonly Action waitForRoll;

        internal IReadOnlyList<Player> Players => players;

        public Game()
        {
            rollDice = new Dice().Roll;
            waitForRoll = () => Console.ReadKey();
        }

        internal Game(List<Player> players, Board board, Bank bank, Func<int> rollDice, Action waitForRoll)
        {
            this.players = players;
            this.board = board;
            this.bank = bank;
            this.rollDice = rollDice;
            this.waitForRoll = waitForRoll;
        }

        protected virtual void ExitGame() => Environment.Exit(0);

        public void Initialize()
        {
            players = new List<Player>();

            Console.WriteLine("=== Welcome to Monopoly! ===");
            Console.Write("How many tycoons are playing today? Enter a number: ");

            while (true)
            {
                string countInput = Console.ReadLine();
                if (countInput == null)
                {
                    Console.WriteLine("\nInput stream ended. Exiting game.");
                    ExitGame();
                    return;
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
                                ExitGame();
                                return;
                            }
                        } while (string.IsNullOrWhiteSpace(name));

                        players.Add(new Player(name.Trim()));
                    }
                    break;
                }

                Console.Write("At least two players required! Try again: ");
            }

            board = new Board();
            bank = new Bank();

            Console.WriteLine("\nGame starts! May luck be with you.\n");
        }

        internal void TakeTurn(Player player)
        {
            if (player.SkipNextTurn)
            {
                Console.WriteLine($"{player.Name} skips a turn.");
                player.SkipNextTurn = false;
                return;
            }

            Console.WriteLine($"\n--- {player.Name}'s turn ---");
            Console.WriteLine($"Balance: {player.Balance}$");

            int index = 1;
            foreach (var prop in player.Properties)
            {
                Console.WriteLine($" {index}) Name: {prop.Name}, Rent: {prop.Rent}\n");
                ++index;
            }

            Console.WriteLine("Press any key to roll the dice...");
            waitForRoll();

            int steps = rollDice();
            Console.WriteLine($"\n{player.Name} rolled {steps}.");

            bool passedStart = player.Move(steps, board.Cells.Count);
            if (passedStart)
                bank.PaySalary(player, 200);

            Cell currentCell = board.GetCell(player.Position);
            Console.WriteLine($"{player.Name} moves to: {currentCell.Name}.");

            currentCell.OnLand(player, bank);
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

                    TakeTurn(player);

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
