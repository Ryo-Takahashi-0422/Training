using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.RankupMenu
{
    class Power_2
    {
        static void Process()
        {
            var line = Console.ReadLine().Split();
            long N = long.Parse(line[0]);
            int m = 1000003;

            long temp = 2;
            long ans = 1;

            // 繰り返し二乗法
            while (N > 0)
            {
                if ((N & 1) == 1)
                {
                    ans = ans * temp % m;
                }

                temp = temp * temp % m;
                N >>= 1;
            }

            Console.Write(ans.ToString());
        }
    }
}
