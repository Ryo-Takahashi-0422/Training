using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._09_NapSack.Bounded_Subset_Sum02
{
    /// <summary>
    /// 長さ N の数列 a_1, a_2, ..., a_N と正の整数 M が与えられます。
    /// a_1, a_2, ..., a_N からいくつかを選んでその和を 1000 で割ったあまりを K とすることはできますか。
    /// ただし、1 つも選ばないときの和は 0 とします。
    /// K とすることができるなら Yes、できないなら No を出力してください
    /// 入力例1
    /// 3 5
    /// 2
    /// 3
    /// 5
    /// </summary>
    class Step3
    {
        static void Process()
        {
            var line = Console.ReadLine().Split().Select(x => int.Parse(x)).ToArray();
            int N = line[0];
            int K = line[1];

            //******************//
            int[] nums = new int[N];
            for (int i = 0; i < N; i++)
            {
                var l = Console.ReadLine();
                nums[i] = int.Parse(l);
            }

            bool[] dp = new bool[1000];
            dp[0] = true;

            foreach (int a in nums)
            {
                bool[] next = new bool[1000];
                for (int r = 0; r < 1000; r++)
                {
                    if (!dp[r]) continue;

                    next[r] = true;                    // 使わない
                    next[(r + a) % 1000] = true;       // 使う
                }
                dp = next;
            }

            Console.WriteLine(dp[K] ? "Yes" : "No");

            //******************//
            // 以下は自分の回答
            // 効率的ではないが解けている
            //int max = 0;
            //foreach (var num in nums)
            //{
            //    max += num;
            //}

            //bool[,] dp = new bool[N + 1, max + 1];
            //dp[0, 0] = true;

            //for (int i = 0; i < N; i++)
            //{
            //    int num = nums[i];

            //    for (int j = 0; j <= max; j++)
            //    {
            //        if (!dp[i, j]) continue;

            //        // numを使わない
            //        dp[i + 1, j] = dp[i, j];

            //        // numを使う
            //        dp[i + 1, j + num] = true;
            //    }
            //}

            //bool isSame = false;
            //for(int i = 0; i <= max; i++)
            //{
            //    if (dp[N, i])
            //    {
            //        if(i % 1000 == K)
            //        {
            //            isSame = true;
            //        }
            //    }
            //}

            //if (isSame)
            //{
            //    Console.Write("Yes");
            //}
            //else
            //{
            //    Console.Write("No");
            //}
        }
    }
}
