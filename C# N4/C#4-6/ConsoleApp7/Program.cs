using System;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Cuantos numeros enteros desea ingresar?");
        int n = Convert.ToInt32(Console.ReadLine());

        int[] num = new int[n];

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine("Numero " + (i + 1) + ": ");
            num[i] = Convert.ToInt32(Console.ReadLine());
        }

        int pares = 0, impares = 0, error = 0;

        for (int i = 0; i < n; i++)
        {
            if (num[i] % 2 == 0)
            {
                pares++;
            }
            else if (num[i] % 2 != 0)
            {
                impares++;
            }
            else
            {
                Console.WriteLine("El numero no es entero");
                error++;
            }
        }

        if (error == 0)
        {
            Console.WriteLine("Hay {0} numeros pares", pares);
            Console.WriteLine("Hay {0} numeros impares", impares);
            Console.ReadLine();
        }
    }
}