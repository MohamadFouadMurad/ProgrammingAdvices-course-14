using System;

namespace _12_Operators
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //AssignmentOperators();

            //ArithmeticOperators();

            //RelationalOperators();

            //LogicalOperators();

            //UnaryOperators();

            //TernaryOperator();

            BitwiseOperators();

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

        static void LogicalOperators()
        {
            bool isTrue = true;
            bool isFalse = false;

            Console.WriteLine($"true && true   -> {isTrue && isTrue}");
            Console.WriteLine($"true && false  -> {isTrue && isFalse}");
            Console.WriteLine($"true || false  -> {isTrue || isFalse}");
            Console.WriteLine($"false || false -> {isFalse || isFalse}");
            Console.WriteLine($"!true          -> {!isTrue}");
            Console.WriteLine($"!false         -> {!isFalse}");

            int a = 10;
            int b = 20;
            Console.WriteLine($"(a < b) && (b == 20) -> {(a < b) && (b == 20)}");


            //short-Circut Evaluation
            int c1 = 1;
            Console.WriteLine(true || c1++ > 0);
            Console.WriteLine($"c1 = {c1}");

            int c2 = 1;
            Console.WriteLine(false || c2++ > 0);
            Console.WriteLine($"c2 = {c2}");

            int c3 = 1;
            Console.WriteLine(false && c3++ > 0);
            Console.WriteLine($"c3 = {c3}");

            int c4 = 1;
            Console.WriteLine(true && c4++ > 0);
            Console.WriteLine($"c4 = {c4}");

            int c5 = 1;
            Console.WriteLine(false & c5++ > 0);
            Console.WriteLine($"c5 = {c5}");
        }

        static void UnaryOperators()
        {
            int number = 10;

            Console.WriteLine($"Unary Plus (+number)  -> {+number}");
            Console.WriteLine($"Unary Minus (-number) -> {-number}");

            Console.WriteLine($"Prefix (++number)     -> {++number}");
            Console.WriteLine($"Postfix (number++)    -> {number++}");
            Console.WriteLine($"After Postfix         -> {number}");

            Console.WriteLine($"Prefix (--number)     -> {--number}");
            Console.WriteLine($"Postfix (number--)    -> {number--}");
            Console.WriteLine($"After Postfix         -> {number}");

            bool isActive = true;
            Console.WriteLine($"Logical Not (!isActive) -> {!isActive}");
        }

        static void TernaryOperator()
        {
            int number = 15;
            string result = (number % 2 == 0) ? "Even" : "Odd";
            Console.WriteLine($"{number} is {result}");

            int score = 82;
            Console.WriteLine($"Status: {(score >= 50 ? "Pass" : "Fail")}");

            int a = 10;
            int b = 25;
            int max = (a > b) ? a : b;
            Console.WriteLine($"Max value: {max}");
        }

        static void BitwiseOperators()
        {
            int a = 5; // 0101
            int b = 3; // 0011

            Console.WriteLine($"~a (~5)     -> {~a}");
            Console.WriteLine($"a & b (5&3) -> {a & b}");
            Console.WriteLine($"a | b (5|3) -> {a | b}");
            Console.WriteLine($"a ^ b (5^3) -> {a ^ b}");
            Console.WriteLine($"a << 1      -> {a << 1}");
            Console.WriteLine($"20 >> 2     -> {20 >> 2}");

            Console.WriteLine("\n--- Signed Bitwise Complement (int) ---");
            int number1 = 10;
            int result1 = ~number1;
            Console.WriteLine($"~ Bitwise Complement: {result1}");
            Console.WriteLine($"Binary Original   : {Convert.ToString(number1, 2).PadLeft(32, '0')}");
            Console.WriteLine($"Binary Complement : {Convert.ToString(result1, 2).PadLeft(32, '0')}");

            Console.WriteLine("\n--- Unsigned Bitwise Complement (uint) ---");
            uint number2 = 10;
            uint result2 = ~number2;
            Console.WriteLine($"~ Bitwise Complement: {result2}");
            Console.WriteLine($"Binary Original   : {Convert.ToString(number2, 2).PadLeft(32, '0')}");
            Console.WriteLine($"Binary Complement : {Convert.ToString(result2, 2).PadLeft(32, '0')}");
        }
    }
}
