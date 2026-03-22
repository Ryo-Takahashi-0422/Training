using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._14_Multi_Dimensional_DP
{
    /// <summary>
    /// 長さ n の数列 a = (a_1, a_2, ..., a_n) および長さ m の数列 b = (b_1, b_2, ..., b_m) が与えられます。
    ///  a の部分列 a' と b の部分列 b' の組(a', b') は 2^{n+m}
    /// 個存在しますが、それらのうち、その要素の総和が等しいもの、
    /// つまり、a '_1 + a'_2 + ... +a'_|a' | = b'_1 + b'_2 + ... +b'_|b' | となるものの個数を求めてください。
    /// x の部分列 x' は x の要素のうちいくつか (0 個以上) を選んで元の順序を保ったまま並べたものと定義されます。
    /// 例えば、(1, 2, 3) の部分列は(), (1), (2), (3), (1, 2), (1, 3), (2, 3), (1, 2, 3) の 8 個存在します。
    /// また、空の部分列については、要素の総和は 0 とします。
    /// ただし、取り出された部分列が同じでも、その取り出しかたが異なるものは別のものとして数えてください。
    /// また、答えは非常に大きくなる可能性があるため、10 ^ 9 で割った余りを出力してください。
    /// 
    /// 入力される値
    /// n m
    /// a_1 a_2 ... a_n
    /// b_1 b_2...b_m
    /// 
    /// 期待する出力
    /// 1 行で、答えを 10^9 で割った余りを整数で出力してください。
    /// 
    /// 条件
    /// すべてのテストケースにおいて、以下の条件をみたします。
    /// ・ 入力はすべて整数
    /// ・ 1 ≦ n ≦ 100
    /// ・ 1 ≦ m ≦ 100
    /// ・ 1 ≦ a_i, b_j ≦ 100 (1 ≦ i ≦ n, 1 ≦ j ≦ m)
    /// 
    /// 入力例1
    /// 3 3
    /// 1 2 3
    /// 3 6 9
    /// </summary>
    class Step2
    {
        /// <summary>
        /// 自身の回答
        /// </summary>
        static void Process()
        {
            var line = Console.ReadLine().Split().Select(x => long.Parse(x)).ToArray();
            var N = line[0];
            var M = line[1];

            var numsA = line = Console.ReadLine().Split().Select(x => long.Parse(x)).ToArray();
            var numsB = line = Console.ReadLine().Split().Select(x => long.Parse(x)).ToArray();

            long maxI = 100;
            long maxJ = 10000;

            long[,] dpA = new long[maxI + 1, maxJ + 1];
            long[,] dpB = new long[maxI + 1, maxJ + 1];

            dpA[0, 0] = 1;
            dpB[0, 0] = 1;

            long mod = 1000000000;

            for (long i = 0; i < N; i++)
            {
                for (long j = maxJ; j >= 0; j--)
                {
                    // 使わない場合は前の遷移数を加算する
                    // =にすると上書きされてしまう
                    dpA[i + 1, j] += dpA[i, j];
                    dpA[i + 1, j] %= mod;

                    // 使う
                    if (j >= numsA[i])
                    {
                        dpA[i + 1, j] += dpA[i, j - numsA[i]];
                        dpA[i + 1, j] %= mod;
                    }
                }
            }

            for (long i = 0; i < M; i++)
            {
                for (long j = maxJ; j >= 0; j--)
                {
                    // 使わない場合は前の遷移数を加算する
                    // =にすると上書きされてしまう
                    dpB[i + 1, j] += dpB[i, j];
                    dpB[i + 1, j] %= mod;

                    // 使う
                    if (j >= numsB[i])
                    {
                        dpB[i + 1, j] += dpB[i, j - numsB[i]];
                        dpB[i + 1, j] %= mod;
                    }
                }
            }

            long ans = 0;
            for (long i = 0; i <= maxJ; i++)
            {
                if (dpA[N, i] != 0 && dpB[M, i] != 0)
                {
                    ans += (dpA[N, i] * dpB[M, i]) % mod;
                    ans %= mod;
                }
            }

            Console.Write(ans.ToString());
        }
    }
}
