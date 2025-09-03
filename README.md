# Guess the Number (C# Console)

A simple console game: the computer picks a random number (1–100).
You have 6 attempts. After each guess, you get a hint (Higher/Lower).
Win = green screen. Lose = red screen.

## Features
- Random number with `System.Random`
- Input validation (`int.TryParse`)
- Attempts limit (6)
- Colorful feedback (`Console.BackgroundColor` / `Console.Clear()`)

## How to Run
1. Open the solution in Visual Studio (or `dotnet run` if using .NET SDK).
2. Build & Run.

## Structure
- `Program.cs`  
  - `PrintWelcomeMessage()`
  - `PlayGame()`
  - `TryReadGuess(...)`
  - `PrintHint(...)`
  - `ShowWinScreen(...)`
  - `ShowLoseScreen(...)`
  - `ResetColors(), SetScreen(...), WriteInfo(...)`

## License
MIT
