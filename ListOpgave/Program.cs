using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        List<int> tal = new List<int>();
        Console.WriteLine("Indtast 5 heltal (tryk Enter efter hver):");

        while (tal.Count < 5)
        {
            Console.Write($"Tal #{tal.Count + 1}: ");
            string input = Console.ReadLine();
            if (int.TryParse(input, out int værdi))
            {
                tal.Add(værdi);
            }
            else
            {
                Console.WriteLine("Ugyldigt tal. Prøv igen.");
            }
        }

        int sum = tal.Sum();
        double gennemsnit = tal.Average();
        int min = tal.Min();
        int max = tal.Max();

        Console.WriteLine();
        Console.WriteLine($"Tal: {string.Join(", ", tal)}");
        Console.WriteLine($"Sum: {sum}");
        Console.WriteLine($"Gns.: {gennemsnit}");
        Console.WriteLine($"Min: {min}");
        Console.WriteLine($"Max: {max}");
    }
}
