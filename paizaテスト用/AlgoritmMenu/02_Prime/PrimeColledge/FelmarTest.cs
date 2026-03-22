using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.RankupMenu.Prime
{
    class FelmarTest
    {
        static void Process()
        {
            var line = Console.ReadLine().Split();
            long N = long.Parse(line[0]);

            long m = 2;

            if (N != 2 && N % m == 0)
            {
                Console.Write("NO");
                return;
            }

            long felmat = 1;
            for (long i = 0; i < N - 1; i++)
            {
                felmat *= m;
                felmat = felmat % N;
            }

            if (felmat == 1)
            {
                Console.Write("YES");
            }
            else
            {
                Console.Write("NO");
            }

        }
    }
}
