using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._12_Game_Probability_DP.DIce
{
    /// <summary>
    /// 各面の出る確率が等しい N 面のダイスがあり、このダイスを最大で 2 回まで振ることができます。
    /// 最終的な出目が i(1 ≦ i ≦ N) のとき、スコアは C_i になります。
    /// スコアの期待値を最大化するような戦略を取ったときの期待値を求めてください。
    /// </summary>
    class Step2
    {
        static void Process()
        {
            var N = double.Parse(Console.ReadLine());
            List<double> diceNums = new List<double>();
            double diceSum = 0;
            double diceExpected = 0;
            for (int i = 0; i < N; i++)
            {
                double num = double.Parse(Console.ReadLine());
                diceSum += num;
                diceNums.Add(num);
            }
            diceExpected = diceSum / N;

            double ans = 0;
            foreach (var num in diceNums)
            {
                if (num > diceExpected)
                {
                    ans += num;
                }
                else
                {
                    ans += diceExpected;
                }
            }

            ans /= N;

            Console.Write(ans.ToString());
        }
    }
}
