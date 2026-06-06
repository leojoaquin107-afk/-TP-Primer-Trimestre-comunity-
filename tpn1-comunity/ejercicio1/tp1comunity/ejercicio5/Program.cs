/*Conversión de tiempo: Escribe un programa que solicite una cantidad de horas y
calcule su equivalente total en minutos y en segundos*/
namespace ejercicio5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int cantidadh, minutos, segundos;   
            Console.WriteLine($"Como esta, bienvenido al programa que muestra la cantidad de minutos y segundos de acuerdo a la cantidad de horas ingresadas.  Por favor ingrese la cantidad de horas:  ");
            cantidadh = int.Parse(Console.ReadLine());
            if (cantidadh < 0)
            {
                Console.WriteLine($"La cantidad de horas no puede ser negativa, por favor ingrese un valor válido");
            }
            else
            {
                minutos = cantidadh * 60;
                segundos = cantidadh * 3600;
                Console.WriteLine($"La cantidad de horas ingresada fue de {cantidadh} horas, lo que equivale a: {minutos} minutos y {segundos} segundos");
                Console.ReadKey();
            }
        }
    }
}
