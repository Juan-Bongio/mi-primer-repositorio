using System;

internal class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Ingrese una fecha (dd/mm/aaaa):");
        DateTime fecha = Convert.ToDateTime(Console.ReadLine());

        if (fecha.Day == 25 && fecha.Month == 12)
        {
            Console.WriteLine("La fecha corresponde a Navidad");
            Console.ReadKey();
        }
    }
}