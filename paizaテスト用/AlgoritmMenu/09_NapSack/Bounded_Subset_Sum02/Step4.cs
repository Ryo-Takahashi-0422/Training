using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._09_NapSack.Bounded_Subset_Sum02
{
    /// <summary>
    /// N 個の数 a_1, a_2, ..., a_N と正の整数 K, M が与えられます。
    /// a_1, a_2, ..., a_N から M 個以下の整数を選んでその和を K とすることはできますか。
    /// ただし、1 つも選ばないときの和は 0 とします。
    /// K とすることができるなら Yes、できないなら No を出力してください。
    /// 
    /// 入力例1
    /// 5 3 22
    /// 7
    /// 2
    /// 4
    /// 6
    /// 18
    /// </summary>
    class Step4
    {
        static void Process()
        {
            var line = Console.ReadLine().Split().Select(x => int.Parse(x)).ToArray();
            int N = line[0];
            int M = line[1];
            int K = line[2];

            int[,,] dp = new int[N + 1, K + 1, 2];
            for (int i = 0; i <= N; i++)
                for (int j = 0; j <= K; j++)
                    dp[i, j, 1] = 1000000;

            dp[0, 0, 0] = 1;
            dp[0, 0, 1] = 0;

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
                    // 到達しない
                    if (dp[i, j, 0] == 0) continue;

                    // numを使わないケース
                    dp[i + 1, j, 0] = dp[i, j, 0];
                    if (dp[i, j, 1] < dp[i + 1, j, 1])
                    {
                        dp[i + 1, j, 1] = dp[i, j, 1];
                    }

                    // numを使うケース
                    if (j + num <= K)
                    {
                        dp[i + 1, j + num, 0] = 1;
                        int nextCnt = dp[i, j, 1] + 1;

                        // これまでのルート(と同様の場合も含めて)より今回のルートの方が個数が少ない
                        if (nextCnt < dp[i + 1, j + num, 1])
                        {
                            dp[i + 1, j + num, 1] = nextCnt;
                        }
                    }
                }
            }

            if (dp[N, K, 0] == 1 && dp[N, K, 1] <= M)
            {
                Console.WriteLine("Yes");
            }
            else
            {
                Console.WriteLine("No");
            }
        }
    }
}
