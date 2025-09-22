using System;
using System.Collections.Generic;
using System.Linq;

class TalListe
{
    public static List<int> IndlæsTal()
    {

        List<int> tal = new List<int>();
        int input;

        do
        {
            Console.Write("Indtast et tal (0 for at stoppe):");
            input = int.Parse(Console.ReadLine());
            if (input != 0)
            {
                tal.Add(input);

            }
        } while (input != 0);
        return tal;
    }
}  
