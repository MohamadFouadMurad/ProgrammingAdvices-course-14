using System;
using System.Collections.Generic;
using System.Data;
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

            //DateTimeTicks();

            //DateTimeStaticFields();

            //DateTimeSpan();

            //DateTimeSubtraction();

            //DateTimeOperators();

            ConvertStringToDateTime();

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

            DateTime Start = DateTime.Now;
            Console.WriteLine("Hello world");
            DateTime End = DateTime.Now;

            long Duriton = End.Ticks - Start.Ticks;

            Console.WriteLine("how many ticks to run this function: " + Duriton);

        }

        static void DateTimeStaticFields()
        {
            DateTime currentDateTime = DateTime.Now;  //returns current date and time
            DateTime todaysDate = DateTime.Today; // returns today's date
            DateTime currentDateTimeUTC = DateTime.UtcNow;// returns current UTC date and time
            DateTime maxDateTimeValue = DateTime.MaxValue; // returns max value of DateTime
            DateTime minDateTimeValue = DateTime.MinValue; // returns min value of DateTime

            Console.WriteLine("currentDateTime: " + currentDateTime);
            Console.WriteLine("Today: " + todaysDate);
            Console.WriteLine("currentDateTimeUTC: " + currentDateTimeUTC);
            Console.WriteLine("minDateTimeValue: " + minDateTimeValue);
            Console.WriteLine("maxDateTimeValue: " + maxDateTimeValue);
        }

        static void DateTimeSpan()
        {
            DateTime dt = new DateTime(2026, 12, 8);

            // Hours, Minutes, Seconds
            TimeSpan ts = new TimeSpan(49, 25, 34);
            Console.WriteLine(ts);
            Console.WriteLine(ts.Days);
            Console.WriteLine(ts.Hours);
            Console.WriteLine(ts.Minutes);
            Console.WriteLine(ts.Seconds);

            //this will add time span to the date.
            DateTime newDate = dt.Add(ts);

            Console.WriteLine(newDate);
        }

        static void DateTimeSubtraction()
        {
            DateTime dt1 = new DateTime(2023, 2, 21);
            DateTime dt2 = new DateTime(2023, 2, 25);
            TimeSpan result = dt2.Subtract(dt1);

            Console.WriteLine(result);
            Console.WriteLine(result.Days);
        }

        static void DateTimeOperators()
        {
            DateTime dt1 = new DateTime(2015, 12, 20);
            DateTime dt2 = new DateTime(2016, 12, 31, 5, 10, 20);
            TimeSpan time = new TimeSpan(10, 5, 25, 50);

            Console.WriteLine(dt2 + time);
            Console.WriteLine(dt2 - dt1);
            Console.WriteLine(dt1 == dt2);
            Console.WriteLine(dt1 != dt2);
            Console.WriteLine(dt1 > dt2);
            Console.WriteLine(dt1 < dt2);
            Console.WriteLine(dt1 >= dt2);
            Console.WriteLine(dt1 <= dt2);
        }

        static void ConvertStringToDateTime()
        {
            string str = "5/12/2020";
            DateTime dt;

            bool isValidDate = DateTime.TryParse(str, out dt);

            if (isValidDate)
                Console.WriteLine(dt);
            else
                Console.WriteLine($"{str} is not a valid date string");

            string invalidStr = "2026/15/40";

            if (DateTime.TryParse(invalidStr, out DateTime dt2))
                Console.WriteLine(dt2);
            else
                Console.WriteLine($"{invalidStr} is not a valid date string");
        }


    }
    
}
