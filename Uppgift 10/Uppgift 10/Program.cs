using System;

namespace Uppgift10
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] tal = { 1, 2, 2, 3, 3 };

            int maxAntal = 0;

            for (int i = 0; i < tal.Length; i++)
            {
                int antal = 0;

                for (int j = 0; j < tal.Length; j++)
                {
                    if (tal[i] == tal[j])
                    {
                        antal++;
                    }
                }

                if (antal > maxAntal)
                {
                    maxAntal = antal;
                }
            }

            Console.Write("Följande tal är vanligast: ");

            bool första = true;

            for (int i = 0; i < tal.Length; i++)
            {
                bool redanSkrivet = false;

                for (int j = 0; j < i; j++)
                {
                    if (tal[i] == tal[j])
                    {
                        redanSkrivet = true;
                    }
                }

                int antal = 0;

                for (int j = 0; j < tal.Length; j++)
                {
                    if (tal[i] == tal[j])
                    {
                        antal++;
                    }
                }

                if (antal == maxAntal && !redanSkrivet)
                {
                    if (!första)
                    {
                        Console.Write(" och ");
                    }

                    Console.Write(tal[i]);

                    första = false;
                }
            }
        }
    }
}