namespace MonopolyGame;

public enum ChanceEvent
{
    AdvanceToGo,
    ThrownBackToStart,
    PayTax,
    ReceiveMoney
}

public class ChanceCell : Cell
{
    private readonly Random _random;
    private readonly Board _board;

    public ChanceCell(int index, Board board, Random? random = null) : base(index)
    {
        _board = board;
        _random = random ?? new Random();
    }

    public override void OnLand(Player player, Bank bank)
    {
        var events = Enum.GetValues<ChanceEvent>();
        var ev = events[_random.Next(events.Length)];

        Console.WriteLine($"{player.Name} drew Chance: {ev}");

        switch (ev)
        {
            case ChanceEvent.AdvanceToGo:
                player.MoveTo(0);
                bank.PaySalary(player, 200);
                _board.Cells[0].OnLand(player, bank); // консистентность
                break;

            case ChanceEvent.ThrownBackToStart:
                player.MoveTo(0);
                // Возврат на Старт — без повторной выплаты зарплаты.
                // Если по твоим правилам платить надо — раскомментируй строку ниже.
                // bank.PaySalary(player, 200);
                _board.Cells[0].OnLand(player, bank);
                break;

            case ChanceEvent.PayTax:
                player.PayUpTo(100, bank);
                break;

            case ChanceEvent.ReceiveMoney:
                player.Receive(50, bank);
                break;
        }
    }
}
