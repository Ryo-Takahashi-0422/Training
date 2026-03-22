using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._09_NapSack.UnBounded_Subset_Napsack3
{
    /// <summary>
    /// Wは最大100000、Vは最大100*100000 = 10000000
    /// なので、重みDPで解く
    /// 
    /// N 種類の品物の重さ wi と価値 vi が与えられます。
    /// 重さが W を超えないように選んだ時の価値の総和の最大値を求めてください。
    /// なお、各品物はいくつでも選ぶことができます。
    /// 
    /// 条件
    /// すべてのテストケースにおいて、以下の条件をみたします。

    /// ・入力はすべて整数
    /// ・1 ≦ N ≦ 100
    /// ・1 ≦ W ≦ 10^5
    /// ・1 ≦ v_i ≦ 100 (1 ≦ i ≦ N)
    /// ・1 ≦ w_i ≦ 100 (1 ≦ i ≦ N)
    /// </summary>
    class Step2
    {
        static void Process()
        {
            var line = Console.ReadLine().Split().Select(long.Parse).ToArray();
            long N = line[0];
            long W = line[1];

            long[] w = new long[N];
            long[] v = new long[N];

            for (int i = 0; i < N; i++)
            {
                line = Console.ReadLine().Split().Select(long.Parse).ToArray();
                w[i] = line[0];
                v[i] = line[1];
            }

            // 重さDP
            long[] dp = new long[W + 1];
            dp[0] = 0;

            for (int i = 0; i < N; i++)
            {
                for (long j = w[i]; j <= W; j++)
                {
                    dp[j] = Math.Max(dp[j], dp[j - w[i]] + v[i]);
                }
            }

            Console.Write(dp[W].ToString());
        }
    }
}
