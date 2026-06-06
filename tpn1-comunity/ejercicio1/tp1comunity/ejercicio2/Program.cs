namespace ejercicio2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int bas, area, altura;

            Console.WriteLine($"Por favor, ingrese la medida de la base: {0} ");
            bas = int.Parse(Console.ReadLine());
            Console.WriteLine($"Por favor, ingrese la medida de la altura: {0} ");
            altura = int.Parse(Console.ReadLine());
            area = bas * altura / 2;  
            Console.WriteLine($"El área del triángulo es: {area} ");


        }
    }
}
