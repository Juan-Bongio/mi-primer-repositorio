internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Cuantas alturas quiere ingresar?");
        int n = Convert.ToInt32(Console.ReadLine());

        double[] alt = new double[n];

        for (int i = 0; i < n; i++) {
            Console.WriteLine("Altura " + (i + 1) + "° (mts): ");
            alt[i] = Convert.ToDouble(Console.ReadLine());
        }

        double prom = 0;
        for (int i = 0;i < n; i++)
        {
            if (alt[i] > 0)
            {
                prom = prom + alt[i];   
            }
        }

        double total = prom / n;

        Console.WriteLine("El promedio de las alturas es: " + total + " mts");
    }
}