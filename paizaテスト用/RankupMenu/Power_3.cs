using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.RankupMenu
{
    class Power_3
    {
        static void Process()
        {
            var line = Console.ReadLine().Split();
            long N = long.Parse(line[0]);

            if (N == 1)
            {
                Console.Write("NO");
                return;
            }

            string ans = "YES";

            for (long i = 2; i * i <= N; i++)
            {
                if (N % i == 0)
                {
                    ans = "NO";
                }
            }

            Console.Write(ans.ToString());
        }
    }
}
