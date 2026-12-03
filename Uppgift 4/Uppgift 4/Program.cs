using System;

namespace uppgift4
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] namn = {
                "David",
                "Elvin",
                "Adam",
                "Lucas",
                "Benjamin"
            };

            string förstaNamn = namn[0];

            for (int i = 1; i < namn.Length; i++)
            {
                if (namn[i].ToLower().CompareTo(förstaNamn.ToLower()) < 0)
                {
                    förstaNamn = namn[i];
                }
            }

            Console.WriteLine("Namnet först i bokstavsordning är: " + förstaNamn);
        }
    }
}