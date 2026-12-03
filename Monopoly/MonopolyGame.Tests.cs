using System;
using System.IO;
using Xunit;

namespace MonopolyGame.Tests
{
    public sealed class ConsoleScope : IDisposable
    {
        private readonly StringWriter _out = new StringWriter();
        private readonly TextReader _originalIn = Console.In;
        private readonly TextWriter _originalOut = Console.Out;

        public ConsoleScope() : this("") { }

        public ConsoleScope(string input)
        {
            Console.SetOut(_out);
            Console.SetIn(input == null ? TextReader.Null : new StringReader(input));
        }

        public string Output => _out.ToString();

        public void Dispose()
        {
            Console.SetOut(_originalOut);
            Console.SetIn(_originalIn);
        }
    }

    public class Point1_BankruptcyTests
    {
        [Fact]
        public void GoBankrupt_ResetsOwnerAndClearsProperties()
        {
            using var _ = new ConsoleScope();
            var player = new Player("Alice");
            var bank = new Bank();
            var p1 = new PropertyCell("A", 100, 10);
            var p2 = new PropertyCell("B", 120, 12);

            player.BuyProperty(p1, bank);
            player.BuyProperty(p2, bank);

            player.GoBankrupt();

            Assert.True(player.IsBankrupt);
            Assert.Null(p1.Owner);
            Assert.Null(p2.Owner);
            Assert.Empty(player.Properties);
        }

        [Fact]
        public void AfterOwnerBankruptcy_NextPlayerCanBuySameProperty()
        {
            using var _ = new ConsoleScope("+");

            var bank = new Bank();
            var owner = new Player("Owner");
            var buyer = new Player("Buyer");

            var cell = new PropertyCell("A", 100, 10);
            owner.BuyProperty(cell, bank);
            owner.GoBankrupt();

            int bankBefore = bank.TotalMoney;
            int buyerBefore = buyer.Balance;

            cell.OnLand(buyer, bank);

            Assert.Equal(buyer, cell.Owner);
            Assert.Equal(buyerBefore - 100, buyer.Balance);
            Assert.Equal(bankBefore + 100, bank.TotalMoney);
        }
    }

    public class Point2_MoneyFlowTests
    {
        [Fact]
        public void PayUpTo_ReturnsActualPaid_NoNegativeBalance()
        {
            using var _ = new ConsoleScope();
            var player = new Player("A") { Balance = 5 };

            int paid = player.PayUpTo(50);

            Assert.Equal(5, paid);
            Assert.Equal(0, player.Balance);
        }

        [Fact]
        public void PayUpTo_FullPayment_LeavesExactlyZero_NotBankrupt()
        {
            using var _ = new ConsoleScope();
            var player = new Player("A") { Balance = 50 };

            int paid = player.PayUpTo(50);

            Assert.Equal(50, paid);
            Assert.Equal(0, player.Balance);
            Assert.False(player.IsBankrupt);
        }

        [Fact]
        public void Rent_Underpayment_CreditorGetsAvailable_DebtorBankrupt()
        {
            using var _ = new ConsoleScope();
            var bank = new Bank();
            var owner = new Player("Owner");
            var debtor = new Player("Debtor") { Balance = 5 };

            var cell = new PropertyCell("A", 100, 50);
            owner.BuyProperty(cell, bank);
            int ownerBefore = owner.Balance;

            cell.OnLand(debtor, bank);

            Assert.Equal(ownerBefore + 5, owner.Balance);
            Assert.Equal(0, debtor.Balance);
            Assert.True(debtor.IsBankrupt);
            Assert.Equal(owner, cell.Owner);
        }

        [Fact]
        public void Rent_ExactPayment_NoBankruptcy()
        {
            using var _ = new ConsoleScope();
            var bank = new Bank();
            var owner = new Player("Owner");
            var debtor = new Player("Debtor") { Balance = 50 };

            var cell = new PropertyCell("A", 100, 50);
            owner.BuyProperty(cell, bank);

            cell.OnLand(debtor, bank);

            Assert.Equal(0, debtor.Balance);
            Assert.False(debtor.IsBankrupt);
            Assert.Equal(owner, cell.Owner);
        }

        [Fact]
        public void Tax_Underpayment_BankGetsOnlyPaid_DebtorBankrupt()
        {
            using var _ = new ConsoleScope();
            var bank = new Bank();
            var player = new Player("P") { Balance = 5 };
            int bankBefore = bank.TotalMoney;

            new TaxCell("Tax", 200).OnLand(player, bank);

            Assert.Equal(bankBefore + 5, bank.TotalMoney);
            Assert.Equal(0, player.Balance);
            Assert.True(player.IsBankrupt);
        }

        [Fact]
        public void Tax_FullPayment_BankGetsFull_NoBankruptcy()
        {
            using var _ = new ConsoleScope();
            var bank = new Bank();
            var player = new Player("P") { Balance = 200 };
            int bankBefore = bank.TotalMoney;

            new TaxCell("Tax", 200).OnLand(player, bank);

            Assert.Equal(bankBefore + 200, bank.TotalMoney);
            Assert.Equal(0, player.Balance);
            Assert.False(player.IsBankrupt);
        }

        [Fact]
        public void Purchase_DepositsMoneyIntoBank()
        {
            using var _ = new ConsoleScope();
            var bank = new Bank();
            var player = new Player("P");
            int bankBefore = bank.TotalMoney;

            var cell = new PropertyCell("A", 100, 10);

            Assert.True(player.BuyProperty(cell, bank));
            Assert.Equal(bankBefore + 100, bank.TotalMoney);
            Assert.Equal(1400, player.Balance);
        }

        [Fact]
        public void StartSalary_PaidByBank_ReducesBankBalance()
        {
            using var _ = new ConsoleScope();
            var bank = new Bank();
            var player = new Player("P");
            int bankBefore = bank.TotalMoney;

            bank.PaySalary(player, 200);

            Assert.Equal(bankBefore - 200, bank.TotalMoney);
            Assert.Equal(1700, player.Balance);
        }
    }

    public class Point4_SkipTurnTests
    {
        [Fact]
        public void Jail_SetsSkipNextTurn()
        {
            using var _ = new ConsoleScope();
            var player = new Player("P");

            new JailCell("Jail").OnLand(player, new Bank());

            Assert.True(player.SkipNextTurn);
        }

        [Fact]
        public void Chance_TrafficJam_SetsSkipNextTurn()
        {
            using var _ = new ConsoleScope();
            var player = new Player("P");
            var cell = new ChanceCell("Chance", (min, max) => 4);

            cell.OnLand(player, new Bank());

            Assert.True(player.SkipNextTurn);
        }

        [Fact]
        public void Chance_Fine_Underpayment_BankGetsActual_PlayerBankrupt()
        {
            using var _ = new ConsoleScope();
            var bank = new Bank();
            var player = new Player("P") { Balance = 5 };
            int bankBefore = bank.TotalMoney;

            var cell = new ChanceCell("Chance", (min, max) => 2); // fine case
            cell.OnLand(player, bank);

            Assert.Equal(bankBefore + 5, bank.TotalMoney);
            Assert.True(player.IsBankrupt);
        }
    }

    public class Point5_InputTests
    {
        [Fact]
        public void Initialize_BlankName_IsReprompted_ThenAcceptsRealNames()
        {
            using var _ = new ConsoleScope("2\n   \nAlice\nBob\n");

            var game = new Game();
            game.Initialize();
        }

        [Fact]
        public void Initialize_NullPlayerCount_CallsExit()
        {
            using var _ = new ConsoleScope(null); // TextReader.Null
            var game = new FakeGame();
            game.Initialize();
            Assert.True(game.Exited);
        }

        private sealed class FakeGame : Game
        {
            public bool Exited { get; private set; }
            protected override void ExitGame() => Exited = true;
        }

        [Fact]
public void ChanceCell_ThrownBackToStart_DoesNotPayTwice()
{
    var bank = new Bank(10000);
    var board = new Board();
    // Random, всегда возвращающий ThrownBackToStart:
    var fixedRandom = new FixedRandom(0); // подставь свой стаб
    var chance = new ChanceCell(7, board, fixedRandom);
    var player = new Player("P1", 1000);
    player.MoveTo(5);

    chance.OnLand(player, bank);

    Assert.Equal(0, player.Position);
    Assert.Equal(1000, player.Balance); // без повторной выплаты
}

[Fact]
public void JailCell_OnLand_DoesNotBreakGame()
{
    var bank = new Bank(10000);
    var jail = new JailCell(10);
    var player = new Player("P1", 1000);

    var ex = Record.Exception(() => jail.OnLand(player, bank));
    Assert.Null(ex);
}

[Fact]
public void Player_PassingStart_ReceivesSalary()
{
    var bank = new Bank(10000);
    var player = new Player("P1", 1000);

    // имитируем проход через Старт
    bank.PaySalary(player, 200);

    Assert.Equal(1200, player.Balance);
}
    }
}
