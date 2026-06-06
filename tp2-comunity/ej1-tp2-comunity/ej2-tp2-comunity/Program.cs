namespace ej2_tp2_comunity
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double x ;
            Console.WriteLine("Ingrese un valor:-");
            x=double.Parse(Console.ReadLine());
            if (x % 2 == 0) { Console.WriteLine($"El número{x} ingresado es par"); }
            else { Console.WriteLine($"El número{x} ingresado es impar"); }
            Console.ReadKey();
        }
    }
}
