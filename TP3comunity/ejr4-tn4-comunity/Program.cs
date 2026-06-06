/*Escribir un programa que calcule el cuadrado de los 9 primeros números naturales e imprima por
pantalla el número seguido de su cuadrado. Ejemplo: “2 elevado al cuadrado es igual a 4”, y así
sucesivamente.*/
namespace ejr4_tn4_comunity
{
    internal class Program
    {
        static void Main(string[] args)
        {
            for (int i = 1; i <= 9; i++)
            {
                int cuadrado = i * i;
                Console.WriteLine($"{i} elevado al cuadrado es igual a {cuadrado}");
            }
            Console.ReadKey();
        }
    }
}
