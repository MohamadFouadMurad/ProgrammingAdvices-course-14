using System;


namespace _13_ControlFlow
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IfStatements();

            Console.ReadKey();
        }

        static void IfStatements()
        {
            int x = 10;
            int y = 20;

            // 1. Simple if
            if (x < y)
            {
                Console.WriteLine($"{x} is less than {y}");
            }

            // 2. if...else
            int number = 7;
            if (number % 2 == 0)
            {
                Console.WriteLine($"{number} is Even");
            }
            else
            {
                Console.WriteLine($"{number} is Odd");
            }

            // 3. if...else if...else
            int score = 85;
            if (score >= 90)
            {
                Console.WriteLine("Grade: A");
            }
            else if (score >= 80)
            {
                Console.WriteLine("Grade: B");
            }
            else if (score >= 70)
            {
                Console.WriteLine("Grade: C");
            }
            else
            {
                Console.WriteLine("Grade: F");
            }

            // 4. Nested if
            bool hasTicket = true;
            int age = 20;

            if (hasTicket)
            {
                if (age >= 18)
                {
                    Console.WriteLine("Access Granted.");
                }
                else
                {
                    Console.WriteLine("Access Denied: Underage.");
                }
            }
            else
            {
                Console.WriteLine("Access Denied: No ticket.");
            }
        }
    }
}
