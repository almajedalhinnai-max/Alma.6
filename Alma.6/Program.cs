using System;
namespace Alma.6
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter Celsius: ");
            double c = double.Parse(Console.ReadLine());
            double f = (c * 9 / 5) + 32;
            Console.WriteLine("Fahrenheit: " + f);
            if (c < 10)
            {
                Console.WriteLine("Weather: Cold");
            }
            else if (c >= 10 && c <= 30)
            {
                Console.WriteLine("Weather: Mild");
            }
            else
            {
                Console.WriteLine("Weather: Hot");
            }
        Console.ReadKey();
        }
    }
};