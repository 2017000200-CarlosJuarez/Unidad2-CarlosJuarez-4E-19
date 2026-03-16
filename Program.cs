internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Numeros negativos y positivos");
        int a;
        Console.WriteLine("Numeros Positivos y Negativos");
        Console.WriteLine("Dame un numero entero cualquiera: ");
        a = int.Parse(Console.ReadLine());
        if (a > 0)
        {
            Console.WriteLine("soy numero positivo");
        }
        else
        {
            Console.WriteLine("soy numero negativo");
        }
    }
}