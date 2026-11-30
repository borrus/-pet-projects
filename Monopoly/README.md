## Money flow rule

The bank acts as a single ledger. Every transaction goes through it and is reflected in `Bank.TotalMoney`:

- **Taxes and fines**: the player pays what is actually available (`Player.PayUpTo`). The bank receives only that amount. If the paid amount is less than required — underpayment, the player goes bankrupt.
- **Property purchase**: the price moves from the player's wallet to the bank via `Bank.Deposit`.
- **Rent**: player → player, bank is not involved. The creditor receives the amount actually paid. If it is less than the rent — underpayment, the debtor goes bankrupt.
- **Start bonus and Chance winnings**: the bank pays the player through `Bank.PaySalary`. If the bank lacks funds, nothing is paid.
- **Full payment and zero balance**: if the player paid the full amount and their balance is exactly `0` — this is **not** bankruptcy.
- **Bankruptcy**: every property the player owns has its `Owner` reset to `null`, and `Player.Properties` is cleared. The underpayment is not collected, and the bank's ledger is not credited.
