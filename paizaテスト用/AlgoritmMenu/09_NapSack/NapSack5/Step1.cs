using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._09_NapSack.NapSack5
{
    /// <summary>
    /// 4 個の品物それぞれの重さ wi と価値 vi が与えられます。
    /// 選んだ品物の重さの総和が W を超えないように選んだ時の価値の最大値を出力してください。
    /// 入力される値
    /// W
    /// w_1 v_1
    /// w_2 v_2
    /// w_3 v_3
    /// w_4 v_4
    /// </summary>
    class Step1
    {
        static void Process()
        {
            var line = Console.ReadLine().Split().Select(int.Parse).ToArray();
            int W = line[0];

            int[] w = new int[4];
            int[] v = new int[4];

            for (int i = 0; i < 4; i++)
            {
                line = Console.ReadLine().Split().Select(int.Parse).ToArray();
                w[i] = line[0];
                v[i] = line[1];
            }

            int[,] dp = new int[5, W + 1];
            for (int i = 0; i < 4; i++)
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
                max = Math.Max(max, dp[4, i]);
            }

            Console.WriteLine(max.ToString());
        }
    }
}
