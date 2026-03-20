using System;

internal class Program
{
    public static void Main(string[] args)
    {
        int[] num = new int[3];

        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine("Ingrese un numero:");
            num[i] = Convert.ToInt32(Console.ReadLine());
        }

        int mayor = num[0];
        int menor = num[0];

        for (int i = 1; i < 3; i++)
        {
            if (num[i] > mayor)
            {
                mayor = num[i];
            }

            if (num[i] < menor)
            {
                menor = num[i];
            }
        }

        Console.WriteLine("Mayor: " + mayor);
        Console.WriteLine("Menor: " + menor);
        Console.ReadKey();
    }
}