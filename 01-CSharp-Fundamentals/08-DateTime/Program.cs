using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _08_DateTime
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //DateTimeConstructors();

            //GetCurrentDateTime();

            DateTimeTicks();

            Console.ReadKey();
        }

        static void DateTimeConstructors()
        {
            // assigns default value 01/01/0001 00:00:00
            DateTime dt1 = new DateTime();

            // assigns year, month, day
            DateTime dt2 = new DateTime(2023, 12, 31);

            // assigns year, month, day, hour, min, seconds
            DateTime dt3 = new DateTime(2023, 12, 31, 5, 10, 20);

            // assigns year, month, day, hour, min, seconds, UTC timezone
            DateTime dt4 = new DateTime(2026, 12, 8, 6, 33, 20, DateTimeKind.Utc);

            Console.WriteLine(dt1);
            Console.WriteLine(dt2);
            Console.WriteLine(dt3);
            Console.WriteLine(dt4);
        }


        static void GetCurrentDateTime()
        {
            DateTime now = DateTime.Now;
            DateTime today = DateTime.Today;

            Console.WriteLine("Now: " + now);
            Console.WriteLine("Today: " + today);
        }

        static void DateTimeTicks()
        {
            Console.WriteLine(DateTime.MinValue.Ticks);
            Console.WriteLine(DateTime.MaxValue.Ticks);
        }


    }
    
}
