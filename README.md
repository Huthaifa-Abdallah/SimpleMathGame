# Guess the Number

A C# console game where you try to guess a randomly selected number from **1 to 100** in at most **six valid attempts**.

## How to play

Enter an integer when prompted. After each incorrect guess, the game tells you whether the secret number is higher or lower. Invalid input and numbers outside the range do not use an attempt. The console displays a colored win or loss screen at the end.

## Run the game

The project targets **.NET Framework 4.7.2**.

1. On Windows, install Visual Studio with .NET desktop development support and the .NET Framework 4.7.2 targeting pack.
2. Open `SimpleMathGame.sln`.
3. Build and run the project.

The game logic and console helpers are in `Program.cs`.
