using System;
using System.Linq;

namespace _14_Arrays
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //ArrayBounds();

            //ArrayDeclaration();

            //ArrayInitialization();

            //AccessArrayElements();

            //TwoDimensionalArray();

            //ForEachLoop();

            ArrayLinqOperations();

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

        static void ArrayDeclaration()
        {
            // 1. Two-step declaration and memory allocation
            int[] age;
            age = new int[5];

            // 2. Single-line declaration and memory allocation
            string[] names = new string[3];

            // Default values are automatically assigned (0 for int, null for string)
            Console.WriteLine($"age length: {age.Length}, default first element: {age[0]}");
            Console.WriteLine($"names length: {names.Length}, is first element null? {names[0] == null}");
        }

        static void ArrayInitialization()
        {
            // 1. Inline initialization (compiler infers size = 5)
            int[] numbers = { 1, 2, 3, 4, 5 };

            // 2. Declaration with size, followed by index-based initialization
            int[] age = new int[5];
            age[0] = 12;
            age[1] = 4;
            age[2] = 5;
            // age[3] and age[4] remain 0 by default

            Console.WriteLine($"numbers[0] = {numbers[0]}, numbers[4] = {numbers[4]}");
            Console.WriteLine($"age[0] = {age[0]}, age[2] = {age[2]}, age[4] (default) = {age[4]}");
        }

        static void AccessArrayElements()
        {
            int[] numbers = { 10, 20, 30, 40, 50 };

            // 1. Reading elements using zero-based index
            Console.WriteLine($"First element (index 0): {numbers[0]}");
            Console.WriteLine($"Third element (index 2): {numbers[2]}");
            Console.WriteLine($"Fifth element (index 4): {numbers[4]}");

            // 2. Modifying an element at a specific index
            numbers[2] = 300;
            Console.WriteLine($"Modified third element (index 2): {numbers[2]}");

            // 3. Last element using Length - 1 (compatible with .NET Framework / C# 7.3)
            Console.WriteLine($"Last element: {numbers[numbers.Length - 1]}");

            // 4. Access all elements using a loop
            Console.WriteLine("\nAccess array using loop:");
            for (int i = 0; i < numbers.Length; i++)
            {
                Console.WriteLine($"Element in index {i} : {numbers[i]}");
            }
        }

        static void TwoDimensionalArray()
        {
            // 1. Declare and initialize a 2x3 rectangular array
            int[,] matrix =     {
                        { 1, 2, 3 },
                         { 4, 5, 6 }
                                };

            // Accessing specific elements using [row, column]
            Console.WriteLine($"Element at [0, 0]: {matrix[0, 0]}");
            Console.WriteLine($"Element at [1, 2]: {matrix[1, 2]}");
            Console.WriteLine($"Total elements (Length): {matrix.Length}");

            // 2. Iterating through rows and columns using GetLength(0) and GetLength(1)
            Console.WriteLine("\nMatrix elements:");
            for (int row = 0; row < matrix.GetLength(0); row++)
            {
                for (int col = 0; col < matrix.GetLength(1); col++)
                {
                    Console.Write($"{matrix[row, col]} ");
                }
                Console.WriteLine();
            }
        }

        static void ForEachLoop()
        {
            // Example 1: Iterating through a character array
            char[] myArray = { 'H', 'e', 'l', 'l', 'o' };

            foreach (char ch in myArray)
            {
                Console.WriteLine(ch);
            }

            // Example 2: Counting occurrences in an array
            char[] gender = { 'm', 'f', 'm', 'm', 'm', 'f', 'f', 'm', 'm', 'f' };
            int male = 0, female = 0;

            foreach (char g in gender)
            {
                if (g == 'm')
                {
                    male++;
                }
                else if (g == 'f')
                {
                    female++;
                }
            }

            Console.WriteLine($"Number of male = {male}");
            Console.WriteLine($"Number of female = {female}");
        }

        static void ArrayLinqOperations()
        {
            int[] numbers = { 12, 35, -34, 23, 34 };

            // Basic Aggregations (covered in the course)
            Console.WriteLine($"Smallest Element (Min): {numbers.Min()}");
            Console.WriteLine($"Largest Element (Max): {numbers.Max()}");
            Console.WriteLine($"Count of Elements (Length): {numbers.Length}");
            Console.WriteLine($"Average of Elements: {numbers.Average()}");
            Console.WriteLine($"Sum of Elements: {numbers.Sum()}");

            // Element Access & Distinct Values
            Console.WriteLine($"First Element: {numbers.First()}");
            Console.WriteLine($"Last Element: {numbers.Last()}");
            Console.WriteLine($"Distinct Count: {numbers.Distinct().Count()}");

            // Conditional & Predicate Queries (using Lambda Expressions)
            Console.WriteLine($"Even Numbers Count: {numbers.Count(n => n % 2 == 0)}");
            Console.WriteLine($"Any Negative Number?: {numbers.Any(n => n < 0)}");
            Console.WriteLine($"Are All Numbers Positive?: {numbers.All(n => n > 0)}");
            Console.WriteLine($"Contains 5?: {numbers.Contains(5)}");
        }
    }
}