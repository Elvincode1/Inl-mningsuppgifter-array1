using System;

namespace övning
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] frågor = {
                "Vad heter Sveriges huvudstad?",
                "Hur många ben har en spindel?",
                "Vad heter Japans huvudstad?",
                "Vad blir 5 + 5?"
            };

            string[] svar = {
                "Stockholm",
                "8",
                "Tokyo",
                "10"
            };

            Console.WriteLine("Välj en fråga mellan 1 och 4:");
            int val = int.Parse(Console.ReadLine());

            Console.WriteLine(frågor[val - 1]);

            Console.WriteLine("Skriv ditt svar:");
            string användarSvar = Console.ReadLine();

            if (användarSvar.ToLower() == svar[val - 1].ToLower())
            {
                Console.WriteLine("Rätt svar!");
            }
            else
            {
                Console.WriteLine("Fel svar!");
                Console.WriteLine("Rätt svar var: " + svar[val - 1]);
            }
        }
    }
}