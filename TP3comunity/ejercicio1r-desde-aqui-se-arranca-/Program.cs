using System.Diagnostics.Tracing;

namespace ejercicio1r
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int dia = 0;
            Console.WriteLine("Ingrese un nunero que represente un dia a la semana");
            dia = int.Parse(Console.ReadLine());
            switch (dia)
            {

                case 1:
                    Console.WriteLine("Buen Dia hoy es Lunes");
                    break;
                case 2:
                    Console.WriteLine("Buen Dia hoy es Martes");
                    break;
                case 3:
                    Console.WriteLine("Buen Dia hoy es Miercoles");
                    break;
                case 4:
                    Console.WriteLine("Buen Dia hoy es Jueves");
                    break;
                case 5:
                    Console.WriteLine("Buen Dia hoy es Viernes");
                    break;
                case 6:
                    Console.WriteLine("Buen Dia hoy es Sabado");
                    break;
                case 7:
                    Console.WriteLine("Buen Dia hoy es Domingo");
                    break;
                default:
                    Console.WriteLine("No existe el dia a la semana"); break;
            }
            Console.WriteLine("Ingrese un dia de la semana, respetando la mayuscula al inicio");
           string diaSemana = Console.ReadLine();
            switch (diaSemana)
                {
                case "Lunes":
                    Console.WriteLine($"Buen Dia hoy es {diaSemana} ");
                    break;
                case "Martes":
                    Console.WriteLine($"Buen Dia hoy es {diaSemana}");
                    break;
                case "Miercoles":
                    Console.WriteLine($"Buen Dia hoy es {diaSemana}");
                    break;
                case "Jueves":
                    Console.WriteLine($"Buen Dia hoy es {diaSemana}");
                    break;
                case "Viernes":
                    Console.WriteLine($"Buen Dia hoy es {diaSemana}");
                    break;
                case "Sabado":
                    Console.WriteLine($"Buen Dia hoy es  {diaSemana}");
                    break;
                case "Domingo":
                    Console.WriteLine($"Buen Dia hoy es  {diaSemana}");
                    break;
                default:
                    Console.WriteLine($"No existe el dia a la semana"); break;
            }
            Console.ReadKey();
        }
    }
}
