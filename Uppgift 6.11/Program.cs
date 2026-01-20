using System;

namespace Uppgift6_11
{
    class Program
    {
        static void Main()
        {
            RitaKvadrat(4, 'A');
            Console.WriteLine();
            RitaKvadrat(3, 'B', 2);
        }

        static void RitaKvadrat(int sida, char tecken, int mellanrum = 0)
        {
            for (int y = 0; y < sida; y++)
            {
                for (int x = 0; x < sida; x++)
                {
                    Console.Write(tecken);
                    for (int i = 0; i < mellanrum; i++)
                        Console.Write(" ");
                }
                Console.WriteLine();
                for (int j = 0; j < mellanrum; j++)
                    Console.WriteLine();
            }
        }
    }
}
