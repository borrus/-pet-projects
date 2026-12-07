using System.Collections.Generic;
using Xunit;

namespace MonopolyGame.Tests
{
    public class GameTurnTests
    {
        [Theory]
        [InlineData(2, 0)]
        [InlineData(3, 1)]
        public void ReachingOrCrossingStart_PaysExactlyOneBonus(int steps, int expectedPosition)
        {
            using var console = new ConsoleScope();
            var board = new Board();
            var bank = new Bank();
            var player = new Player("Alice") { Position = board.Cells.Count - 2 };
            var game = new Game(new List<Player> { player }, board, bank, () => steps, () => { });
            int playerBefore = player.Balance;
            int bankBefore = bank.TotalMoney;

            game.TakeTurn(player);

            Assert.Equal(expectedPosition, player.Position);
            Assert.Equal(playerBefore + 200, player.Balance);
            Assert.Equal(bankBefore - 200, bank.TotalMoney);
        }

        [Fact]
        public void CrossingStartAndDrawingReturnToStart_PaysTwoBonusesInOneTurn()
        {
            using var console = new ConsoleScope();
            var board = new Board();
            board.Cells[3] = new ChanceCell("Chance", (min, max) => 3);
            var bank = new Bank();
            var player = new Player("Alice") { Position = board.Cells.Count - 1 };
            var game = new Game(new List<Player> { player }, board, bank, () => 4, () => { });
            int playerBefore = player.Balance;
            int bankBefore = bank.TotalMoney;

            game.TakeTurn(player);

            Assert.Equal(0, player.Position);
            Assert.Equal(playerBefore + 400, player.Balance);
            Assert.Equal(bankBefore - 400, bank.TotalMoney);
        }

        [Theory]
        [InlineData(3)] // Traffic jam on the first Chance cell.
        [InlineData(5)] // The first Jail cell.
        public void SkipEvent_SkipsOnlyTheNextTurn_ThenRollsAgain(int firstRoll)
        {
            using var console = new ConsoleScope();
            var board = new Board();
            board.Cells[3] = new ChanceCell("Chance", (min, max) => 4);
            var player = new Player("Alice");
            var rolls = new Queue<int>(new[] { firstRoll, 3 });
            int prompts = 0;
            var game = new Game(new List<Player> { player }, board, new Bank(), rolls.Dequeue, () => prompts++);

            game.TakeTurn(player);
            Assert.True(player.SkipNextTurn);
            Assert.Equal(firstRoll, player.Position);

            game.TakeTurn(player);
            Assert.False(player.SkipNextTurn);
            Assert.Equal(firstRoll, player.Position);
            Assert.Single(rolls);
            Assert.Equal(1, prompts);

            game.TakeTurn(player);
            Assert.Equal(firstRoll + 3, player.Position);
            Assert.Empty(rolls);
            Assert.Equal(2, prompts);
        }
    }
}
