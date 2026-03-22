using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._09_NapSack.UnBounded_Subset_Napsack3
{
    /// <summary>
    /// N 種類の品物の重さ wi と価値 vi が与えられます。
    /// 重さが W を超えないように選んだ時の価値の総和の最大値を求めてください。
    /// なお、各品物はいくつでも選ぶことができます。
    /// </summary>
    class Step1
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

            // 使用回数に制限なし
            // dp[0]→dp[w[i]]→dp[2w[i]]→...と更新していく
            for (int i = 0; i < N; i++)
            {
                for (long j = w[i]; j <= W; j++)
                {
                    dp[j] = Math.Max(dp[j], dp[j - w[i]] + v[i]);
                }
            }

            Console.Write(dp[W].ToString());
        }

        //static void Process()
        //{
        //    var line = Console.ReadLine().Split().Select(long.Parse).ToArray();
        //    long N = line[0];
        //    long W = line[1];

        //    long[] w = new long[N];
        //    long[] v = new long[N];

        //    for (int i = 0; i < N; i++)
        //    {
        //        line = Console.ReadLine().Split().Select(long.Parse).ToArray();
        //        w[i] = line[0];
        //        v[i] = line[1];
        //    }

        //    // 重さDP
        //    long[] dp = new long[W + 1];
        //    long lastMax = 0;
        //    while (true)
        //    {
        //        long max = 0;

        //        for (int i = 0; i < N; i++)
        //        {
        //            for (long j = W; j >= w[i]; j--)
        //            {
        //                dp[j] = Math.Max(dp[j], dp[j - w[i]] + v[i]);
        //                max = Math.Max(max, dp[j]);
        //            }
        //        }

        //        if (max == lastMax)
        //            break;

        //        lastMax = max;
        //    }

        //    Console.Write(dp[W].ToString());
        //}
    }
}
