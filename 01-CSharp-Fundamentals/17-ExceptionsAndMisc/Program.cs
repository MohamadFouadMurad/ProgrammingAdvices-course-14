using System;

namespace _17_ExceptionsAndMisc
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //TryCatchExample();

            RandomNumbersExample();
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
