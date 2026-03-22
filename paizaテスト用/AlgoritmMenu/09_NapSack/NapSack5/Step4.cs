using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._09_NapSack.NapSack5
{
    /// <summary>
    /// N 個の品物それぞれの重さ wi と価値 vi が与えられます。
    ///  選んだ品物の重さの総和が W を超えないように選んだ時の価値の最大値を出力してください。
    /// ・ヒント:配列を工夫する
    /// W の最大値が 10^9 と非常に大きいため、今までの解法では実行時間に間に合いません。
    /// そこで、配列に入れる情報を重さの累計から別の物へ変えてみましょう。
    /// 入力される値
    /// 1 行目に整数の個数を表す整数 N と整数 W が与えられ、続く N 行にそれぞれの品物の重さと価値が与えられる。
    /// N W
    /// w_1 v_1
    /// w_2 v_2
    /// ...
    /// w_N v_N
    /// </summary>
    class Step4
    {
        static void Process()
        {
            var line = Console.ReadLine().Split().Select(long.Parse).ToArray();
            long N = line[0];
            long W = line[1];

            long[] w = new long[N];
            long[] v = new long[N];
            long maxV = 0;

            for (long i = 0; i < N; i++)
            {
                line = Console.ReadLine().Split().Select(long.Parse).ToArray();
                w[i] = line[0];
                v[i] = line[1];
                maxV += v[i];
            }

            // 価値jを作るための最小重さ
            // dp[5]なら、価値が5の時の最小重さを格納している
            long[] dp = new long[maxV + 1];
            long inf = (long)1e18;
            for (int j = 0; j <= maxV; j++)
            {
                dp[j] = inf;
            }

            dp[0] = 0;

            for (long i = 0; i < N; i++)
            {
                for (long j = maxV; j >= v[i]; j--)
                {
                    // i番目の商品に対する処理
                    // jはi番目の商品の価値
                    // 取らない場合(現在値)と取る場合を比較する
                    // 取る場合は、dp[j - v[i]]番目の商品に対して
                    // 今処理している商品の重さを足すことになる
                    // →dp[j - v[i]] + w[i]という重さになる。
                    // これを取らない場合(現在値)と比較して小さい方を選択することを繰り返して
                    // jという価値の場合の最小重さを更新していく
                    dp[j] = Math.Min(dp[j], dp[j - v[i]] + w[i]);
                }
            }

            long result = 0;
            for (long j = 0; j <= maxV; j++)
            {
                if (dp[j] <= W)
                {
                    result = j;
                }
            }

            Console.WriteLine(result.ToString());
        }
    }
}
