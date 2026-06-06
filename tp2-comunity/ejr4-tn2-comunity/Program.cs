/*Realizar un programa que permita ingresar la edad de una persona y determine si es niño (0 a 12 años),
adolescente (13 a 17 años), adulto (18 a 64 años), adulto mayor (más de 64 años).*/
namespace ejr4_tn2_comunity
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int edad;
            Console.WriteLine("Ingrese su edad");
            edad = int.Parse(Console.ReadLine());
            
            if (edad >= 0 && edad <= 12)
            {
                Console.WriteLine("Es un niño");
            }
            else if (edad >= 13 && edad <= 17)
            {
                Console.WriteLine("Es un adolescente");
            }
            else if (edad >= 18 && edad <= 64)
            {
                Console.WriteLine("Es un adulto");
            }
            else if (edad > 64)
            {
                Console.WriteLine("Es un adulto mayor");
            }
            else
            {
                Console.WriteLine("Edad inválida");
            }
            Console.ReadKey();
        }
    }
}
