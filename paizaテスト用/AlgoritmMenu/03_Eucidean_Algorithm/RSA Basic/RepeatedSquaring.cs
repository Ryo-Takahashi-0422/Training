using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.RankupMenu.Eucidean_Algorithm.RSA_Basic
{
    /// <summary>
    /// 繰り返し二乗法
    /// </summary>
    class RepeatedSquaring
    {
        static void Process()
        {
            var line = Console.ReadLine().Split();
            long A = long.Parse(line[0]);
            long B = long.Parse(line[1]);
            long M = long.Parse(line[2]);

            long tmp = A;
            long ans = 1; // 忘れがち注意。1に掛けていく

            // 繰り返し二乗法
            while (B > 0)
            {
                // ＆演算
                if ((B & 1) == 1)
                {
                    ans *= tmp;
                    ans %= M;
                }

                tmp *= tmp;
                tmp %= M;

                // 1bit右シフト
                B >>= 1;
            }

            Console.Write(ans.ToString());
        }
    }
}
