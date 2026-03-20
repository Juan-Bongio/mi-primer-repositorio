using System;

internal class Program
{
    private static void Main(string[] args)
    {
        int[] total = new int[4];

        for (int i = 0; i < 4; i++)
        {
            Console.WriteLine("Ingrese el " + (i + 1) + "º numero: ");
            int num = Convert.ToInt32(Console.ReadLine());

            total[i] = num;
        }

        int suma = total[0] + total[1];
        int prod = total[2] * total[3];

        Console.WriteLine("La suma de los dos primeros numeros es: " + suma);
        Console.WriteLine("El producto de los dos ultimos numeros es: " + prod);
    }
}