using System;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Ingrese un numero");
        int num = Convert.ToInt32(Console.ReadLine());

        if (num < 0)
        {
            Console.WriteLine("El numero es negativo");
            Console.ReadKey();
        }
        else if (num == 0)
        {
            Console.WriteLine("El numero es nulo");
            Console.ReadKey();
        } else
          {
            Console.WriteLine("El numero es positivo");
            Console.ReadKey();
        }
    }
}