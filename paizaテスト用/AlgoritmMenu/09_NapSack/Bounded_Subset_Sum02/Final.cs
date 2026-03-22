using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._09_NapSack.Bounded_Subset_Sum02
{
    /// <summary>
    /// N数が多くなったStep8
    /// </summary>
    class Final
    {
        static void Process()
        {
            var line = Console.ReadLine().Split().Select(int.Parse).ToArray();
            int N = line[0];
            int K = line[1];

            int[] a = new int[N];
            int[] m = new int[N];

            for (int i = 0; i < N; i++)
            {
                line = Console.ReadLine().Split().Select(int.Parse).ToArray();
                a[i] = line[0];
                m[i] = line[1];
            }

            // 遷移先
            bool[] dp = new bool[K + 1];
            dp[0] = true;

            // 残数
            int[] remain = new int[K + 1];

            for (int i = 0; i < N; i++)
            {
                int val = a[i];
                int rm = m[i];

                // 残数初期化
                for (int j = 0; j <= K; j++)
                {
                    if (dp[j])
                    {
                        remain[j] = rm;
                    }
                    else
                    {
                        remain[j] = -1;
                    }
                }

                // DP
                for (int k = val; k <= K; k++)
                {
                    // 未到達且つk - valから残数を使って到達できる
                    if (!dp[k] && remain[k - val] > 0)
                    {
                        dp[k] = true;
                        remain[k] = remain[k - val] - 1;
                    }
                }
            }

            if (dp[K])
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
