using System;
using System.Runtime.InteropServices;

namespace _11_UserInput
{
    internal class Program
    {
        static void Main(string[] args)
        {

            GetUserInput();

        }

        static void GetUserInput()
        {
            Console.WriteLine("Enter username?");
            string UserName = Console.ReadLine();

            Console.WriteLine($"UserName is: {UserName}");
        }


    }
}
