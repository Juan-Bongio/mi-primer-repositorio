using System;

internal class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Ingrese el sueldo:");
        double sueldo = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Ingrese los años de antigüedad:");
        int antiguedad = Convert.ToInt32(Console.ReadLine());

        if (sueldo < 500)
        {
            if (antiguedad >= 10)
            {
                sueldo = sueldo + sueldo * 20 / 100;
            }
            else
            {
                sueldo = sueldo + sueldo * 5 / 100;
            }
        }

        Console.WriteLine("El sueldo a pagar es: " + sueldo);
        Console.ReadKey();
    }
}