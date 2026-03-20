internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Ingrese un numero entero de dos digitos: ");
        int num = Convert.ToInt32(Console.ReadLine());

        if (num >= 1 && num <= 9)
        {
            Console.WriteLine("El numero tiene un digito");
        }
        else if (num >= 10 && num <= 99)
        {
            Console.WriteLine("El numero tiene dos digitos");
        }
        else 
        { 
            Console.WriteLine("Ingrese un numero correcto");
        }

        
    }
}