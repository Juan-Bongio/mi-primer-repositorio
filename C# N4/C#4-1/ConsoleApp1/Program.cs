internal class Program
{
    private static void Main(string[] args)
    {
        int[] notas = new int[10]; 
        Console.WriteLine("Ingrese las notas de los alumnos");

        for (int i = 0; i < 10; i++) {
            Console.WriteLine("Nota " + (i + 1) + "°: ");
            notas[i] = Convert.ToInt32(Console.ReadLine());
        }

        int aprob = 0;
        int desap = 0;
        for (int i = 0;i < 10; i++)
        {
            if (notas[i] >= 7) 
            { 
                aprob++;
            }
            else
            {
                desap++;
            }
        }

        Console.WriteLine(aprob + " alumnos aprobaron la materia");
        Console.WriteLine("Y " + desap + " alumnos desaprobaron la materia");
    }
}