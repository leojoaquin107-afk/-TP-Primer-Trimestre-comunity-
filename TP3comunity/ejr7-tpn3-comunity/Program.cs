namespace ejr7_tpn3_comunity
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- CALCULADORA DE SUMA DE NÚMEROS NATURALES ---");

            //Solicitamos el valor de N al usuario
            Console.Write("Ingrese un número entero (N): ");
            int N = int.Parse(Console.ReadLine()!);

            // Creamos el acumulador)
            int sumaTotal = 0;

            // 3. El bucle FOR corre desde 1 hasta N inclusive
            for (int i = 1; i <= N; i++)
            {
                //sumando el valor de i a nuestro acumulador en cada vuelta
                sumaTotal += i;

                // sumaTotal = sumaTotal + i;
            }

            // 4. Mostramos el resultado final (afuera del for, cuando ya terminó de sumar todo)
            Console.WriteLine($"\nLa suma de los primeros {N} números naturales es: {sumaTotal}");
            Console.ReadKey();
        }
    }
}
