using System;

namespace uppgift6
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Skriv in tal separerade med *:");
            string inmatning = Console.ReadLine();

            string[] tal = inmatning.Split('*');

            decimal produkt = 1;

            for (int i = 0; i < tal.Length; i++)
            {
                produkt = produkt * decimal.Parse(tal[i]);
            }

            Console.WriteLine("Produkten blir: " + produkt);
        }
    }
}