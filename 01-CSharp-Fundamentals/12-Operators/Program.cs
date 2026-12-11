using System;

namespace _12_Operators
{
    internal class Program
    {
        static void Main(string[] args)
        {
            AssignmentOperators();

            Console.ReadKey();
        }

        static void AssignmentOperators()
        {
            int x = 10;
            Console.WriteLine($"Initial x: {x}");

            x += 5;
            Console.WriteLine($"x += 5  -> {x}");

            x -= 5;
            Console.WriteLine($"x -= 5  -> {x}");

            x *= 5;
            Console.WriteLine($"x *= 5  -> {x}");

            x /= 5;
            Console.WriteLine($"x /= 5  -> {x}");

            x %= 3;
            Console.WriteLine($"x %= 3  -> {x}");

            x = 10;
            x &= 5;
            Console.WriteLine($"x &= 5  -> {x}");

            x |= 5;
            Console.WriteLine($"x |= 5  -> {x}");

            x = 10;
            x ^= 5;
            Console.WriteLine($"x ^= 5  -> {x}");

            x <<= 5;
            Console.WriteLine($"x <<= 5 -> {x}");

            x >>= 5;
            Console.WriteLine($"x >>= 5 -> {x}");

            Func<int, int> square = n => n * n;
            Console.WriteLine($"Lambda (5 => 5 * 5) -> {square(5)}");
        }
    }
}
