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

            PrintMyInfo("Mohamad Fouad Murad", 19);

            PrintMyInfo("Mohamad Fouad Murad", 19, "Riyadh, Saudi Arabia");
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
    }
}