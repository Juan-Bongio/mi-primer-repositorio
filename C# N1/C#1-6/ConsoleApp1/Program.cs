internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Ingrese tres notas");
        Console.WriteLine("Nota 1: ");
        double nota1 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Nota 2: ");
        double nota2 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Nota 3: ");
        double nota3 = Convert.ToInt32(Console.ReadLine());

        double prom = (nota1 + nota2 + nota3) / 3;

        if (prom >= 7)
        {
            Console.WriteLine("Promocionado");
        }
    }
}