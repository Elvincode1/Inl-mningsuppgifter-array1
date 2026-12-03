using System;
using System.Threading;

namespace övning
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] tal = {
                1234,
                5678,
                9876,
                4321,
                2468
            };

            for (int i = 0; i < tal.Length; i++)
            {
                string text = tal[i].ToString();

                for (int j = 0; j < text.Length; j++)
                {
                    Console.Write(text[j]);
                    Thread.Sleep(100);
                }

                Console.WriteLine();

                Thread.Sleep(700);
            }
        }
    }
}