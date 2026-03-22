using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._09_NapSack.UnBounded_Subset_Napsack3
{
    /// <summary>
    /// N 種類の品物の重さ wi と価値 vi が与えられます。
    ///  重さが W を超えないように選んだ時の価値の総和の最大値を求めてください。
    /// なお、各品物はいくつでも選ぶことができます。
    /// 
    /// Nが多い完全ナップサック→価値DPは最大価値が膨張するため避ける
    /// </summary>
    class Final
    {
        static void Process()
        {
            var line = Console.ReadLine().Split().Select(long.Parse).ToArray();
            long N = line[0];
            long W = line[1];

            long[] w = new long[N];
            long[] v = new long[N];

            // 重さDP
            long[] dp = new long[W + 1];
            dp[0] = 0;

            // Nが多いケース
            for (int i = 0; i < N; i++)
            {
                line = Console.ReadLine().Split().Select(long.Parse).ToArray();
                w[i] = line[0];
                v[i] = line[1];

                // 得た商品で即座に重さDPを試行する
                for (long j = w[i]; j <= W; j++)
                {
                    dp[j] = Math.Max(dp[j], dp[j - w[i]] + v[i]);
                }
            }

            Console.Write(dp[W].ToString());
        }
    }
}
