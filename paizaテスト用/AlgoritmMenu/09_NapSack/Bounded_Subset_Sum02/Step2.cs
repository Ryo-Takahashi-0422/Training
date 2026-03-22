using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._09_NapSack.Bounded_Subset_Sum02
{
    /// <summary>
    /// 動的計画法を用いて部分和を解く
    /// 
    /// 長さ N の数列 a_1, a_2, ..., a_N と正の整数 K が与えられます。
    /// a_1, a_2, ..., a_N からいくつかを選んでその和を K とすることはできますか。
    /// ただし、1 つも選ばないときの和は 0 とします。
    /// K とすることができるなら Yes、できないなら No を出力してください。
    /// 
    /// 
    /// 入力される値
    /// N K
    /// a_1
    /// a_2
    /// ...
    /// a_N
    /// 
    /// 条件
    /// すべてのテストケースにおいて,以下の条件をみたします。
    /// ・入力はすべて整数
    /// ・1 ≦ N ≦ 1000
    /// ・1 ≦ K ≦ 2000
    /// ・1 ≦ a_i ≦ 100 (1 ≦ i ≦ N)
    /// 
    /// 入力例1
    /// 5 22
    /// 7
    /// 2
    /// 4
    /// 6
    /// 18
    /// </summary>
    class Step2
    {
        static void Process()
        {
            var line = Console.ReadLine().Split().Select(x => int.Parse(x)).ToArray();
            int N = line[0];
            int K = line[1];
            bool[,] dp = new bool[N + 1, K + 1];

            // 最初に何も選ばない⇒和は0になる
            dp[0, 0] = true;

            // 数字
            int[] nums = new int[N];
            for (int i = 0; i < N; i++)
            {
                var l = Console.ReadLine();
                nums[i] = int.Parse(l);
            }

            // DP
            for (int i = 0; i < N; i++)
            {
                int num = nums[i];

                for (int j = 0; j <= K; j++)
                {
                    if (!dp[i, j]) continue;

                    // numを使わない
                    dp[i + 1, j] = dp[i, j];

                    // numを使う
                    if (j + num <= K)
                    {
                        dp[i + 1, j + num] = true;
                    }
                }

                // 今回のnumしか使わないケースをtrueにしておく
                if (num <= K)
                {
                    dp[i, num] = true;
                }
            }

            if (dp[N, K])
            {
                Console.Write("Yes");
            }
            else
            {
                Console.Write("No");
            }
        }
    }
}
