using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace GuessNumber
{
    internal class Program
    {
        private const int MinValue = 1;
        private const int MaxValue = 100;
        private const int MaxAttempts = 6;

        private static readonly Random Rng = new Random();

        static void Main(string[] args)
        {
            ResetColors();
            PrintWelcomeMessage();
            PlayGame();
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
            ResetColors();
        }


        static void PrintWelcomeMessage()
        {
            Console.WriteLine("Guess the Number");
            Console.WriteLine($"I'm thinking of a number between {MinValue} and {MaxValue}.");
            Console.WriteLine($"You have {MaxAttempts} attempts. After each guess, I'll tell you if the secret number is higher or lower.\n");
        }

        static void PlayGame()
        {
            int secret = Rng.Next(MinValue, MaxValue + 1);
            int attempts = 0;
            bool won = false;

            while (attempts < MaxAttempts && !won)
            {
                if (!TryReadGuess(attempts + 1, out int guess))
                {
                    WriteInfo("Invalid input. Please enter an integer.", ConsoleColor.Yellow);
                    continue;
                }

                if (guess < MinValue || guess > MaxValue)
                {
                    WriteInfo($"Out of range! Enter a number between {MinValue} and {MaxValue}.", ConsoleColor.Yellow);
                    continue;
                }

                attempts++;

                if (guess == secret)
                {
                    ShowWinScreen(secret, attempts);
                    won = true;
                }
                else
                {
                    PrintHint(guess, secret);
                }
            }

            if (!won)
                ShowLoseScreen(secret);
        }


        static bool TryReadGuess(int attemptNumber, out int guess)
        {
            Console.Write($"Attempt {attemptNumber}/{MaxAttempts} - Enter your guess: ");
            string input = Console.ReadLine();
            return int.TryParse(input, out guess);
        }

        static void PrintHint(int guess, int secret)
        {
            if (guess < secret)
                WriteInfo("Too low → try a higher number.", ConsoleColor.Cyan);
            else
                WriteInfo("Too high → try a lower number.", ConsoleColor.Cyan);
        }

        static void ShowWinScreen(int secret, int attempts)
        {
            SetScreen(ConsoleColor.Green, ConsoleColor.Black);
            Console.WriteLine("Correct!");
            Console.WriteLine($"You guessed the number {secret} in {attempts} attempt(s).");
        }

        static void ShowLoseScreen(int secret)
        {
            SetScreen(ConsoleColor.DarkRed, ConsoleColor.White);
            Console.WriteLine(" Out of attempts!");
            Console.WriteLine($"The secret number was: {secret}");
        }


        static void WriteInfo(string message, ConsoleColor color)
        {
            var old = Console.ForegroundColor;
            Console.ForegroundColor = color;
            Console.WriteLine(message);
            Console.ForegroundColor = old;
        }

        static void SetScreen(ConsoleColor background, ConsoleColor foreground)
        {
            Console.BackgroundColor = background;
            Console.ForegroundColor = foreground;
            Console.Clear();
        }

        static void ResetColors()
        {
            Console.BackgroundColor = ConsoleColor.Black;
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.Clear();
        }
    }
}