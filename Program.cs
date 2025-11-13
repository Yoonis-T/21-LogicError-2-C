using System;


namespace _21___LogicError_2_C
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Frågar användaren om ålder
            Console.Write("Enter your age: ");
            int age = Convert.ToInt32(Console.ReadLine());

            // Kollar om personen är över 50, 30 eller 18
            if (age > 50)
            {
                Console.WriteLine("Over 50");
            }
            else if (age > 30)
            {
                Console.WriteLine("Over 30");
            }
            else if (age > 18)
            {
                Console.WriteLine("Over 18");
            }
            else
            {
                Console.WriteLine("Under 18");
            }

            Console.ReadLine();
        }
    }
}
    

