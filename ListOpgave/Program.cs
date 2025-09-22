using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        List<int> tal = new List<int>(); //Laver en liste der kan indeholde heltal


        Console.WriteLine("Indtast 5 heletal:");

        for (int i = 0; i < 5; i++) //Laver en for loop der køre 5 gange
        {
            Console.Write($"Tal #{i + 1}:"); //Printer Tal #1, Tal #2 osv.
            int input = int.Parse(Console.ReadLine());//Læser brugerens input og laver det om til en int
            tal.Add(input); //Tilføjer brugerens input til listen
        }
        Console.WriteLine("Du har indtastet følgende tal:");
        foreach (int t in tal)
        { //
            Console.WriteLine(t); //Printer alle tallene i listen
        }
        int sum = tal.Sum(); //Laver en variabel der indeholder summen af alle tallene i listen
        double gennemsnit = tal.Average(); //Laver en variabel der indeholder
        Console.WriteLine($"Summen af tallene er: {sum}"); //Printer summen af alle tallene i listen

        int max = tal.Max();
        int min = tal.Min();
        Console.WriteLine($"Største tal: {max}");
        Console.WriteLine($"Mindste tal: {min}");

        
    }
    }

