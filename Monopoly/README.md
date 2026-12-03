# MonopolyGame

Console Monopoly game on C# / .NET. Two or more players move around the board, buy properties, pay rent, taxes and fines. The last non-bankrupt player wins.

## Requirements

- .NET 8 SDK (or whatever `TargetFramework` is set in `MonopolyGame.csproj`)
- Console that supports interactive input (`Console.ReadKey`, `Console.ReadLine`)

## Build and run

```bash
dotnet build MonopolyGame.sln
dotnet run --project MonopolyGame
```

## Run tests

```bash
dotnet test MonopolyGame.Tests.csproj
```

## How to play

1. At startup enter the number of players (at least 2) and their names.
2. On your turn press any key to roll two dice.
3. Landing on a cell triggers its effect:
   - **Start** — no effect on landing. Passing Start pays a $200 bonus from the bank.
   - **Property** — buy it for `+` (if unowned and you can afford it), or pay rent if it belongs to someone else.
   - **Tax** — pay the tax amount.
   - **Chance** — random event: found wallet, fine, thrown back to Start, or traffic jam (skip next turn).
   - **Jail** — skip one turn.
4. Skipping a turn means the next turn the player rolls the dice again.
5. A player goes bankrupt when they cannot pay a required amount in full. Their properties return to the bank and can be bought by others.
6. The last remaining non-bankrupt player wins.

## Money flow rule

The bank acts as a single ledger. Every transaction goes through it and is reflected in `Bank.TotalMoney`.

- **Taxes and fines** — the player pays what is actually available (`Player.PayUpTo`). The bank receives only that amount. If the paid amount is less than required — underpayment, and the player goes bankrupt.
- **Property purchase** — the price moves from the player's wallet to the bank via `Bank.Deposit`.
- **Rent** — player → player, the bank is not involved. The creditor receives the amount actually paid. If it is less than the rent — underpayment, the debtor goes bankrupt.
- **Start bonus and Chance winnings** — the bank pays the player through `Bank.PaySalary`. If the bank lacks funds, nothing is paid.
- **Full payment and zero balance** — if the player paid the full amount and the balance is exactly `0`, this is **not** bankruptcy.
- **Bankruptcy** — every property the player owns has its `Owner` reset to `null`, `Player.Properties` is cleared. The underpayment is not collected, and the bank's ledger is not credited.

## Project structure

| File | Purpose |
|---|---|
| `Game.cs` | Entry point, player setup, main turn loop, bankruptcy resolution |
| `Board.cs` | Board layout (list of cells) |
| `Cell.cs` | Abstract base for all cells (`Name`, `OnLand(Player, Bank)`) |
| `StartCell.cs` | Start cell |
| `PropertyCell.cs` | Property cell: purchase, rent, ownership |
| `TaxCell.cs` | Tax and fine cell |
| `ChanceCell.cs` | Random event cell |
| `JailCell.cs` | Jail cell (skip next turn) |
| `Player.cs` | Player state: balance, position, owned properties, bankruptcy |
| `Bank.cs` | Bank ledger: deposits, taxes, salary payouts |
| `Dice.cs` | Two-dice roll |

## Rules for the developer

- **Console messages are in English.** Code comments are in English.
- **`PropertyCell.cs` must be stored in UTF-8.** If you edit it on Windows, make sure your editor does not save it in Windows-1251.
- **`Player.SkipNextTurn` is the single flag for skipping a turn.** Do not reintroduce `IsInJail`: both jail and traffic jam use `SkipNextTurn`, and `Game.Start` prints one unified message ("skips a turn") for both.
- **`Console.ReadLine()` returning `null` means the input stream has ended.** `Game.Initialize` terminates the game in that case (`ExitGame`), and repeats the prompt for blank or whitespace-only names.
- **Money changes must go through `Player.PayUpTo` / `Player.Receive` / `Bank.Deposit` / `Bank.PaySalary`.** Do not subtract from `Balance` directly outside these methods.

## Changes in this version

1. **Release properties on bankruptcy** — `Player.GoBankrupt()` resets `Owner = null` for every property of the bankrupt player and clears `Player.Properties`. The next player can buy a released property through the normal purchase flow.
2. **Unified money rule** — see “Money flow rule” above. Rent, taxes and fines transfer only what the debtor can actually pay; underpayment triggers bankruptcy; the bank's ledger is the single source of truth for bank-side money.
3. **`PropertyCell.cs` saved in UTF-8** — Russian text in the original was misencoded (Windows-1251 in a UTF-8-configured project). All console messages in this file are now in English and the file is UTF-8.
4. **Traffic jam vs. jail** — both are expressed with `Player.SkipNextTurn`, not `IsInJail`. `Game.Start` prints a single “skips a turn” message and clears the flag, so the player rolls dice on the following turn.
5. **Robust input handling** — `Game.Initialize` terminates the game on `null` from `Console.ReadLine()`, re-prompts for blank names, and no longer contains the redundant `Properties == null` check inside `foreach`.
