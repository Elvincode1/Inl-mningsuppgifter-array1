using System;

namespace uppgift7
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] länder = {
                "Kina",
                "Indien",
                "USA",
                "Indonesien",
                "Pakistan"
            };

            Console.WriteLine("Världens fem folkrikaste länder:");

            for (int i = 0; i < länder.Length; i++)
            {
                Console.WriteLine((i + 1) + ". " + länder[i]);
            }

            Console.WriteLine("Skriv numren på de länder du vill visa igen:");
            string inmatning = Console.ReadLine();

            string[] val = inmatning.Split(' ');

            for (int i = 0; i < val.Length; i++)
            {
                int nummer = int.Parse(val[i]);

                Console.WriteLine(nummer + ". " + länder[nummer - 1]);
            }
        }
    }
}