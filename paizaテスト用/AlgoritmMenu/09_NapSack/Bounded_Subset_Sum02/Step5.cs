using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._09_NapSack.Bounded_Subset_Sum02
{
    /// <summary>
    /// N 個の数 a_1, a_2, ..., a_N と正の整数 K が与えられます。
    /// a_1, a_2, ..., a_N からいくつかの整数を選んでその和を K 以上とすることはできますか。
    /// ただし、1 つも選ばないときの和は 0 とします。
    /// K 以上とすることができるなら選ぶ個数の最小値を、できないなら -1 を出力してください。
    /// 
    /// 入力される値
    /// N K
    /// a_1
    /// a_2
    /// ...
    /// a_N
    /// 
    /// 条件
    /// すべてのテストケースにおいて, 以下の条件をみたします
    /// ・入力はすべて整数
    /// ・1 ≦ N ≦ 1000
    /// ・1 ≦ K ≦ 20000
    /// ・1 ≦ a_i ≦ 100 (1 ≦ i ≦ N)
    /// </summary>
    class Step5
    {
        static void Process()
        {
            var line = Console.ReadLine().Split().Select(x => int.Parse(x)).ToArray();
            int N = line[0];
            int K = line[1];
            int max = 0;
            int[] nums = new int[N];
            for (int i = 0; i < N; i++)
            {
                var l = Console.ReadLine();
                nums[i] = int.Parse(l);
                max += nums[i];
            }

            int[,,] dp = new int[N + 1, K + 1, 2];
            for (int i = 0; i <= N; i++)
            {
                for (int j = 0; j <= K; j++)
                {
                    dp[i, j, 1] = int.MaxValue;
                }
            }

            // ,,0は到達する = 1
            // ,,1はその時の最小カウント
            dp[0, 0, 0] = 1;
            dp[0, 0, 1] = 0;
            int minVal = int.MaxValue;
            bool can = false;
            // こちらはi:N未満でN番目配列を更新する(i+1...)
            for (int i = 0; i < N; i++)
            {
                var num = nums[i];

                for (int j = 0; j <= K; j++)
                {
                    if (dp[i, j, 0] == 0) continue;

                    // numを使わない
                    dp[i + 1, j, 0] = 1;
                    if (dp[i + 1, j, 1] > dp[i, j, 1])
                    {
                        dp[i + 1, j, 1] = dp[i, j, 1];
                        if (j >= K)
                        {
                            minVal = Math.Min(minVal, dp[i + 1, j, 1]);
                            can = true;
                        }
                    }

                    // numを使う
                    if (j + num <= K)
                    {
                        dp[i + 1, j + num, 0] = dp[i, j, 0];
                        int nextCnt = dp[i, j, 1] + 1;
                        if (nextCnt < dp[i + 1, j + num, 1])
                        {
                            dp[i + 1, j + num, 1] = nextCnt;
                            if (j + num >= K)
                            {
                                minVal = Math.Min(minVal, nextCnt);
                                can = true;
                            }
                        }
                    }
                    // K以上のケースではカウント数のみ更新する
                    // 状態をメモリ上に保持するのは処理速度を極端に落としてしまう
                    else
                    {
                        int nextCnt = dp[i, j, 1] + 1;
                        minVal = Math.Min(minVal, nextCnt);
                        can = true;
                    }
                }
            }

            if (can)
            {
                Console.Write(minVal.ToString());
            }
            else
            {
                Console.Write("-1");
            }
        }

        // 元コード
        // クリアしたが遅い
        // K以上もメモリに状態を持たせてしまっている

        //static void Process()
        //{
        //    var line = Console.ReadLine().Split().Select(x => int.Parse(x)).ToArray();
        //    int N = line[0];
        //    int K = line[1];
        //    int max = 0;
        //    int[] nums = new int[N];
        //    for (int i = 0; i < N; i++)
        //    {
        //        var l = Console.ReadLine();
        //        nums[i] = int.Parse(l);
        //        max += nums[i];
        //    }

        //    int[,,] dp = new int[N + 1, max + 1, 2];
        //    for (int i = 0; i <= N; i++)
        //    {
        //        for (int j = 0; j <= max; j++)
        //        {
        //            dp[i, j, 1] = int.MaxValue;
        //        }
        //    }

        //    dp[0, 0, 0] = 1;
        //    dp[0, 0, 1] = 0;

        //    for (int i = 0; i < N; i++)
        //    {
        //        var num = nums[i];

        //        for (int j = 0; j <= max; j++)
        //        {
        //            if (dp[i, j, 0] == 0) continue;

        //            // numを使わない
        //            dp[i + 1, j, 0] = 1;
        //            if (dp[i + 1, j, 1] > dp[i, j, 1])
        //            {
        //                dp[i + 1, j, 1] = dp[i, j, 1];
        //            }

        //            // numを使う
        //            dp[i + 1, j + num, 0] = dp[i, j, 0];
        //            int nextCnt = dp[i, j, 1] + 1;
        //            if (nextCnt < dp[i + 1, j + num, 1])
        //            {
        //                dp[i + 1, j + num, 1] = nextCnt;
        //            }
        //        }
        //    }

        //    bool can = false;
        //    int minVal = int.MaxValue;
        //    for (int i = 0; i <= N; i++)
        //    {
        //        for (int j = K; j <= max; j++)
        //        {
        //            if (dp[i, j, 1] != int.MaxValue)
        //            {
        //                can = true;
        //                minVal = Math.Min(minVal, dp[i, j, 1]);
        //            }
        //        }
        //    }

        //    if (can)
        //    {
        //        Console.Write(minVal.ToString());
        //    }
        //    else
        //    {
        //        Console.Write("-1");
        //    }
        //}
    }
}
