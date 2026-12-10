using System;

namespace _10_TypeCasting
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //ImplicitCasting();

            ExplicitCasting();

            Console.ReadKey();
        }

        static void ImplicitCasting()
        {
            int myInt = 17;
            double myDouble = myInt;

            Console.WriteLine(myInt);
            Console.WriteLine(myDouble);
        }

        static void ExplicitCasting()
        {
            double myDouble = 17.58;
            int myInt = (int)myDouble;

            Console.WriteLine(myDouble);
            Console.WriteLine(myInt);
        }


    }
}