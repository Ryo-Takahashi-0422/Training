using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.RankupMenu
{
    class Power_1
    {
        static void Process()
        {
            var line = Console.ReadLine().Split();
            long N = int.Parse(line[0]);
            long M = long.Parse(line[1]);

            if (N == M)
            {
                Console.Write("0");
                return;
            }

            long diff = M - N;
            long mDiff = diff % 3;

            if (mDiff == 0)
            {
                if (N % 3 == 0)
                {
                    Console.Write("-1");
                    return;
                }
                else if (N % 3 == 1)
                {
                    Console.Write("1");
                    return;
                }
                else
                {
                    Console.Write("0");
                    return;
                }
            }

            if (mDiff == 1)
            {
                if (N % 3 == 0)
                {
                    Console.Write("0");
                    return;
                }
                else if (N % 3 == 1)
                {
                    Console.Write("1");
                    return;
                }
                else
                {
                    Console.Write("0");
                    return;
                }
            }

            if (mDiff == 2)
            {
                Console.Write("0");
                return;
            }
        }
    }
}
