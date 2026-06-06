/* Ejercicio 2 Escribe un programa que solicite el largo, el ancho y el alto de una caja rectangular
 para calcular su volumen (V=largo*ancho*alto) */

namespace ejercicio2a
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int largo, ancho, alto, volumen;
            Console.WriteLine($"Bienvenido al programa para calcular el volumen");
            Console.WriteLine($"Por favor, ingrese la medida del largo de la caja rectangular");
            largo = int.Parse(Console.ReadLine());
            Console.WriteLine($"Por favor, ingrese la medida del ancho de la caja rectangular");
            ancho = int.Parse(Console.ReadLine());
            Console.WriteLine($"Por favor, ingrese la medida del alto de la caja rectangular");
            alto = int.Parse(Console.ReadLine());
            volumen = largo * ancho * alto;
            Console.WriteLine($"El volumen de la caja rectangular es: {volumen} ");
           // Console.WriteLine("...Presione cualquier tecla para salir de la calculadora");
            Console.ReadKey();
        }
    }
}
