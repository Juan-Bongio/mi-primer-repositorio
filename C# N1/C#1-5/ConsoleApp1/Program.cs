internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Ingrese dos numeros");
        Console.WriteLine("Num 1: ");
        double num1 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Num 2: ");
        double num2 = Convert.ToInt32(Console.ReadLine());

        if (num1 > num2)
        {
            double suma = num1 + num2;
            double resta = num1 - num2;

            Console.WriteLine("La suma de los numeros es: " + suma);
            Console.WriteLine("Y su diferencia es: " + resta);
        }
        else if (num1 < num2)
        {
            double prod = num1 * num2;
            double divi = num1 / num2;

            Console.WriteLine("El producto de los numeros es: " + prod);
            Console.WriteLine("Y su division es: " + divi);
        }
        else {
            Console.WriteLine("Ingrese dos numeros distintos.");
        }
    }
}