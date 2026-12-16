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

            String name = "Mohamad fouad murad";
            byte age = 19;

            PrintMyInfo(name, age);
        }

        static void PrintMyName()
        {
            Console.WriteLine("Mohamad Fouad Murad");
        }

        static void PrintMyInfo(string name, byte age)
        {
            Console.WriteLine($"Name = {name}, Age = {age}");
        }
    }
}