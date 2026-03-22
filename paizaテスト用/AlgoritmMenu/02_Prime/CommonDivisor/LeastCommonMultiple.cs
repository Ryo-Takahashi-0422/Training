using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.RankupMenu.CommonDivisor
{
    class LeastCommonMultiple
    {
        /// <summary>
        /// 複数の数の最小公倍数を求める
        /// 初期2値(a,b)のGCDを求め、a / g * bによって最大公倍数mを得る
        /// 以降はmを記録し、mとxの最大公倍数を求め...を繰り返す
        /// </summary>
        static void Process()
        {
            int N = int.Parse(Console.ReadLine());
            long g = 0;
            long ans = 1;
            long lastNum = 0;
            for (int i = 0; i < N; i++)
            {
                long x = long.Parse(Console.ReadLine());
                if (i == 0)
                {
                    g = x;
                    lastNum = x;
                }
                else
                {
                    g = Gcd(lastNum, x);
                    ans = x / g * lastNum;
                    lastNum = ans;
                }

            }

            Console.WriteLine(ans.ToString());
        }

        static long Gcd(long a, long b)
        {
            while (b != 0)
            {
                long t = a % b;
                a = b;
                b = t;
            }
            return a;
        }
    }
}
