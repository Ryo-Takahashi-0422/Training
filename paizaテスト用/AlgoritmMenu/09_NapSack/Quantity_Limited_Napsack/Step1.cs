using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._09_NapSack.Quantity_Limited_Napsack
{
    /// <summary>
    /// N 個の品物の重さ wi と価値 vi と数量 mi が与えられます。
    /// 重さが W を超えないように選んだ時の価値の総和の最大値を求めてください。
    /// 入力される値
    /// 1 行目に整数の個数を表す整数 N と整数 W が与えられ、続く N 行にそれぞれの品物の重さと価値が与えられる。
    /// N W
    /// w_1 v_1 m_1
    /// w_2 v_2 m_1
    /// ...
    /// w_N v_N m_N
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
            long[] r = new long[N];

            for (int i = 0; i < N; i++)
            {
                line = Console.ReadLine().Split().Select(long.Parse).ToArray();
                w[i] = line[0];
                v[i] = line[1];
                r[i] = line[2];
            }

            long[] dp = new long[W + 1];

            for (int i = 0; i < N; i++)
            {
                long weight = w[i];
                long value = v[i];
                long count = r[i];

                // 同じ商品をcount回まで使う
                for (int c = 0; c < count; c++)
                {
                    for (long j = W; j >= weight; j--)
                    {
                        dp[j] = Math.Max(dp[j], dp[j - weight] + value);
                    }
                }
            }

            long ans = 0;
            for (int i = 0; i <= W; i++)
                ans = Math.Max(ans, dp[i]);

            Console.WriteLine(ans);
        }

        //static void Process()
        //{
        //    var line = Console.ReadLine().Split().Select(long.Parse).ToArray();
        //    long N = line[0];
        //    long W = line[1];

        //    long[] w = new long[N];
        //    long[] v = new long[N];
        //    long[] r = new long[N];

        //    for (int i = 0; i < N; i++)
        //    {
        //        line = Console.ReadLine().Split().Select(long.Parse).ToArray();
        //        w[i] = line[0];
        //        v[i] = line[1];
        //        r[i] = line[2];
        //    }

        //    // 重さDP
        //    long[] dp = new long[W + 1];
        //    long inf = (long)-1e18;
        //    for (int i = 0; i <= W; i++)
        //    {
        //        dp[i] = inf;
        //    }
        //    dp[0] = 0;

        //    long[] remain = new long[W + 1];

        //    for (int i = 0; i < N; i++)
        //    {
        //        for (int j = 0; j <= W; j++)
        //        {
        //            if (dp[j] != inf)
        //            {
        //                remain[j] = r[i];
        //            }
        //            else
        //            {
        //                remain[j] = -1;
        //            }
        //        }

        //        for (long k = w[i]; k <= W; k++)
        //        {
        //            // 使う
        //            if (dp[k] < dp[k - w[i]] + v[i] && remain[k - w[i]] > 0)
        //            {
        //                dp[k] = dp[k - w[i]] + v[i];
        //                remain[k] = remain[k - w[i]] - 1;
        //            }
        //            // 使わない
        //            else
        //            {
        //                dp[k] = dp[k];
        //            }
        //        }
        //    }

        //    long ans = 0;

        //    for (long i = 0; i <= W; i++)
        //    {
        //        ans = Math.Max(ans, dp[i]);
        //    }

        //    Console.Write(ans.ToString());
        //}
    }
}
