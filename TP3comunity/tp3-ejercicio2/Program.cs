/*El programa debe solicitar una letra que represente el tipo de vehículo: M (Motocicleta), A (Auto), C
(Camión) u O (Ómnibus). Según la letra ingresada, debe imprimir el costo del peaje correspondiente.
Asegúrate de manejar tanto mayúsculas como minúsculas*/
namespace tp3_ejercicio2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string letra;
            Console.WriteLine("--- SISTEMA DE PEAJES ---");
            Console.WriteLine("M - Motocicleta");
            Console.WriteLine("A - Auto");
            Console.WriteLine("C - Camión");
            Console.WriteLine("O - Ómnibus");
            Console.Write("Ingrese la letra del tipo de vehículo: ");
            letra = Console.ReadLine().ToUpper(); // Convertir a mayúscula para manejar ambos casos

            switch (letra)
            {
                case "M":
                    Console.WriteLine("El costo del peaje para Motocicleta es $50.");
                    break;
                case "A":
                    Console.WriteLine("El costo del peaje para Auto es $100.");
                    break;
                case "C":
                    Console.WriteLine("El costo del peaje para Camión es $200.");
                    break;
                case "O":
                    Console.WriteLine("El costo del peaje para Ómnibus es $150.");
                    break;
                default:s
                    Console.WriteLine("El tipo de vehículo no es válido.");
                    break;
            }
            Console.ReadKey();
        }
    }
}
