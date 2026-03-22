using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._13_One_Dimensional_Past_______
{
    /// <summary>
    /// 整数 N が与えられます。
    /// 以下のすべての条件を満たす数列の個数を求めてください。
    /// ・数列の要素数が 1 以上
    /// ・数列の各要素が 1 以上 N 以下
    /// ・数列の要素数を L としたとき、1 ≦ i ＜ j ≦ L について常に「i 番目の要素の popcount ＜ j 番目の要素の
    /// popcount」(popcount は 2 進数表記に含まれる 1 の個数)
    /// ただし、値が非常に大きくなる場合があるため、条件を満たす数列の個数を 998244353 
    /// で割った余りを出力してください。
    /// 
    /// dp[k]はdp[0]~dp[k - 1]のすべての数列に対して、末尾にpopcount kの要素を追加することで構成される。
    /// DPで、dp[k] = (dp[0] + dp[1] + dp[2]...dp[k - 1]) × cnt[k]
    /// k : popcount(2i進数表記での1の個数)
    /// を累積和を用いて解く
    /// 
    /// dp[k]とは数列の末尾がpopcount kである数列の個数
    /// dp[1]なら[1]、dp[2]なら[2], [1,2]、dp[3]なら[3], [1,3], [2,3], [1,2,3]のようになる。
    /// 
    /// dp[0]は空列を表し1通りのみ。
    /// dp[1]における[1]とは[0,1]と同意であり、dp[0]に対しcnt[1]を乗じたもの。
    /// dp[2]における[2], [1,2]とはdp[0] + dp[1]に cnt[2]を乗じたもの。
    /// dp[3]における[3], [1,3], [2,3], [1,2,3]とは、dp[0] + dp[1] + dp[2]にcnt[3]を乗じたもの。
    /// ...
    /// 
    /// popcountが厳密増加するため、重複なく順序だてて計算可能
    /// dp[0]は計算上は初期値1として計算しているが、popcount 0のものはN=0であり、
    /// N > 0のため条件と異なるので、最後にsum - 1とする。
    /// </summary>
    class Final_DP
    {
        static void Process()
        {
            var N = long.Parse(Console.ReadLine());

            long cnt = 0;
            long[] nums = new long[N + 1];
            long maxNumber = 0;

            for (long i = 1; i <= N; i++)
            {
                long temp = i;
                cnt = 0;
                while (temp > 0)
                {
                    if ((temp & 1) == 1)
                    {
                        cnt++;
                    }

                    temp >>= 1;
                }

                nums[i] = cnt;
                maxNumber = Math.Max(maxNumber, cnt);
            }

            long[] numNumbers = new long[maxNumber + 1];
            foreach (var num in nums)
            {
                numNumbers[num]++;
            }

            long mod = 998244353;
            long[] dp = new long[maxNumber + 1];
            dp[0] = 1;
            long sum = 1;
            for (int i = 1; i <= maxNumber; i++)
            {
                dp[i] = sum * numNumbers[i] % mod;
                sum += dp[i];
                sum %= mod;
            }

            sum -= 1;

            Console.Write(sum.ToString());
        }
    }
}
