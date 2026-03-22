using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.RankupMenu.Eucidean_Algorithm.sugoroku
{
    class DartySugoroku
    {
        /// <summary>
        /// Nは目標、Aはすごろくの目
        /// -A,-B,0,0,B,A
        /// Ax + By = Nとおくと、x,yの組が存在するときの最小NはGCD(A,B)
        /// A, Nは判明しており且つA,Bは1000未満の数のため、Bを全数探索する
        /// </summary>
        static void Process()
        {
            var line = Console.ReadLine().Split();
            long N = long.Parse(line[0]);
            long A = long.Parse(line[1]);

            // Aの値でゴール出来ることが決まるケース
            // NがAで割り切れる：公約数のケース
            if (N % A == 0)
            {
                Console.Write("-1");
                return;
            }

            bool none = true;

            for (int i = 1; i <= 1000; i++)
            {
                long g = GCD(A, i);
                if (N % g != 0 && i != A)
                {
                    Console.WriteLine(i.ToString());
                    none = false;
                }
            }

            if (none)
            {
                Console.WriteLine("-1");
            }
        }

        static long GCD(long a, long b)
        {
            while (b != 0)
            {
                long g = a % b;
                a = b;
                b = g;
            }

            return a;
        }
    }
}
