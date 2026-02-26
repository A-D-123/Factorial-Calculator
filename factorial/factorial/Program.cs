using System;

namespace factorial
{
    class Program
    {
        static void Main(string[] args)
        {
            ulong num = 0;

            Console.WriteLine("Enter number to find factorial");

            try
            {
                num = Convert.ToUInt64(Console.ReadLine());

                if (num >= 65)
                {
                    Console.WriteLine("Number must be an integer between 0 and 65 inclusive");
                }
                else
                {
                    Console.WriteLine($"factorial is {factorial(num)}");
                }
            }
            catch
            {
                Console.WriteLine("Number must be an integer between 0 and 65 inclusive");
            }

            
        }
        static ulong factorial(ulong num)
        {
            if (num <= 1)
                return 1;

            return Convert.ToUInt64(num * factorial(num - 1));
        }
    }
}
