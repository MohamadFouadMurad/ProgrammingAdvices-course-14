using System;

namespace _10_TypeCasting
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //ImplicitCasting();

            //ExplicitCasting();

            //TypeConversionMethods();

            CastingEnums();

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



        enum WeekDays
        {
            Monday,
            Tuesday,
            Wednesday,
            Thursday,
            Friday,
            Saturday,
            Sunday
        }

        static void CastingEnums()
        {
            Console.WriteLine(WeekDays.Friday);

            int day = (int)WeekDays.Friday;
            Console.WriteLine(day);

            var wd = (WeekDays)5;
            Console.WriteLine(wd);
        }
    }
}