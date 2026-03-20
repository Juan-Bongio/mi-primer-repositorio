internal class Program
{
    private static void Main(string[] args)
    {
        int[] num = new int[3]; 
        Console.WriteLine("Ingrese tres numeros");

        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine("Num " + (i + 1) + "°:");
            num[i] = Convert.ToInt32(Console.ReadLine());
        }

        if (num[0] != num[1] || num[0] != num[2] || num[1] != num[2])
        {
            int mayor = 0;

            for (int i = 0; i < 3; i++)
            {
                if (num[i] > mayor)
                {
                    mayor = num[i];
                }
            }

            Console.WriteLine("El numero mayor es: " + mayor);
        } else {
            Console.WriteLine("Ingrese numeros distintos.");
        }
    }
}