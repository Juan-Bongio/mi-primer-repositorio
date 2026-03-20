internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Ingrese un lado de su cuadrado (cm):");
        int lado = Convert.ToInt32(Console.ReadLine());

        double perimetro = lado * 4;

        Console.WriteLine("El perimetro del cuadrado es: " + perimetro + "cm");
    }
}