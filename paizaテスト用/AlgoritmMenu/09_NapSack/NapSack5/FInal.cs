using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._09_NapSack.NapSack5
{
    /// <summary>
    /// N 種類の品物の重さ wi と価値 vi が与えられます。
    /// 重さが W を超えないように選んだ時の価値の総和の最大値を求めてください。
    /// 
    /// 条件
    /// すべてのテストケースにおいて、以下の条件をみたします。

    /// ・入力はすべて整数
    /// ・1 ≦ N ≦ 10^5
    /// ・1 ≦ W ≦ 100
    /// ・1 ≦ w_i ≦ 10 (1 ≦ i ≦ N)
    /// ・1 ≦ v_i ≦ 100 (1 ≦ i ≦ N)
    /// </summary>
    class FInal
    {
        static void Process()
        {
            var line = Console.ReadLine().Split().Select(long.Parse).ToArray();
            long N = line[0];
            long W = line[1];

            long[] w = new long[N];
            long[] v = new long[N];
            // 重さでタグ付け。中身は価値
            long[] dp = new long[W + 1];
            long max = 0;
            for (int i = 0; i < N; i++)
            {
                var l = Console.ReadLine().Split();
                w[i] = long.Parse(l[0]);
                v[i] = long.Parse(l[1]);

                for (long j = W; j >= w[i]; j--)
                {
                    // 取る場合と取らない場合で、価値が大きな方を
                    // 新たな価値とする。
                    dp[j] = Math.Max(dp[j], dp[j - w[i]] + v[i]);
                    max = Math.Max(max, dp[j]);
                }
            }

            Console.Write(max.ToString());

        }
    }
}
