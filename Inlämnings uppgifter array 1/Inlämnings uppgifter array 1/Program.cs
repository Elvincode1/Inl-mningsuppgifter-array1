using System;

namespace övning
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] meningar = {
                "Jag heter Elvin.",
                "Jag går i skolan.",
                "Jag gillar programmering.",
                "Jag lär mig C#."
            };

            for (int i = 0; i < meningar.Length; i++)
            {
                Console.WriteLine(meningar[i]);
                Console.WriteLine();
            }
        }
    }
}