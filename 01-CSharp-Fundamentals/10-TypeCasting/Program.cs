using System;

namespace _10_TypeCasting
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ImplicitCasting();

            Console.ReadKey();
        }

        static void ImplicitCasting()
        {
            int myInt = 17;
            double myDouble = myInt;

            Console.WriteLine(myInt);
            Console.WriteLine(myDouble);
        }


    }
}