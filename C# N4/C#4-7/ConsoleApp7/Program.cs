using System;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Cuantos triangulos desea ingresar?");
        int n = Convert.ToInt32(Console.ReadLine());

        double[,] num = new double[n,2];

        int error = 0;
        for (int i = 0; i < n; i++)
        {
            Console.WriteLine("Base (b) del triangulo " + (i + 1) + ": ");
            num[i, 0] = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Altura (h) del triangulo " + (i + 1) + ": ");
            num[i, 1] = Convert.ToDouble(Console.ReadLine());

            if (num[i, 0] < 0 || num[i, 1] < 0)
            {
                error++;
            }
        }

        if (error == 0)
        {
            double superf = 0;
            int total = 0;

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("La base (b) del triangulo {0} es de: {1} cm", (i + 1), num[i, 0]);
                Console.WriteLine("La altura (h) del triangulo {0} es de: {1} cm", (i + 1), num[i, 1]);

                superf = (num[i, 0] * num[i, 1]) / 2;

                Console.WriteLine("La superficie del triangulo {0} es de: {1} cm", (i + 1), superf);
                Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");

                if (superf > 12)
                {
                    total++;
                }
            }

            Console.WriteLine("Hay {0} triangulos cuya superficie es mayor a 12", total);
            Console.ReadLine();
        }
    }
}