using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.RankupMenu
{
    class ElatosTenes
    {
        static void Process()
        {
            var line = Console.ReadLine().Split();
            long N = long.Parse(line[0]);

            bool[] primes = new bool[N + 1];

            for (int i = 0; i < N + 1; i++)
            {
                primes[i] = true;
            }

            for (int i = 2; i * i <= N; i++)
            {
                if (primes[i])
                {
                    for (int x = 2 * i; x <= N; x += i)
                    {
                        primes[x] = false;
                    }
                }
            }

            primes[0] = false;
            primes[1] = false;

            if (primes[N])
            {
                Console.Write("YES");
            }
            else
            {
                Console.Write("NO");

            }
        }

        // 以下はprimes[i] のiが数字に￥と一つずれているやり方
        // 直感的に分かりずらい、-1して調整する必要があるなど、避けるべき

            // var line = Console.ReadLine().Split();
            //long N = long.Parse(line[0]);
            //bool[] primes = new bool[N];

            //for (int i = 0; i < N; i++)
            //{
            //    primes[i] = true;
            //}

            //for (int i = 2; i * i <= N; i++)
            //{
            //    if (primes[i - 1])
            //    {
            //        for (int x = 2 * i; x <= N; x += i)
            //        {
            //            primes[x - 1] = false;
            //        }
            //    }
            //}
            //primes[0] = false;
            //if (primes[N - 1])
            //{
            //    Console.Write("YES");
            //}
            //else
            //{
            //    Console.Write("NO");

            //}
    }
}
