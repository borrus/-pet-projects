namespace MonopolyGame;

public class Bank
{
    public int TotalMoney { get; private set; }

    public Bank(int initialMoney)
    {
        TotalMoney = initialMoney;
    }

    public void Deposit(int amount)
    {
        if (amount <= 0) return;
        TotalMoney += amount;
    }

    public void PaySalary(Player player, int amount)
    {
        if (amount <= 0) return;
        TotalMoney -= amount;
        player.Receive(amount, this);
    }
}
