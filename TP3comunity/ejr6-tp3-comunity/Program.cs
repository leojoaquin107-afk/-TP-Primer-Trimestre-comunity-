/*Crea un programa que solicite al usuario ingresar 12 numeros enteros. Al finalizar el ingreso,
 * el programa debe informar cuantos de los numeros ingresados eran pares y cúantos eran impares. */
using System.Reflection;

namespace ejr6_tp3_comunity
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int cantPares = 0;
            int cantImpares = 0;
            Console.WriteLine("Ingrese 12 números enteros donde se le solicite:");

            for (int i = 1; i <= 12; i++)
            {
                Console.Write($"Ingrese el número {i}: ");
                int numeroIngresado = int.Parse(Console.ReadLine()!);

                // Usamos el operador módulo (%)
                if (numeroIngresado % 2 == 0)
                {
                    cantPares++; //sumamos al contador de Pares
                }
                else
                {
                    cantImpares++;//sumamos al contador de Impares
                }
            }

            Console.WriteLine($"\nLa cantidad de números pares es: {cantPares}");
            Console.WriteLine($"La cantidad de números impares es: {cantImpares}");
            Console.ReadKey();
        }
    }
}
