/*Escribe un programa que solicite el precio de un artículo y
calcule el precio final tras aplicar un descuento del 15%*/
namespace ejercicio4
{
    internal class Program
    {
        static void Main(string[] args)
        {
           double precioarticulo, descuento, preciofinal;
            Console.WriteLine("Por favor, Ingrese el valor actual del articulo");
            precioarticulo = double.Parse(Console.ReadLine());
            descuento = precioarticulo * 0.15;
            preciofinal = (precioarticulo - descuento);
            Console.WriteLine("El precio final del articulo con el descuento aplicado es: " + preciofinal);
            Console.ReadKey();  
        }
    }
}
