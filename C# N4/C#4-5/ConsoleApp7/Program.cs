using System;

internal class Program
{
    private static void Main(string[] args)
    {
        int i = 8;
        while (i <= 500)
        {
            Console.Write(i + " - ");
            i = i + 8;
        }
    }
}