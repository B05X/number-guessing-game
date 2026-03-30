using System;

namespace number_guessing_game
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=============================================");
            Console.WriteLine("     WELCOME TO THE NUMBER GUESSING GAME ");
            Console.WriteLine("=============================================");
            Console.WriteLine();
            Console.WriteLine("Try to guess the number between 1 and 100.");
            Console.WriteLine("I will tell you if your guess is too high or too low.");
            Console.WriteLine();

            Random rnd = new Random();
            int zahlRandom = rnd.Next(1, 101);

            while (true)
            {
                Console.Write("Enter a number: ");
                int zahl = int.Parse(Console.ReadLine());

                if (zahl == zahlRandom)
                {
                    break;
                }
                else if (zahl < zahlRandom)
                {
                    Console.WriteLine("The number is too low.");
                }
                else
                {
                    Console.WriteLine("The number is too high.");
                }
            }

            Console.WriteLine();
            Console.WriteLine($"Congratulations! You guessed the number! The Number was {zahlRandom}");
        }
    }
}