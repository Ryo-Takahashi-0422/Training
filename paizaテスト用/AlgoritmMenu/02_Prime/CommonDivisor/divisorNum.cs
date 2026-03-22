using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.RankupMenu.CommonDivisor
{
    class divisorNum
    {
        static void Process()
        {
            int N = int.Parse(Console.ReadLine());
            if (N == 1)
            {
                Console.Write("1");
                return;
            }
            int Cnt = 0;
            int lastI = 0;
            int ans = 1;
            for (int i = 2; i * i <= N;)
            {
                if (N % i == 0)
                {
                    N /= i;
                    Cnt++;

                    if (i == N)
                    {
                        Cnt++;
                    }

                    if (i * i > N)
                    {
                        ans *= (Cnt + 1);
                    }

                    lastI = i;
                }
                else
                {
                    if (Cnt != 0)
                    {
                        ans *= (Cnt + 1);
                    }
                    Cnt = 0;
                    i++;
                }
            }
            if (lastI != N)
            {
                ans *= 2;
            }

            Console.Write(ans.ToString());
        }
    }
}
