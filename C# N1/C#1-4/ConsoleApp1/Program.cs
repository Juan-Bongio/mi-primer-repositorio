using System;
using System.Timers;

internal class Program
{
    private static void Main(string[] args)
    {
        char respuesta = 'S';
        double total = 0;

        do
        {
            Console.WriteLine("Cual es el precio del articulo?");
            double precio = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Cuantos productos desea llevar?");
            int cant = Convert.ToInt32(Console.ReadLine());

            double subtotal = precio * cant;
            total += subtotal;

            Console.WriteLine("Desea agregar otro producto al canasto? S/N");
            respuesta = Convert.ToChar(Console.ReadLine());

        } while (respuesta == 'S' || respuesta == 's');

        Console.WriteLine("El precio total a pagar por todos los productos es: $" + total);
    }
}