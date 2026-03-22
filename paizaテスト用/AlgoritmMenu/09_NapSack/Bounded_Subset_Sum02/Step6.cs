using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._09_NapSack.Bounded_Subset_Sum02
{
    class Step6
    {
        static void Process()
        {
            const int MOD = 1000000007;

            var line = Console.ReadLine().Split().Select(int.Parse).ToArray();
            int N = line[0];
            int K = line[1];

            int[] nums = new int[N];
            for (int i = 0; i < N; i++)
            {
                nums[i] = int.Parse(Console.ReadLine());
            }

            long[] dp = new long[K + 1];
            dp[0] = 1;

            // 逆から処理する⇒各要素を一度しか使わないことを考慮している
            // 6 4
            // 2
            // 2
            // 2
            // 2
            // 2
            // 2
            // 6 C 2 ⇒6! / (6 - 2)! * 2! = 6! / (4! * 2!) = 6*5/2=15通り
            // 1個目の2を処理→2への遷移が見つかる(0からの)
            // 2 個目の 「2」 を処理
            // ⇒1 + 1 = 2 （1個目 or 2個目を選んで 2 を作る）になる。
            // これは。2個の2によって、異なる2のケースがあることを示している。
            // だから、3個目の2によって4が作られる際、3個目の2にとっては4を作るための2が2通りあるので
            // その2を足している。
            // 
            foreach (int num in nums)
            {
                // s >= numとしているのはnum未満のsが作れることはありえないから
                // 目標値Kからデクリメントさせているのは、現在のnumの使用を1度に制限している
                // 0からインクリメントすると、dp[2], dp[4]が1...2...5と同数になっていく。
                // これは、numをそのループにおいて使いまわすため、今回の課題のように
                // 同値でも全ての数がそれぞれ独立しているというケースに反する。
                for (int s = K; s >= num; s--)
                {
                    // numを使ってsに遷移できるのはs-numのみ
                    // dp[s-num]の遷移可能数を足していくことで、
                    // dp[s]の数が求まる
                    dp[s] = (dp[s] + dp[s - num]) % MOD;
                }
            }

            Console.WriteLine(dp[K]);
        }
    }
}
