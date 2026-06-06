namespace ejr3_tpn2_comunity
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double co, cant;
            Console.WriteLine("--- Catalogo de Alimentos ---");
            Console.WriteLine("1. Dogui x 21 kg");
            Console.WriteLine("2. Tiernitos x 21 kg");
            Console.WriteLine("3. Dogpro x 21 kg");
            Console.WriteLine("Ingrese el codigo del producto (1, 2 o 3):");
            co = double.Parse(Console.ReadLine());
            Console.WriteLine("Ingresela cantidad de bolsas a comprar");
            cant = double.Parse(Console.ReadLine());
            double precioUnitario = 0;
            bool codigoValido = true; //Variable para controlar si el código es válido o no
            if (co == 1) //Dogui
            {
                if (cant < 5)
                {
                    precioUnitario = 38000;
                }
                else if (cant >= 5 && cant <= 10) //AND
                {
                    precioUnitario = 36000;
                }
                else if (cant >= 11)
                {
                    precioUnitario = 34000;
                }
            }
            else if (co == 2) //Tiernitoss
            {
                if (cant < 5)
                {
                    precioUnitario = 31000;
                }
                else if (cant >= 5 && cant <= 10)
                {
                    precioUnitario = 29000;
                }
                else if (cant >= 11)
                {
                    precioUnitario = 27000;
                }
            }
            else if (co == 3) //Dogpro
            {
                if (cant < 5)
                {
                    precioUnitario = 46000;
                }
                else if (cant >= 5 && cant <= 10)
                {
                    precioUnitario = 44000;
                }
                else if (cant >= 11)
                {
                    precioUnitario = 42000;
                }
            }
            else //Si el usuario pone cualquier otro número (Equivale al'default')
            {
                Console.WriteLine("-El código ingresado no existe-");
                 codigoValido= false;
            }

            //Mostramos estrictamente el total a pagar si no hubo errores de código
            if (codigoValido)
            {
                double totalAPagar = precioUnitario * cant;
                Console.WriteLine($"-El importe total a pagar es: ${totalAPagar}");
            }
            Console.ReadKey();

            


        }
    }
}
