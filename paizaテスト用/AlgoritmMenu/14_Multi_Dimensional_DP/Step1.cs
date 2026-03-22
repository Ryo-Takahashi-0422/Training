using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._14_Multi_Dimensional_DP
{
    /// <summary>
    /// 長さ n の数列 a = (a_1, a_2, ..., a_n) が与えられます。
    /// a の部分列 a' は 2^n 個存在しますが、それらのうち、その要素の総和が k に等しいもの、
    /// つまり、a'_1 + a'_2 + ... + a'_|a'| = k となるものの個数を求めてください。
    /// x の部分列 x' は x の要素のうちいくつか (0 個以上) を選んで元の順序を保ったまま並べたものと定義されます。
    /// 例えば、(1, 2, 3) の部分列は(), (1), (2), (3), (1, 2), (1, 3), (2, 3), (1, 2, 3) の 8 個存在します。
    /// また、空の部分列については、要素の総和は 0 とします。
    /// ただし、取り出された部分列が同じでも、その取り出しかたが異なるものは別のものとして数えてください。
    /// また、答えは非常に大きくなる可能性があるため、10^9 で割った余りを出力してください。
    /// </summary>
    class Step1
    {
        /// <summary>
        /// 解けなかった
        /// </summary>
        static void Process()
        {
            var line = Console.ReadLine().Split().Select(x => int.Parse(x)).ToArray();
            var N = line[0];
            var K = line[1];

            var nums = line = Console.ReadLine().Split().Select(x => int.Parse(x)).ToArray();

            int[,] dp = new int[101, 10001]; // N, K max
            dp[0, 0] = 1;

            int mod = 1000000000;

            for (int i = 0; i < N; i++)
            {
                int num = nums[i];

                for (int j = 0; j <= K; j++)
                {
                    // 数字nums[i]を使わない
                    dp[i + 1, j] += dp[i, j];
                    dp[i + 1, j] %= mod;

                    // 数字nums[i]を使う
                    if (j + nums[i] <= K)
                    {
                        dp[i + 1, j + nums[i]] += dp[i, j];
                        dp[i + 1, j + nums[i]] %= mod;
                    }

                }
            }

            Console.Write(dp[N, K].ToString());
        }
    }
}
