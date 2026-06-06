using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Contador de vocales y no vocales");

        int vocales = 0;
        int noVocales = 0;
        for (int i = 1; i <= 15; i++)
        {
            Console.Write($"Ingrese el caracter {i}: ");
            string input = Console.ReadLine() ?? "";

            if (input.Length != 1)
            {
                Console.WriteLine("Por favor ingrese exactamente un carácter.");
                i--; 
                continue;
            }

            char caracter = char.ToLower(input[0]);

            switch (caracter)
            {
                case 'a':
                case 'e':
                case 'i':
                case 'o':
                case 'u':
                    vocales++;
                    break;
                default:
                    noVocales++;
                    break;
            }
        }

        Console.WriteLine($"Cantidad de vocales: {vocales}");
        Console.WriteLine($"Cantidad de caracteres que no son vocales: {noVocales}");
        Console.ReadKey();
    }
}