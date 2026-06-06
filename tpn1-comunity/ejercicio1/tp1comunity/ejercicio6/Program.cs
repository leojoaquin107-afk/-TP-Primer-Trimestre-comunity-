/*Cálculo de velocidad: Escribe un programa que solicite la distancia recorrida (en km) y
el tiempo empleado (en horas) para calcular la velocidad promedio (v=d/t)*/
namespace ejercicio6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int km, horas, velocidad;
            Console.WriteLine($"Bienvenido al programa para calcular la velocidad promedio. Por favor ingrese la distancia recorrida en kilómetros: ");
            km = int.Parse(Console.ReadLine());
            if (km <= 0)
            {
                Console.WriteLine($"Disculpe, la distancia recorrida no puede ser negativa o igual a cero, por favor ingrese un valor válido");
            }
            else
            {
                Console.WriteLine($"Por favor ingrese el tiempo empleado en horas: ");
                horas = int.Parse(Console.ReadLine());

                velocidad = (km / horas);
                Console.WriteLine($"La velocidad promedio es de: {velocidad} km/h");
                Console.ReadKey();

            }
        }
    }
}


