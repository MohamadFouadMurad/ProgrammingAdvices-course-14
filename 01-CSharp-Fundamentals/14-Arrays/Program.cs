using System;

namespace _14_Arrays
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //ArrayBounds();

            //ArrayDeclaration();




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
    }
}