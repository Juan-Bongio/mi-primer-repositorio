using System;

internal class Program
{
    public static void Main(string[] args)
    {
        int preguntas;
        int correctas;
        double porcent;

        Console.WriteLine("Ingrese la cantidad total de preguntas:");
        preguntas = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Ingrese la cantidad de respuestas correctas:");
        correctas = Convert.ToInt32(Console.ReadLine());

        porcent = Convert.ToDouble(correctas * 100 / preguntas);

        if (porcent >= 90)
        {
            Console.WriteLine("Nivel maximo");
            Console.ReadKey();
        }
        else if (porcent >= 75)
        {
            Console.WriteLine("Nivel medio");
            Console.ReadKey();
        }
        else if (porcent >= 50)
        {
            Console.WriteLine("Nivel regular");
            Console.ReadKey();
        }
        else
        {
            Console.WriteLine("Fuera de nivel");
            Console.ReadKey();
        }
    }
}