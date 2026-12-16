using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _16_Methods
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //PrintMyName();

            //PrintMyInfo("Mohamad Fouad Murad", 19);

            //PrintMyInfo("Mohamad Fouad Murad", 19, "Riyadh, Saudi Arabia");

            //PassByRefExample();

            Console.WriteLine($"My name is {GetMyName()}");
        }

        static void PrintMyName()
        {
            Console.WriteLine("Mohamad Fouad Murad");
        }

        static void PrintMyInfo(string name, byte age)
        {
            Console.WriteLine($"Name = {name}, Age = {age}");
        }

        static void PrintMyInfo(string name, byte age, string address = "No Address")
        {
            Console.WriteLine($"Name = {name}, Age = {age}, Address = {address}");
        }

        static void IncrementByValue(int number)
        {
            number += 10;
        }

        static void IncrementByRef(ref int number)
        {
            number += 10;
        }

        static void PassByRefExample()
        {
            int score = 50;

            Console.WriteLine($"Initial score: {score}");

            IncrementByValue(score);
            Console.WriteLine($"After IncrementByValue: {score}"); // Remains 50

            IncrementByRef(ref score);
            Console.WriteLine($"After IncrementByRef: {score}");   // Becomes 60
        }

        static string GetMyName()
        {
            return "Mohamad Fouad Murad";
        }
    }
}