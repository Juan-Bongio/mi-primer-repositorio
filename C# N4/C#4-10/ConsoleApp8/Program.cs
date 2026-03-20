using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] num = new int [14];

            Console.WriteLine("Ingrese un valor del 1 al 10:");
            int num2 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Tabla del {0}", num2);
            for (int i = 1; i < 14; i++)
            { 
                num[i] = i * num2;

                Console.Write(num[i] + " - ");
            }
            Console.ReadKey();
        }
    }
}
