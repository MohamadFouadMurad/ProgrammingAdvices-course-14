using System;

namespace _17_ExceptionsAndMisc
{
    internal class Program
    {

        static int ReadNumberInRange(int min, int max)
        {
            int num;

            while (!int.TryParse(Console.ReadLine(), out num) || num < min || num > max)
            {
                Console.Write($"Invalid input! Please enter a number between {min} and {max}: ");
            }

            return num;
        }

        static void GuessNumberGame()
        {
            Random rand = new Random();
            byte randomNumber = (byte)rand.Next(1, 101);

            Console.Write("Please enter your guess (1 - 100): ");
            int guess = ReadNumberInRange(1, 100);
            int guesses = 1;

            while (guess != randomNumber)
            {
                if (guess > randomNumber)
                    Console.WriteLine("High guess!");
                else
                    Console.WriteLine("Low guess!");

                Console.Write("Wrong guess, please try again: ");
                guess = ReadNumberInRange(1, 100);
                guesses++;
            }

            Console.WriteLine($"\n\nCorrect! The number was {randomNumber}.");
            Console.WriteLine($"You tried {guesses} times.");
        }

        static void Main(string[] args)
        {
            //TryCatchExample();

            //RandomNumbersExample();

            GuessNumberGame();
        }

        static void TryCatchExample()
        {
            try
            {
                int[] numbers = { 1, 2, 3 };
                Console.WriteLine(numbers[10]); // Out of bounds index triggers IndexOutOfRangeException
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error caught: {e.Message}");
            }
        }

        static void RandomNumbersExample()
        {
            Random rnd = new Random();

            Console.WriteLine("4 Random integers between 10 and 19:");
            for (int i = 0; i < 4; i++)
            {
                Console.WriteLine(rnd.Next(10, 20)); // >= 10 and < 20
            }

            Console.WriteLine($"Random number (0 to 99): {rnd.Next(100)}");
            Console.WriteLine($"Random double (0.0 to 1.0): {rnd.NextDouble():F4}");
        }
    }
}
