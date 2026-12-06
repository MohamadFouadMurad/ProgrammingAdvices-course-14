using System;

namespace _01_MyFirstProject
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hi this is my first program in C#");
            Console.WriteLine("It is easy language to learn.");
            Console.Write("The sum of 20 and 10 is: " + (10+20));


            Console.WriteLine("{0} {1}" , "welcome to" , "My House");//composite Formatting
            Console.WriteLine("{1} {0}", "welcome to", "My House");

            String Name = " ";
            Console.WriteLine("pls enter your name:");
            Name = Console.ReadLine();

            Console.WriteLine($"My name is {Name} and i am 19 years old");//String interpolation


            Console.WriteLine("\nusing Escape sequance like \\ \t to make \b your \"word\" \'meaningful\' \a  \n\n");

            string MyName = "Mohamad fouad murad";
            Console.WriteLine(MyName);

            int x = 10; int y = 20;

            Console.WriteLine("x=" + x);
            Console.WriteLine("y=" + y);
            //this line will give wrong answer :-)
            Console.WriteLine("x+y=" + x + y);

            //this line will give right answer :-)
            Console.WriteLine("x+y=" + (x + y));

            //other common data types
            double MyDouble = 25.89D;
            char MyLetter = 'M';
            bool MyBool = true;
        }
    }
}