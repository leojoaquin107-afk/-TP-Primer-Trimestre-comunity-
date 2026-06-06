/* Escribe un programa que solicite una cantidad en
pesos argentinos y el tipo de cambio actual para convertirlo a dólares*/
namespace ejercicio3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double pesos, tipoCambio, dolares;  
                Console.WriteLine($"Bienvenido al programa para convertir pesos argentinos a dólares");
                Console.WriteLine($"Por favor, ingrese la cantidad en pesos argentinos que desea convertir a dólares");
                pesos = double.Parse(Console.ReadLine());
                Console.WriteLine($"Por favor, ingrese el tipo de cambio actual para convertir pesos argentinos a dólares");
                tipoCambio = double.Parse(Console.ReadLine());
                dolares = pesos / tipoCambio;
                Console.WriteLine($"La cantidad de {pesos} pesos argentinos convertidos a dólares es: {dolares} dólares ");
                Console.ReadKey();  

        }
    }
}
