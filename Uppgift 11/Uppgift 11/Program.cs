using System;

namespace Uppgift11
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] tal = {
                61,
                51414,
                -1321,
                312345,
                61123,
                -56223,
                5601
            };

            int median = 0;

            for (int i = 0; i < tal.Length; i++)
            {
                int mindre = 0;
                int lika = 0;

                for (int j = 0; j < tal.Length; j++)
                {
                    if (tal[j] < tal[i])
                    {
                        mindre++;
                    }
                    else if (tal[j] == tal[i])
                    {
                        lika++;
                    }
                }

                if (mindre <= tal.Length / 2 &&
                    mindre + lika > tal.Length / 2)
                {
                    median = tal[i];
                    break;
                }
            }

            Console.WriteLine("Medianen är: " + median);
        }
    }
}