using System;
using System.Runtime.InteropServices;

namespace _11_UserInput
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //GetUserInput();

            UserInputAndNubmers();

            Console.ReadKey();
        }

        static void GetUserInput()
        {
            Console.WriteLine("Enter username?");
            string UserName = Console.ReadLine();

            Console.WriteLine($"UserName is: {UserName}");
        }

        static void UserInputAndNubmers()
        {
            Console.WriteLine("Enter your age?");
            int Age = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine($"Your age is: {Age}");
        }
    }
}
