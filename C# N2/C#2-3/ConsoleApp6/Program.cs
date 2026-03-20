using System;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Ingrese un numero");
        int num = Convert.ToInt32(Console.ReadLine());

        if (num >= 0)
        {
            if (num <= 9)
            {
                Console.WriteLine("Su numero tiene 1 cifra");
                Console.ReadKey();
            }
            else if (num <= 99)
            {
                Console.WriteLine("Su numero tiene 2 cifras");
                Console.ReadKey();

            }
            else if (num <= 999)
            {
                Console.WriteLine("Su numero tiene 3 cifras");
                Console.ReadKey();
            }
            else
            { 
                Console.WriteLine("Error... Su numero tiene muchas cifras");
                Console.ReadKey();
            }
        }
        else
        {
            Console.WriteLine("Ingrese un numero positivo");
            Console.ReadKey();
        }
    }
}