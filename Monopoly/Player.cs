namespace MonopolyGame;

public class Player
{
    public string Name { get; }
    public int Balance { get; private set; }
    public int Position { get; private set; }
    public bool IsBankrupt { get; private set; }

    public Player(string name, int startBalance)
    {
        Name = name;
        Balance = startBalance;
        Position = 0;
        IsBankrupt = false;
    }

    // Единая точка входа для списания денег
    public void PayUpTo(int amount, Bank bank)
    {
        if (amount <= 0) return;

        int paid = Math.Min(amount, Balance);
        Balance -= paid;
        bank.Deposit(paid);

        if (Balance == 0)
        {
            MarkBankrupt();
        }
    }

    // Единая точка входа для получения денег
    public void Receive(int amount, Bank bank)
    {
        if (amount <= 0) return;
        Balance += amount;
        bank.Withdraw(amount); // если у банка такой метод есть; иначе — см. Bank.cs
    }

    // Покупка недвижимости — деньги идут через PayUpTo, а не через -=
    public bool BuyProperty(PropertyCell property, Bank bank)
    {
        if (property.IsOwned || Balance < property.Cost)
            return false;

        PayUpTo(property.Cost, bank);
        property.Owner = this;
        return true;
    }

    // Внутренние методы для смены состояния — архитектура та же,
    // просто теперь изменения идут через явные точки входа
    internal void MoveTo(int position) => Position = position;
    internal void MarkBankrupt() => IsBankrupt = true;
}
