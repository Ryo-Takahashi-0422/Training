using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._13_One_Dimensional_Past
{
    /// <summary>
    /// 整数 N と N 個の要素からなる配列 A = [ A_0, A_1, ..., A_{N - 1} ] が与えられます。
    /// あなたは 座標 0 にいる状態から移動を繰り返して 座標 N - 1 にたどり着くことを目指します。
    /// 座標 i には A_i が書かれており、座標 pos(0 ≦ pos<N - 1) にいるとき、1 回の移動で以下のどちらかを行うことができます。
    /// ・座標 {pos + 1}
    /// へ移動する
    /// ・A_pos = A_{ new_pos}
    /// である座標 new_pos(pos<new_pos) へ移動する
    /// 座標 A_N にたどり着くために必要な最小の移動回数を出力してください。
    /// 
    /// 入力される値
    /// 入力は以下のフォーマットで与えられます。
    /// N
    /// A_0
    /// A_1
    /// .
    /// .
    /// .
    /// A_{N - 1}
    /// 期待する出力
    /// A_N にたどり着くために必要な最小の移動回数を 1 行に出力してください。
    /// 
    /// 条件
    /// すべてのテストケースにおいて、以下の条件をみたします。
    /// ・2 ≦ N ≦ 100000
    /// ・1 ≦ A_i ≦ 100000
    /// ・N, A_i は整数
    /// 
    /// 入力例1
    /// 10
    /// 1
    /// 4
    /// 2
    /// 4
    /// 3
    /// 3
    /// 4
    /// 2
    /// 5
    /// 5
    /// </summary>
    class Step1
    {
        static void Process()
        {
            var N = int.Parse(Console.ReadLine());
            int[] pos = new int[N];
            Dictionary<int, int> shortedstStepValue = new Dictionary<int, int>();
            for (int i = 0; i < N; i++)
            {
                pos[i] = int.Parse(Console.ReadLine());
            }

            for (int i = 0; i < 100000; i++)
            {
                shortedstStepValue[i] = int.MaxValue;
            }

            int[] dp = new int[N];
            for (int i = 0; i < N; i++)
            {
                dp[i] = int.MaxValue;
            }

            dp[0] = 0;
            shortedstStepValue[pos[0]] = 0;

            for (int i = 1; i < N; i++)
            {
                // 初めて座標を通るときには、最大値である順増加の歩数をそのまま格納
                if (shortedstStepValue[pos[i]] == int.MaxValue)
                {
                    shortedstStepValue[pos[i]] = i;
                }

                // 座標への最小到達移動数
                // 前の座標と、現在の座標値pos[i]のもつ最小到達可能数を比較して
                // 少ない方をdp[i] i回目の移動時の移動数とする
                dp[i] = Math.Min(dp[i - 1], shortedstStepValue[pos[i]]) + 1;

                // 座標への最小到達移動数を更新する。
                // dp[i]でより少ない歩数で到達可能なケース。
                shortedstStepValue[pos[i]] = Math.Min(shortedstStepValue[pos[i]], dp[i]);
            }

            Console.Write(dp[N - 1].ToString());
        }
    }
}
