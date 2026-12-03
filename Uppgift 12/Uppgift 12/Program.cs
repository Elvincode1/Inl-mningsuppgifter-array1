using System;

namespace Uppgift12
{
    class Program
    {
        static void Main(string[] args)
        {
            int antalTärningar = 5;
            int antalSidor = 6;

            int[] tärningar = new int[antalTärningar];
            bool[] låsta = new bool[antalTärningar];

            Random slump = new Random();

            for (int i = 0; i < antalTärningar; i++)
            {
                tärningar[i] = slump.Next(1, antalSidor + 1);
            }

            int antalLåsta = 0;

            while (antalLåsta < antalTärningar)
            {
                Console.WriteLine("Dina tärningar:");

                for (int i = 0; i < antalTärningar; i++)
                {
                    Console.WriteLine("Tärning " + (i + 1) + ": " + tärningar[i]);
                }

                Console.WriteLine("Skriv numren på tärningarna du vill låsa:");
                string inmatning = Console.ReadLine();

                string[] val = inmatning.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                for (int i = 0; i < val.Length; i++)
                {
                    int nummer = int.Parse(val[i]);

                    if (nummer >= 1 && nummer <= antalTärningar)
                    {
                        if (!låsta[nummer - 1])
                        {
                            låsta[nummer - 1] = true;
                            antalLåsta++;
                        }
                    }
                }

                for (int i = 0; i < antalTärningar; i++)
                {
                    if (!låsta[i])
                    {
                        tärningar[i] = slump.Next(1, antalSidor + 1);
                    }
                }
            }

            Console.WriteLine("Alla tärningar är låsta!");

            for (int i = 0; i < antalTärningar; i++)
            {
                Console.WriteLine("Tärning " + (i + 1) + ": " + tärningar[i]);
            }
        }
    }
}