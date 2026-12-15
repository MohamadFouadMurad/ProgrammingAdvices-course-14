using System;

namespace _14_Arrays
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //ArrayBounds();

            //ArrayDeclaration();

            //ArrayInitialization();

            AccessArrayElements();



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
    }
}