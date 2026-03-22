using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._09_NapSack.NapSack5
{
    /// <summary>
    /// Step1の4→N個版
    /// </summary>
    class Step2
    {
        static void Process()
        {
            var line = Console.ReadLine().Split().Select(int.Parse).ToArray();
            int N = line[0];
            int W = line[1];

            int[] w = new int[N];
            int[] v = new int[N];

            for (int i = 0; i < N; i++)
            {
                line = Console.ReadLine().Split().Select(int.Parse).ToArray();
                w[i] = line[0];
                v[i] = line[1];
            }

            int[,] dp = new int[N + 1, W + 1];
            for (int i = 0; i < N; i++)
            {
                var curW = w[i];
                var curV = v[i];

                for (int j = 0; j <= W; j++)
                {
                    // 取らない
                    dp[i + 1, j] = Math.Max(dp[i + 1, j], dp[i, j]);

                    // 取る
                    int nextValue = dp[i, j] + curV;
                    if (j + curW <= W && dp[i + 1, j + curW] < nextValue)
                    {
                        dp[i + 1, j + curW] = nextValue;
                    }
                }
            }

            int max = 0;
            for (int i = 0; i <= W; i++)
            {
                max = Math.Max(max, dp[N, i]);
            }

            Console.WriteLine(max.ToString());
        }
    }
}
