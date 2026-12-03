# MonopolyGame

Console Monopoly game on C# / .NET. Two or more players move around the board, buy properties, pay rent, taxes and fines. The last non-bankrupt player wins.

## Requirements

- .NET 8 SDK (or whatever `TargetFramework` is set in `MonopolyToDo.csproj`)
- Console that supports interactive input (`Console.ReadKey`, `Console.ReadLine`)

## Build and run

```bash
dotnet build MonopolyToDo.csproj
dotnet run --project MonopolyToDo.csproj
