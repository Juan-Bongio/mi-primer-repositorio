using System;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Cuantos empleados trabajan en la empresa?");
        int n = Convert.ToInt32(Console.ReadLine());

        double[] emp = new double[n];

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine("Sueldo del empleado " + (i + 1) + ": ");
            emp[i] = Convert.ToDouble(Console.ReadLine());
        }

        int min = 0, max = 0, error = 0; ;
        double total = 0;
        for (int i = 0; i < n; i++)
        {
            if (emp[i] >= 100 && emp[i] <= 300)
            {
                min++;
            }
            else if (emp[i] > 300 && emp[i] <= 500)
            {
                max++;
            }
            else
            {
                Console.WriteLine("El sueldo {0} no esta entre el rango $100 - $500",(i+1));
                Console.ReadKey();
                error++;
            }

            total = total + emp[i];
        }

        if (error == 0)
        {
            Console.WriteLine("Hay {0} empleados cobrando entre $100 y $300", min);
            Console.WriteLine("Hay {0} empleados cobrando mas de $300", max);
            Console.WriteLine("El importe total de los sueldos es: {0}", total);
            Console.ReadKey();
        }
    }
}