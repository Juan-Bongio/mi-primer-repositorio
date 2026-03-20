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
            int[] num = new int [10];
            Console.WriteLine("Ingrese 10 numeros");

            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine("Numero {0}: ", i + 1);
                num[i] = Convert.ToInt32(Console.ReadLine());
            }

            int total = 0;
            for (int i = 5; i < 10; i++)
            { 
                total += num[i];
            }

            Console.WriteLine("Suma de los ultimos cinco numeros: {0}", total);
            Console.ReadKey();
        }
    }
}
