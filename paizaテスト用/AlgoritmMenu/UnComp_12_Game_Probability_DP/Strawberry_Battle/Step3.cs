using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._12_Game_Probability_DP.Strawberry_Battle
{
    class Step3
    {
        static void Process()
        {
            int N = int.Parse(Console.ReadLine());
            long[] A = Console.ReadLine().Split().Select(long.Parse).ToArray();

            long[] S = new long[N + 1];
            for (int i = 0; i < N; i++)
                S[i + 1] = S[i] + A[i];

            for (int k = 0; k <= N - 2; k++)
            {
                // 左 = S[j] - S[k]
                // 右 = S[N] - S[j]
                // 2S[j] >= S[k] + S[N] 
                // となるj:midを探す
                long target = S[k] + S[N];

                // k = 0のとき、左端は1。同様に...k+1
                int left = k + 1;
                int right = N;

                // lower_bound: 2S[j] >= target
                while (left < right)
                {
                    int mid = (left + right) / 2;

                    if (2 * S[mid] < target)
                        left = mid + 1;
                    else
                        right = mid;
                }

                long ans = long.MaxValue;

                // leftは　左 >= 右となった最初のj
                // left - 1は左 < 右となる最後のj

                // 候補1: left
                ans = Math.Min(ans,
                    Math.Abs((S[left] - S[k]) - (S[N] - S[left])));

                // 候補2: left-1
                if (left - 1 > k)
                {
                    ans = Math.Min(ans,
                        Math.Abs((S[left - 1] - S[k]) - (S[N] - S[left - 1])));
                }

                Console.WriteLine(ans);
            }



        }
    }
}
