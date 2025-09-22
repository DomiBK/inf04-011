using System;
using System.Collections.Generic;
 
class Program
{
    static void Main()
    {
        Random rnd = new Random();
        bool gra = true;
 
        while (gra)
        {
            int liczbaKostek = PobierzLiczbeKostek();
 
            List<int> wyrzuconeOczka = new List<int>();
 
            for (int i = 1; i <= liczbaKostek; i++)
            {
                int oczko = rnd.Next(1, 7);
                wyrzuconeOczka.Add(oczko);
                Console.WriteLine($"Kostka {i}: {oczko}");
            }
 
            int punkty = ObliczPunkty(wyrzuconeOczka);
            Console.WriteLine($"Liczba uzyskanych punktów: {punkty}");
 
            Console.WriteLine("Statystyka wystąpień:");
            WypiszWystapienia(wyrzuconeOczka);
 
            Console.WriteLine("Jeszcze raz? (t/n)");
            string odp = Console.ReadLine();
            if (odp.ToLower() != "t" && odp.ToUpper() != "T")
                gra = false;
        }
    }
 
    static int PobierzLiczbeKostek()
    {
        int liczba;
        while (true)
        {
            Console.Write("Ile kostek chcesz rzucić? (3 - 10): ");
            if (int.TryParse(Console.ReadLine(), out liczba))
            {
                if (liczba >= 3 && liczba <= 10)
                    return liczba;
            }
            Console.WriteLine("Niepoprawna liczba kostek");
        }
    }
 
    static int ObliczPunkty(List<int> oczka)
    {
        int suma = 0;
        Dictionary<int, int> wystapienia = new Dictionary<int, int>();
 
        foreach (int o in oczka)
        {
            if (!wystapienia.ContainsKey(o))
                wystapienia[o] = 0;
            wystapienia[o]++;
        }
 
        foreach (var para in wystapienia)
        {
            if (para.Value >= 2)
                suma += para.Key * para.Value;
        }
 
        return suma;
    }
 
    static void WypiszWystapienia(List<int> oczka)
    {
        Dictionary<int, int> wystapienia = new Dictionary<int, int>();
 
        foreach (int o in oczka)
        {
            if (!wystapienia.ContainsKey(o))
                wystapienia[o] = 0;
            wystapienia[o]++;
        }
 
        for (int i = 1; i <= 6; i++)
        {
            int ile = wystapienia.ContainsKey(i) ? wystapienia[i] : 0;
            Console.WriteLine($"{i}: {ile}");
        }
    }
}
