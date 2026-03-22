using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._12_Game_Probability_DP.DIce
{
    /// <summary>
    /// 各面の出る確率が等しい N 面のダイスがあり、このダイスを最大で M 回まで振ることができます。
    /// 最終的な出目が i(1 ≦ i ≦ N) のとき、スコアは C_i になります。
    /// スコアの期待値を最大化するような戦略を取ったときの期待値を求めてください。
    /// </summary>
    class Final
    {
        static void Process()
        {
            var line = Console.ReadLine().Split().Select(x => double.Parse(x)).ToArray();
            var N = line[0];
            var M = line[1];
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

            if (N == 1)
            {
                Console.Write(diceExpected.ToString());
                return;
            }

            double ans = 0;
            for (int i = 1; i < M; i++)
            {
                ans = 0;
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

                diceExpected = ans / N;
            }

            ans /= N;

            Console.Write(ans.ToString());
        }
    }
}
