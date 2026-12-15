using System;

namespace _14_Arrays
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ArrayBounds();

            Console.ReadKey();
        }

        static void ArrayBounds()
        {
            int[] numbers = { 1, 2, 3 };

            numbers[0] = 10;
            numbers[1] = 20;
            numbers[2] = 30;

            // Uncommenting the line below throws System.IndexOutOfRangeException at runtime:
            // numbers[3] = 40;

            Console.WriteLine($"Array Length: {numbers.Length}");
            Console.WriteLine($"Valid range of indices: 0 to {numbers.Length - 1}");
        }
    }
}