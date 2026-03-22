using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._09_NapSack.Bounded_Subset_Sum02
{
    /// <summary>
    /// 個数制限なし部分和問題
    /// 
    /// 長さ N の数列 a_1, a_2, ..., a_N と正の整数 K が与えられます。
    /// a_1, a_2, ..., a_N からいくつかを選んでその和を K とすることはできますか。
    /// ただし、1 つも選ばないときの和は 0 とします。
    /// また、同じ整数を複数回選ぶことができます。
    /// K とすることができるなら Yes、できないなら No を出力してください。
    /// </summary>
    class Step7
    {
        static void Process()
        {
            var line = Console.ReadLine().Split().Select(int.Parse).ToArray();
            int N = line[0];
            int K = line[1];

            int[] nums = new int[N];
            for (int i = 0; i < N; i++)
            {
                nums[i] = int.Parse(Console.ReadLine());
            }

            bool[] dp = new bool[K + 1];
            dp[0] = true;

            while (true)
            {
                int cnt = 0;

                for (int i = 0; i <= K; i++)
                {
                    if (!dp[i]) continue;

                    foreach (var num in nums)
                    {
                        if (i + num <= K && !dp[i + num])
                        {
                            dp[i + num] = true;
                            cnt++;
                        }
                    }
                }

                if (cnt == 0)
                {
                    break;
                }
            }

            if (dp[K])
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
