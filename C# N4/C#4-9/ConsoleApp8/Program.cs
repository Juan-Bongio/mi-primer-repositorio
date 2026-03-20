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
            int[] num = new int [11];

            for (int i = 1; i < 11; i++)
            { 
                num[i] = i * 5;

                Console.WriteLine(num[i]);
            }
            Console.ReadKey();
        }
    }
}
