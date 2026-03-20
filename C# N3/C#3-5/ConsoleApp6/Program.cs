using System;

internal class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Ingrese la coordenada de un punto");
        Console.WriteLine("Valor de X: ");
        double x = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Valor de Y: ");
        double y = Convert.ToDouble(Console.ReadLine());

        if (x != 0 && y != 0)
        {
            if (x > 0 && y > 0)
            {
                Console.WriteLine("Las coordenadas pertenecen al primer cuadrante");
                Console.ReadKey();
            }
            else if (x < 0 && y > 0)
            {
                Console.WriteLine("Las coordenadas pertenecen al segundo cuadrante");
                Console.ReadKey();
            }
            else {
                Console.WriteLine("Las coordenadas no pertenecen al plano");
                Console.ReadKey();
            }
        }
        else {
            Console.WriteLine("Las coordenadas deben ser distintas de 0");
            Console.ReadKey();
        }
    }   
}