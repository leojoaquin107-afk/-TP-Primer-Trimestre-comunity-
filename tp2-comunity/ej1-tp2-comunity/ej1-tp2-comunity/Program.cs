/*Ingrese un numero y determine si es positivo o negativo usando una estructura condicional if/ else y tambien resuelva el mismo problema usando un operador ternario.*/
using System.Timers;

namespace ej1_tp2_comunity
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n;
            Console.WriteLine("Metodo 1:");
            Console.WriteLine("-INGRESE UN NUMERO-:");
            n=int.Parse(Console.ReadLine());
            if (n >= 0)
            {
                Console.WriteLine($"EL NÚMERO {n} es Positivo");
            }
            else { Console.WriteLine($"El número {n}es Negativo"); }
            Console.WriteLine("Metodo 2:");
            string mensaje = (n >= 0) ? "el numero es positivo" : "el número es negativo";
            Console.WriteLine(mensaje);
            Console.ReadKey();

            
        }
    }
}
