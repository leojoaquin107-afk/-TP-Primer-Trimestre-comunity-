/*Crea un programa que permita al usuario elegir mediante un menú numérico (1-4) qué conversión
desea realizar*/
namespace tp3_ejercicio1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double n = 0; 

            Console.WriteLine($"--> Bienvenido al programa de conversion, a partir del siguiente menú númerico (1, 2, 3, 4)");
            Console.WriteLine($"--> Seleccione; 1 para convertir centrimetros a pulgadas, 2 Kilometros a Millas, 3 Kilogramos a Lbras, 4 Celsius a Fahrenheit");
            n = double.Parse(Console.ReadLine());
            switch (n) 
            {
                case 1:
                    double cm,p;
                    Console.WriteLine(" Para convertir centimetros a pulgadas, ingrese la unidad en centimetros (cm) por favor");
                    cm = double.Parse(Console.ReadLine());
                    p = cm / 2.54;
                    Console.WriteLine($"  --El resultado en pulgadas es:{p}--");
                    break;
                case 2:
                    double km, m;
                    Console.WriteLine( " Para convertir Kilometros a Millas, ingrese la unidad en Kilometros (Km) por favor");
                    km = double.Parse(Console.ReadLine());
                    m = km * 0.621371;
                    Console.WriteLine($"  --El resultado en Millas es:  {m}--");
                    break;
                case 3:
                    double kg, l;
                    Console.WriteLine("  Para convertir Kilogramos a Libras, ingrese la unidad en Kilogramos (Kg) por favor");
                    kg = double.Parse(Console.ReadLine());
                    l = kg * 2.2046;
                    Console.WriteLine($"  --El resultado en Libras es:  {l}--");
                    break;
                case 4:
                    double c, f;
                    Console.WriteLine("Para convertir Celsius a Fahrenheit, ingrese la unidad en Celsius ( C ) por favor");
                    c = double.Parse(Console.ReadLine());
                    f = (c * 1.8) + 32;
                    Console.WriteLine($"  --El resultado en Fahrenheit es:  {f}--");
                    break;
                default:
                    Console.WriteLine("Lo sentimos pero el numero ingresado no existe dentro del menu númerico, por favor ingrese el numero que se le muestra en pantalla.");
                    break;
            }
            Console.ReadKey();

        }
    }
}
