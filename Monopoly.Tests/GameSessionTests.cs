using System.Collections.Generic;
using Xunit;

namespace MonopolyGame.Tests
{
    public class GameSessionTests
    {
        [Fact]
        public void Initialize_RepromptsForBlankNameAndRegistersBothPlayers()
        {
            using var console = new ConsoleScope("2\n   \n  Alice  \nBob\n");
            var game = new Game();

            game.Initialize();

            Assert.Equal(2, console.Output.Split("Enter player 1 name:").Length - 1);
            Assert.Collection(game.Players,
                first => Assert.Equal("Alice", first.Name),
                second => Assert.Equal("Bob", second.Name));
        }

        [Fact]
        public void Start_ReleasedPropertyCanBeBoughtBeforeLastSolventPlayerWins()
        {
            var alice = new Player("Alice") { Balance = 241 };
            var bob = new Player("Bob");
            var carol = new Player("Carol") { Balance = 205 };
            var players = new List<Player> { alice, bob, carol };
            var board = new Board();
            var declinedStreet = Assert.IsType<PropertyCell>(board.GetCell(4));
            var purchasedStreet = Assert.IsType<PropertyCell>(board.GetCell(8));

            // Round 1: Alice declines street 4; Bob and Carol each pay 200 in tax.
            // Round 2: Alice buys street 8; the others decline street 4.
            // Round 3: tax bankrupts Alice; Bob buys her street and Carol owes him rent.
            var rolls = new Queue<int>(new[] { 4, 2, 2, 4, 2, 2, 4, 4, 4 });
            using var console = new ConsoleScope("\n+\n\n\n+\n");
            var game = new Game(players, board, new Bank(), rolls.Dequeue, () => { });

            game.Start();

            Assert.Empty(rolls);
            Assert.Null(declinedStreet.Owner);
            Assert.Contains("Alice walked past.", console.Output);
            Assert.Contains($"Alice now owns {purchasedStreet.Name}!", console.Output);
            Assert.True(alice.IsBankrupt);
            Assert.Empty(alice.Properties);
            Assert.Same(bob, purchasedStreet.Owner);
            Assert.Same(purchasedStreet, Assert.Single(bob.Properties));
            Assert.True(carol.IsBankrupt);
            Assert.False(bob.IsBankrupt);
            Assert.Equal(1125, bob.Balance); // 1500 - 200 tax - 180 purchase + 5 rent
            Assert.Contains("Winner: Bob!", console.Output);
        }
    }
}
