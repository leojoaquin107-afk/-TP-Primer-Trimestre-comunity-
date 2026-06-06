/*Una plataforma de venta de pasajes (terrestres) desea realizar una aplicación web que
permita realizar la venta de los mismos, para ello el dueño propone las siguientes reglas tratando
de promover las ventas:
Si la cantidad de Pasajes es mayor a 3 y el importe total de la compra es mayor a 250.000,00 pesos,
se aplicará un descuento del 11% sobre el total de la compra.
• Si la cantidad de pasajes es mayor a 3 y el importe total de la compra es mayor a 500.000,00 pesos,
se aplicará un descuento del 15% sobre el total de la compra.
El programa debe solicitar que se ingrese:
• cantidad de pasajes
• importe pasaje (precio unitario)*/
namespace ejr5_tpn2_comunity
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int cantidadPasajes=0, importePasaje=0;
            double importeTotal;
            Console.WriteLine("--- Venta de Pasajes Terrestres ---");
            Console.WriteLine("Si la cantidad de Pasajes es mayor a 3 y el importe total de la compra es mayor a 250.000,00 pesos,\r\nse aplicará un descuento del 11% sobre el total de la compra.");
           Console.WriteLine("Si la cantidad de pasajes es mayor a 3 y el importe total de la compra es mayor a 500.000,00 pesos,\r\nse aplicará un descuento del 15% sobre el total de la compra.");
            Console.WriteLine("Ingrese la cantidad de pasajes:");
            cantidadPasajes = int.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese el importe del pasaje:");
            importePasaje = int.Parse(Console.ReadLine());
            importeTotal = cantidadPasajes * importePasaje;      

            if (cantidadPasajes > 3 && importeTotal > 500000)
            {
                importeTotal *= 0.85; //Descuento del 15%
            }
            else if (cantidadPasajes > 3 && importeTotal > 250000)
            {
                importeTotal *= 0.89; //Descuento del 11%
            }

            Console.WriteLine($"El importe total a pagar es: {importeTotal}");
            Console.ReadKey();
        }
    }
}
