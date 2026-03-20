using System;

internal class Program
{
    public static void Main(string[] args)
    {
        int[] num = new int[3];

        Console.WriteLine("Ingrese tres numeros");
        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine("Numero " + (i + 1) + "°: ");
            num[i] = Convert.ToInt32(Console.ReadLine());
        }

        int total = 0;
        for (int i = 0; i < 3; i++)
        {
            if (num[i] < 10)
            {
                total = total + 1;
            }
        }

        if (total != 0) {
            Console.WriteLine("Alguno de los numeros es menor a diez");
            Console.ReadKey();
        }
    }   
}