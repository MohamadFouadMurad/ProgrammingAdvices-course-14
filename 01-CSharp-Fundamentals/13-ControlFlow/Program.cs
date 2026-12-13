using System;


namespace _13_ControlFlow
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //IfStatements();

            //SwitchStatement();

            //TernaryControlFlow();

            //ForLoops();

            //WhileLoop();

            //DoWhileLoop();

            //BreakStatement();

            ContinueStatement();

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

        static void SwitchStatement()
        {
            int dayNumber = 3;

            switch (dayNumber)
            {
                case 1:
                    Console.WriteLine("Monday");
                    break;
                case 2:
                    Console.WriteLine("Tuesday");
                    break;
                case 3:
                    Console.WriteLine("Wednesday");
                    break;
                default:
                    Console.WriteLine("Other day");
                    break;
            }

            string role = "Admin";

            switch (role)
            {
                case "Admin":
                    Console.WriteLine("Full System Access");
                    break;
                case "Editor":
                case "Author":
                    Console.WriteLine("Content Management Access");
                    break;
                default:
                    Console.WriteLine("Read-Only Access");
                    break;
            }
        }

        static void TernaryControlFlow()
        {
            int number = 12;
            bool isEven;

            // Using Ternary Operator as a shorthand for if...else
            isEven = (number % 2 == 0) ? true : false;
            Console.WriteLine($"Is {number} even? {isEven}");

            // Practical example returning string values
            string parity = (number % 2 == 0) ? "Even" : "Odd";
            Console.WriteLine($"{number} is {parity}");
        }

        static void ForLoops()
        {
            Console.WriteLine("\nForward Loop:");
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine(i);
            }

            Console.WriteLine("\nBackward Loop:");
            for (int i = 10; i >= 1; i--)
            {
                Console.WriteLine(i);
            }

            Console.WriteLine("\nNested Loops:");
            for (int i = 1; i <= 10; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    Console.WriteLine($"i={i} and j={j}");
                }
            }
        }

        static void WhileLoop()
        {
            int i = 1;

            while (i <= 5)
            {
                Console.WriteLine($"C# while Loop: Iteration {i}");
                i++;
            }
        }

        static void DoWhileLoop()
        {
            int i = 1;

            do
            {
                Console.WriteLine($"C# do...while Loop: Iteration {i}");
                i++;
            } while (i <= 5);
        }

        static void BreakStatement()
        {
            int i = 1;

            do
            {
                Console.WriteLine($"C# Loop with break: Iteration {i}");

                if (i == 3)
                {
                    break;
                }

                i++;
            } while (i <= 5);
        }

        static void ContinueStatement()
        {
            for (int i = 1; i <= 5; i++)
            {
                if (i == 3)
                {
                    continue;
                }

                Console.WriteLine($"C# Loop with continue: Iteration {i}");
            }
        }
    }
}
