using System;

namespace övning
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] namn = new string[1000];

            int antalNamn = 0;

            while (antalNamn < 1000)
            {
                Console.WriteLine("Skriv in ett namn:");
                namn[antalNamn] = Console.ReadLine();

                antalNamn++;

                if (antalNamn == 1000)
                {
                    break;
                }

                Console.WriteLine("Vill du skriva in ett namn till? (j/n)");
                string val = Console.ReadLine();

                if (val.ToLower() != "j")
                {
                    break;
                }
            }

            Console.WriteLine("Vilket namn vill du söka efter?");
            string sökNamn = Console.ReadLine();

            int antal = 0;

            for (int i = 0; i < antalNamn; i++)
            {
                if (namn[i].ToLower() == sökNamn.ToLower())
                {
                    antal++;
                }
            }

            Console.WriteLine(sökNamn + " förekommer " + antal + " gånger.");
        }
    }
}