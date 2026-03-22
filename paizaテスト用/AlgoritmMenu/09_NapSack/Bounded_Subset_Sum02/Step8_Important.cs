using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._09_NapSack.Bounded_Subset_Sum02
{
    /// <summary>
    /// 個数制限部分和問題
    /// ！重要
    /// 
    /// 長さ N の数列 a_1, a_2, ..., a_N と m_1, m_2, ..., m_N 正の整数 K が与えられます。
    /// a_1, a_2, ..., a_N からいくつかを選んでその和を K とすることはできますか。
    /// ただし、1 つも選ばないときの和は 0 とします。
    /// また、整数 a_i は m_i個まで選ぶことができます。
    /// K とすることができるなら Yes、できないなら No を出力してください。
    ///     /// 
    /// 入力される値
    /// N K
    /// a_1 m_1
    /// a_2 m_2
    /// ...
    /// a_N m_N
    /// </summary>
    class Step8_Important
    {
        static void Process()
        {
            var line = Console.ReadLine().Split().Select(int.Parse).ToArray();
            int N = line[0];
            int K = line[1];

            int[] a = new int[N];
            int[] m = new int[N];
            for (int i = 0; i < N; i++)
            {
                line = Console.ReadLine().Split().Select(int.Parse).ToArray();
                a[i] = line[0];
                m[i] = line[1];
            }

            bool[] dp = new bool[K + 1];
            int[] remain = new int[K + 1];

            dp[0] = true;   // 和0は常に作れる

            for (int i = 0; i < N; i++)
            {
                int val = a[i];
                int cnt = m[i];

                // いまのa[i]を使う前のdpから、remainを初期化
                // このsはdp[s]と同期している。
                // 調査するdp[s]に対してremains[s-val] > 0なら到達可能。
                // さらに、到達させたあとでremains[s] = remains[s-val] - 1
                // とすることで到達したdp[s]におけるvalの残数を調査に紐づけて
                // 継続した調査を可能としている。
                // つまり個数を管理した調査のための配列処理である。
                for (int s = 0; s <= K; s++)
                {
                    if (dp[s])
                        remain[s] = cnt;   // まだcnt回使える
                    else
                        remain[s] = -1;    // 到達不能
                }

                // a[i] を使って遷移
                // 初期値はval：最初に取りうる最小遷移先
                // 最大値をKまでとして、インクリメントしていく
                // 他のvalによって遷移したsがある可能性があり、
                // インクリメントで全数対象としている
                for (int s = val; s <= K; s++)
                {
                    // dp[s]のものは既に別のvalにて遷移検証済み
                    // remainを共通した回数で初期化しているため
                    // 既に到達が検証されているケースは残数消費して
                    // 検証する必要はない。
                    //
                    // !dp[s]：未到達ポイントであり、
                    // remain[s - val]のs-valによって、s-valから+valすれば
                    // 到達する 且つ 残数を確認することで実行可否も判定する
                    // という一石二鳥の設計になっている
                    if (!dp[s] && remain[s - val] > 0)
                    {
                        dp[s] = true;
                        remain[s] = remain[s - val] - 1;
                    }
                }
            }

            Console.WriteLine(dp[K] ? "Yes" : "No");
        }

        // 元コード
        // 解けており、効率的。ただあくまで解いているだけ。
        // 個数管理手法はとれておらず、問題の学習意図を汲めていない。

        //static void Process()
        //{
        //    var line = Console.ReadLine().Split().Select(int.Parse).ToArray();
        //    int N = line[0];
        //    int K = line[1];

        //    int[] nums = new int[N];
        //    int[] count = new int[N];
        //    int size = 0;
        //    for (int i = 0; i < N; i++)
        //    {
        //        line = Console.ReadLine().Split().Select(int.Parse).ToArray();
        //        nums[i] = line[0];
        //        count[i] = line[1];
        //        size += count[i];
        //    }

        //    int[] allNums = new int[size];
        //    int index = 0;
        //    for (int i = 0; i < N; i++)
        //    {
        //        int M = count[i];
        //        for (int j = 0; j < M; j++)
        //        {
        //            allNums[index] = nums[i];
        //            index++;
        //        }
        //    }

        //    bool[] dp = new bool[K + 1];
        //    dp[0] = true;

        //    while (true)
        //    {
        //        int cnt = 0;

        //        for (int i = 0; i <= K; i++)
        //        {
        //            if (!dp[i]) continue;
        //            int cntIndex = 0;
        //            foreach (var num in allNums)
        //            {
        //                if (i + num <= K && !dp[i + num])
        //                {
        //                    dp[i + num] = true;
        //                    cnt++;
        //                }
        //                cntIndex++;
        //            }
        //        }

        //        if (cnt == 0)
        //        {
        //            break;
        //        }
        //    }

        //    if (dp[K])
        //    {
        //        Console.WriteLine("Yes");
        //    }
        //    else
        //    {
        //        Console.WriteLine("No");
        //    }
        //}
    }
}
