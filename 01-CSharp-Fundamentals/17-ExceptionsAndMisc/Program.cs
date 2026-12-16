using System;

namespace _17_ExceptionsAndMisc
{
    internal class Program
    {
        static void Main(string[] args)
        {
            TryCatchExample();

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
    }
}
