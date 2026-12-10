using System;

namespace _10_TypeCasting
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //ImplicitCasting();

            //ExplicitCasting();

            TypeConversionMethods();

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
            int myInt = ((int)myDouble);

            Console.WriteLine(myDouble);
            Console.WriteLine(myInt);
        }

        static void TypeConversionMethods()
        {
            int myInt = 20;
            double myDouble = 7.25;
            bool myBool = true;

            Console.WriteLine(Convert.ToString(myInt));
            Console.WriteLine(Convert.ToDouble(myInt));
            Console.WriteLine(Convert.ToInt32(myDouble));
            Console.WriteLine(Convert.ToString(myBool));
            Console.WriteLine(Convert.ToInt64(myInt));
        }
    }
}