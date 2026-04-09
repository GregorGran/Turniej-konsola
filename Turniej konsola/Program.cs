using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

class Program
{
    static void Main()
    {
        string filePath = "names.json";

        // Wczytanie istniejących imion
        List<string> names = LoadNames(filePath);
        Console.WriteLine("Aktualna lista imion:");

        if (names.Count == 0)
        {
            Console.WriteLine("(lista jest pusta)");
        }
        else
        {
            foreach (var n in names)
                Console.WriteLine("- " + n);
        }

        Console.WriteLine(); // pusta linia dla czytelności


        Console.WriteLine("Wpisuj imiona. Aby zakończyć wpisywanie, wpisz: start");

        while (true)
        {
            string input = Console.ReadLine();

            if (input.ToLower() == "start")
                break;

            if (!string.IsNullOrWhiteSpace(input))
                names.Add(input);
        }

        // Zapis po dodaniu nowych imion
        SaveNames(names, filePath);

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

    static void SaveNames(List<string> names, string path)
    {
        string json = JsonSerializer.Serialize(names, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(path, json);
    }

    static List<string> LoadNames(string path)
    {
        if (!File.Exists(path))
            return new List<string>();

        string json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<List<string>>(json) ?? new List<string>();
    }
}
