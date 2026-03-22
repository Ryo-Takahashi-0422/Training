using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.RankupMenu
{
    class Power_Final
    {        static void Process()
        {
            var line = Console.ReadLine().Split();
            long N = long.Parse(line[0]);
            long M = long.Parse(line[1]);

            long dif = long.MaxValue;
            while (dif > 0)
            {
                dif = N % M;
                N = M;
                M = dif;
            }

            Console.Write(N.ToString());
        }
    }
}
