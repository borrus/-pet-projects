# MonopolyGame

Console Monopoly game on C# / .NET. Two or more players move around the board, buy properties, pay rent, taxes and fines. The last non-bankrupt player wins.

## Build and run

Install the .NET 8 SDK and run these commands from the repository root. Use an interactive terminal to play.

```bash
dotnet build Monopoly/MonopolyToDo.csproj
dotnet test Monopoly.Tests/MonopolyGame.Tests.csproj
dotnet run --project Monopoly/MonopolyToDo.csproj
```

## How to play

1. At startup enter the number of players (at least 2) and their names.
2. On your turn press any key to roll two dice.
3. Landing on a cell triggers its effect:
   - **Start** — crossing or landing exactly on Start pays one $200 bonus from the bank.
   - **Property** — buy it with `+` (if unowned and you can afford it), or pay rent if it belongs to someone else.
   - **Tax** — pay the tax amount.
   - **Chance** — random event: found wallet, fine, thrown back to Start, or traffic jam (skip next turn).
   - **Jail** — skip one turn.
4. Skipping a turn means the player rolls the dice again on the following turn.

## Core Rules

- **Rent Destination**: Rent is paid directly from the landing player to the property owner (player-to-player). The bank is not involved in this transaction.
- **Bankruptcy**: A player goes bankrupt if they cannot pay the full required amount (rent, tax, or fine). The amount they *can* pay is transferred to the creditor (or bank), and the player is eliminated.
- **Property Fate**: When a player goes bankrupt, all their properties immediately have their `Owner` reset to `null`. They become unowned and can be bought by any remaining player who lands on them.
- **Start Bonus**: Crossing Start gives $200 from the bank. If a player crosses Start and then draws a Chance card that sends them back to Start, they receive another $200 (total $400 for that turn).

## Money flow rule

`Bank.TotalMoney` tracks the money the bank receives and pays out.

- **Taxes and fines** — the player pays what is actually available (`Player.PayUpTo`). The bank receives only that amount. If the paid amount is less than required — underpayment, and the player goes bankrupt.
- **Property purchase** — the price moves from the player's wallet to the bank via `Bank.Deposit`.
- **Rent** — player → player, the bank is not involved. The creditor receives the amount actually paid. If it is less than the rent — underpayment, the debtor goes bankrupt.
- **Start bonus and Chance winnings** — the bank pays the player through `Bank.PaySalary`. If the bank lacks funds, nothing is paid.
- **Full payment and zero balance** — if the player paid the full amount and the balance is exactly `0`, this is **not** bankruptcy.
