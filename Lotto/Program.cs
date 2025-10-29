using System;

class Program
{
    static void Main()
    {
        int[] wybrane = new int[6];
        int[] wylosowane = new int[6];
        Random random = new Random();
        int trafienia = 0;

        Console.WriteLine("Lotto");
        Console.WriteLine("Podaj 6 liczb od 1 do 49:");

        for (int i = 0; i < 6; i++)
        {
            Console.Write("Liczba " + (i + 1) + ": ");
            wybrane[i] = int.Parse(Console.ReadLine());
        }

        for (int i = 0; i < 6; i++)
        {
            wylosowane[i] = random.Next(1, 50);
        }

        Console.WriteLine("\nTwoje liczby:");
        for (int i = 0; i < 6; i++)
        {
            Console.Write(wybrane[i] + " ");
        }

        Console.WriteLine("\nWylosowane liczby:");
        for (int i = 0; i < 6; i++)
        {
            Console.Write(wylosowane[i] + " ");
        }

        Console.WriteLine();
        for (int i = 0; i < 6; i++)
        {
            for (int j = 0; j < 6; j++)
            {
                if (wybrane[i] == wylosowane[j])
                {
                    trafienia++;
                }
            }
        }

        Console.WriteLine("\nTrafienia: " + trafienia);
    }
}
