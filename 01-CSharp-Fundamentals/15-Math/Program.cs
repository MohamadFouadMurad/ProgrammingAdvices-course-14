using System;

namespace _15_Math
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MathOperations();

            Console.ReadKey();
        }


        static void MathOperations()
        {
            // 1. Basic Comparison & Absolute Value
            Console.WriteLine($"Max of 5, 10: {Math.Max(5, 10)}");
            Console.WriteLine($"Min of 5, 10: {Math.Min(5, 10)}");
            Console.WriteLine($"Abs of -4.7: {Math.Abs(-4.7)}");

            // 2. Powers & Roots
            Console.WriteLine($"Pow (2^3): {Math.Pow(2, 3)}");
            Console.WriteLine($"Sqrt of 64: {Math.Sqrt(64)}");

            // 3. Rounding Methods
            Console.WriteLine($"Round of 9.99: {Math.Round(9.99)}");
            Console.WriteLine($"Round of 3.14159 (2 decimals): {Math.Round(3.14159, 2)}");
            Console.WriteLine($"Ceiling of 4.2 (round up): {Math.Ceiling(4.2)}");
            Console.WriteLine($"Floor of 4.9 (round down): {Math.Floor(4.9)}");

            // 4. Trigonometric Functions (Angles in Radians)
            double angleInRadians = Math.PI / 6; // 30 degrees in radians
            Console.WriteLine($"Sin(PI/6): {Math.Sin(angleInRadians)}");
            Console.WriteLine($"Cos(PI/6): {Math.Cos(angleInRadians)}");
            Console.WriteLine($"Tan(PI/4): {Math.Tan(Math.PI / 4)}");

            // 5. Logarithmic & Exponential Functions
            Console.WriteLine($"Log (Natural ln of e): {Math.Log(Math.E)}");
            Console.WriteLine($"Log10 of 1000: {Math.Log10(1000)}");
            Console.WriteLine($"Exp (e^2): {Math.Exp(2)}");
        }

    }
}
