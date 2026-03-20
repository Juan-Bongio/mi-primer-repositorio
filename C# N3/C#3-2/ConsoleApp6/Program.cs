using System;

internal class Program
{
    public static void Main(string[] args)
    {
        int[] num = new int [3];

        Console.WriteLine("Ingrese tres numeros"); 
        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine("Numero " + (i + 1) + "°: ");
            num[i] = Convert.ToInt32(Console.ReadLine());
        }

        if (num[0] == num[1] && num[0] == num[2])
        {
            int total = (num[0] + num[1])*num[2];

            Console.WriteLine("El calculo total de los tres numeros es : " + total);
            Console.ReadKey();
        }
    }
}