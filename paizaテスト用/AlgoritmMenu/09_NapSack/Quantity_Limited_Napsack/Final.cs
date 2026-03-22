using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._09_NapSack.Quantity_Limited_Napsack
{
    class Final
    {
        static void Process()
        {
            var line = Console.ReadLine().Split().Select(long.Parse).ToArray();
            long N = line[0];
            long W = line[1];

            long[] v = new long[N];
            long[] w = new long[N];
            long[] m = new long[N];

            for (long i = 0; i < N; i++)
            {
                line = Console.ReadLine().Split().Select(long.Parse).ToArray();
                v[i] = line[0];
                w[i] = line[1];
                m[i] = line[2];
            }

            // 重さ許容DP
            long[] dp = new long[W + 1];

            for (int i = 0; i < N; i++)
            {
                var value = v[i];
                var weight = w[i];
                var count = m[i];

                long k = 1;
                while (count > 0)
                {
                    long use = Math.Min(k, count);
                    long tweight = weight * use;
                    long tvalue = value * use;

                    // 容量jのカバンにこの塊を入れる場合と
                    // 入れない場合を比較する
                    // 後ろから確認するのは、同じ塊を1回しか使えないようにするため
                    for (long j = W; j >= tweight; j--)
                    {
                        dp[j] = Math.Max(dp[j], dp[j - tweight] + tvalue);
                    }

                    count -= use;
                    k <<= 1;
                }
            }

            Console.Write(dp.Max().ToString());
        }

        /// <summary>
        /// 冗長な例 自分の
        /// j!=0を作ってから、dp[j]!=0に対してのみ処理をしている
        /// if,elseでの分岐が増えバグを仕込みやすい
        /// </summary>
        //static void Process()
        //{
        //    var line = Console.ReadLine().Split().Select(x => int.Parse(x)).ToArray();
        //    var N = line[0];
        //    var W = line[1];

        //    int[] dp = new int[10001]; // Wごとの最大価値を保存
        //    dp[0] = 0;

        //    for (int i = 0; i < N; i++)
        //    {
        //        line = Console.ReadLine().Split().Select(x => int.Parse(x)).ToArray();
        //        int v = line[0];
        //        int w = line[1];
        //        int m = line[2];

        //        int cur = 1;
        //        while (m > 0)
        //        {
        //            if (cur >= m)
        //            {
        //                cur = m;
        //            }
        //            int tempV = cur * v;
        //            int tempW = cur * w;
        //            m -= cur;

        //            if (tempW <= W)
        //            {
        //                // 商品iをm[i]回使うDP
        //                for (int j = W; j >= tempW; j--)
        //                {
        //                    //if (j == 0)
        //                    //{
        //                    //    dp[j + tempW] = Math.Max(dp[j + tempW], dp[j] + tempV);
        //                    //}
        //                    //else
        //                    //{
        //                    //if (dp[j] != 0 && j + tempW <= W)
        //                    //{
        //                    dp[j] = Math.Max(dp[j - tempW] + tempV, dp[j]);
        //                    //}
        //                    //}
        //                }
        //            }
        //            cur <<= 1;
        //        }
        //    }

        //    Console.Write(dp.Max().ToString());
        //}

        // 自分の
        // 解けるが遅い
        //static void Process()
        //{
        //    var line = Console.ReadLine().Split().Select(long.Parse).ToArray();
        //    long N = line[0];
        //    long W = line[1];

        //    long[] v = new long[N];
        //    long[] w = new long[N];            
        //    long[] m = new long[N];

        //    for (long i = 0; i < N; i++)
        //    {
        //        line = Console.ReadLine().Split().Select(long.Parse).ToArray();
        //        v[i] = line[0];
        //        w[i] = line[1];
        //        m[i] = line[2];
        //    }

        //    // 重さDP
        //    long[] dp = new long[W + 1];
        //    for (int i = 0; i <= W; i++)
        //    {
        //        dp[i] = -1;
        //    }
        //    dp[0] = 0;

        //    for (int i = 0; i < N; i++)
        //    {
        //        var value = v[i]; 
        //        var weight = w[i]; 
        //        var count = m[i]; 
        //        for (long k = count; k > 0; k--)
        //        {
        //            // 後ろから状態遷移を辿ることで、現在扱う数による遷移が
        //            // 全ての状態に対して一度の試行で判定できる。
        //            // これを許容される回数分繰り返す。
        //            // もし前から遷移を辿ると、使用回数に関係なく後の状態が前で判定した
        //            // 状態からの遷移になるケースが発生する
        //            // 例：dp[0]→dp[5]→dp[10]... 回数が1回なら、本来はdp[5]のみに遷移する
        //            // はずが、そのあとの状態にも無制限に遷移していく。
        //            for (long j = W; j >= w[i]; j--)
        //            {
        //                if (dp[j - w[i]] != -1) {
        //                    dp[j] = Math.Max(dp[j], dp[j - w[i]] + v[i]);
        //                }
        //            }
        //        }
        //    }

        //    long ans = 0;
        //    for (int i = 0; i <= W; i++)
        //    {
        //        ans = Math.Max(ans, dp[i]);
        //    }

        //    Console.Write(ans.ToString());
        //}
    }
}
