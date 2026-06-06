/*Escribe un programa en C# que simule una calculadora. El programa solicitará al usuario dos números y
la operación a realizar (+, -, \*, /, %). Utiliza la estructura `switch` para realizar la operación
seleccionada. Además, Si el usuario ingresa una operación no válida, muestra un mensaje de error. Si
intenta dividir por cero, también muestra un mensaje de error y evita la división.*/
namespace ejr3_tpn3_comunity
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num1, num2;
            Console.WriteLine("Ingrese el primer número:");
            num1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese el segundo número:");
            num2 = int.Parse(Console.ReadLine());
            
            Console.WriteLine("Ingrese la operación a realizar (+, -, *, /, %):");
            string operacion = Console.ReadLine();

            switch (operacion)
            {
                case "+":
                    Console.WriteLine($"Resultado: {num1 + num2}");
                    break;
                case "-":
                    Console.WriteLine($"Resultado: {num1 - num2}");
                    break;
                case "*":
                    Console.WriteLine($"Resultado: {num1 * num2}");
                    break;
                case "/":
                    if (num2 != 0)
                    {
                        Console.WriteLine($"Resultado: {num1 / num2}");
                    }
                    else
                    {
                        Console.WriteLine("Error: División por cero.");
                    }
                    break;
                case "%":
                    if (num2 != 0)
                    {
                        Console.WriteLine($"Resultado: {num1 % num2}");
                    }
                    else
                    {
                        Console.WriteLine("Error: División por cero.");
                    }
                    break;
                default:
                    Console.WriteLine("Error: Operación no válida.");
                    break;
            }
            Console.ReadKey();
        }
    }
}
