using System;

namespace lab2
{
    class questtion1
    {
        static void Main()
        {
            Console.Write("Enter number: ");
            int n = int.Parse(Console.ReadLine());

            if (n % 2 == 0)
                Console.WriteLine("Even");
            else
                Console.WriteLine("Odd");

            Console.ReadKey();
        }
    }
}
