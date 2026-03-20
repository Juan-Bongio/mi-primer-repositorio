using System;

internal class Program
{
    private static void Main(string[] args)
    {
        int[] prom = new int[4];

        for (int i = 0; i < 4; i++)
        {
            Console.WriteLine("Ingrese el " + (i + 1) + "º numero: ");
            int num = Convert.ToInt32(Console.ReadLine());

            prom[i] = num;
        }

        double total = 0;

        for (int i = 0; i < 4; i++) 
        {
            total = total + prom[i];
        }
        total = total / 4;

        Console.WriteLine("El producto de los cuatro numeros es: " + total);
    }
}