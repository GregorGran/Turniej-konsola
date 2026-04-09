using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<string> names = new List<string>();
        Console.WriteLine("Wpisuj imiona. Aby zakończyć wpisywanie, wpisz: start");

        while (true)
        {
            string input = Console.ReadLine();

            if (input.ToLower() == "start")
                break;

            if (!string.IsNullOrWhiteSpace(input))
                names.Add(input);
        }

        // Losowanie
        Random rng = new Random();
        for (int i = names.Count - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            (names[i], names[j]) = (names[j], names[i]);
        }

        Console.WriteLine("\nWylosowane pary:");

        for (int i = 0; i < names.Count; i += 2)
        {
            if (i + 1 < names.Count)
                Console.WriteLine($"{names[i]}  +  {names[i + 1]}");
            else
                Console.WriteLine($"{names[i]} zostaje bez pary");
        }
    }
}
