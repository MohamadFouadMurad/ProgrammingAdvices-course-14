using System;

namespace _09_Strings
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //StringMethodsOverview();

            //StringInterpolation();

            VerbatimStrings();

            Console.ReadKey();
        }


        static void StringMethodsOverview()
        {
            string S1 = "Mohamad Fouad Murad";

            Console.WriteLine(S1.Length);
            Console.WriteLine(S1.Substring(2, 5));
            Console.WriteLine(S1.ToLower());
            Console.WriteLine(S1.ToUpper());
            Console.WriteLine(S1[2]);
            Console.WriteLine(S1.Insert(3, "KKKK"));
            Console.WriteLine(S1.Replace("m", "*"));
            Console.WriteLine(S1.IndexOf("m"));
            Console.WriteLine(S1.Contains("m"));
            Console.WriteLine(S1.Contains("x"));
            Console.WriteLine(S1.LastIndexOf("m"));

            string S2 = "Ali,Ahmed,Khalid";
            string[] NamesList = S2.Split(',');

            Console.WriteLine(NamesList[0]);
            Console.WriteLine(NamesList[1]);
            Console.WriteLine(NamesList[2]);

            string S3 = "  Mohamad fouad  ";
            Console.WriteLine(S3.Trim());
            Console.WriteLine(S3.TrimStart());
            Console.WriteLine(S3.TrimEnd());
        }

        static void StringInterpolation()
        {
            string firstName = "Mohamad";
            string lastName = "Fouad";
            string code = "107";

            string fullName = $"Mr. {firstName} {lastName}, Code: {code}";

            Console.WriteLine(fullName);


            double salary = 1234.5678;
            DateTime now = DateTime.Now;

            Console.WriteLine($"Salary : {salary:C2}");

            Console.WriteLine($"Date Today : {now:dd/MM/yyyy}");


        }

        static void VerbatimStrings()
        {
            Console.WriteLine(@"Your \n");

            string userName = "Mohamad";
            string projectPath = $@"C:\Users\{userName}\Desktop\Folders\Programming\Course 14\n";

            Console.WriteLine(projectPath);
        }
    }
}