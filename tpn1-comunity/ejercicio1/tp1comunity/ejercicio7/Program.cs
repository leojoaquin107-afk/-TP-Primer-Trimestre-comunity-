/*perimetro de circulo:escribe un programa que solicite el radio de un circulo y calcule su perimtro ()longitudusando la P=2*3.14*r  */

0namespace ejercicio7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int r, p;
            Console.WriteLine("Por favor ingrese el radio del circulo");
            r =int.Parse(Console.ReadLine());
            p = 2 * 3.14 *r;
            Console.WriteLine($"el perimetro del circulo es:{p}");
            Console.ReadKey();
        }
    }
}
