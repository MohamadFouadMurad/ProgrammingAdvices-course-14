using System;

namespace _12_Operators
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //AssignmentOperators();

            //ArithmeticOperators();

            RelationalOperators();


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

        static void ArithmeticOperators()
        {
            int x = 5;
            int y = 10;
            int z = x + y;
            Console.WriteLine($"z = x + y -> {z}");

            Console.WriteLine($"6 + 3   = {6 + 3}");
            Console.WriteLine($"10 - 6  = {10 - 6}");
            Console.WriteLine($"4 * 2   = {4 * 2}");
            Console.WriteLine($"10 / 5  = {10 / 5}");
            Console.WriteLine($"16 % 3  = {16 % 3}");

            Console.WriteLine($"5 / 2   = {5 / 2}");
            Console.WriteLine($"5.0 / 2 = {5.0 / 2}");
            Console.WriteLine($"5.5 % 2 = {5.5 % 2}");
        }

        static void RelationalOperators()
        {
            Console.WriteLine($"6 == 4   -> {6 == 4}");
            Console.WriteLine($"3 > 1    -> {3 > 1}");
            Console.WriteLine($"5 < 3    -> {5 < 3}");
            Console.WriteLine($"4 >= 4   -> {4 >= 4}");
            Console.WriteLine($"5 <= 3   -> {5 <= 3}");
            Console.WriteLine($"10 != 2  -> {10 != 2}");
            Console.WriteLine($"\"C#\" == \"C#\" -> {"C#" == "C#"}");
        }
    }
}
