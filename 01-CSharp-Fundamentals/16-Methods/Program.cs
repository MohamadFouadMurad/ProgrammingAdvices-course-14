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

            //Console.WriteLine($"My name is {GetMyName()}");

            // 1. Passing arguments out of order using parameter names
            PrintChildren(child3: "Omar", child1: "Saqer", child2: "Hamza");

            // 2. Skipping optional parameters using named arguments
            CreateUser("Mohamad", city: "Al-Kharj");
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

        static void PrintChildren(string child1, string child2, string child3)
        {
            Console.WriteLine($"The youngest child is: {child3}");
        }

        static void CreateUser(string name, int age = 0, bool isAdmin = false, string city = "Unknown")
        {
            Console.WriteLine($"Name: {name} | Age: {age} | IsAdmin: {isAdmin} | City: {city}");
        }
    }
}