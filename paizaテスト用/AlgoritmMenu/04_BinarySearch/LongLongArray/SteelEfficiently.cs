using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.RankupMenu.BinarySearch.LongLongArray
{
    class SteelEfficiently
    {
        /// <summary>
        /// paiza 博物館に、n 個の財宝が展示されています。各財宝の価値は V_1, V_2, ..., V_n であり、
        /// 重さは W_1, W_2, ..., W_n です。怪盗であるあなたは、paiza 博物館からちょうど k 個の財宝を
        /// 盗み出そうとしています。
        ///k 個の財宝の平均価値を、(k 個の財宝の価値の和) ÷ (k 個の財宝の重さの和) で定義します。
        ///盗み出す財宝を適切に選んだ結果、平均価値が最大でいくつになるかを答えてください。
        ///
        /// Σv / Σw >= xを満たす最大のxを得たい
        /// →Σv - xΣw >= 0をxが満たす最大のxを得たい
        /// →(v1 - w1x) + (v2 - w2x) + ... + (vn - wnx) >= xをxが満たす最大のxを得たい
        /// xをバイナリサーチで探索する。x→midとする。
        /// 
        /// v1/w1+...vk/wk >= xとなり、midが条件をクリアしているならば
        /// midは閉区間に属していると判定する
        /// v1/w1+...vk/wk < xとなり、midが条件をクリアしていないならば、
        /// midは開区間に属していると判定する
        /// 
        /// 入力される値
        /// n k
        /// W_1 W_2 ... W_n
        /// V_1 V_2...V_n
        /// 
        /// 期待する出力
        /// 盗み出す財宝を適切に選んだ結果、平均価値が最大でいくつになるか
        /// 
        /// 条件
        /// 入力はすべて整数
        ///1 ≦ n ≦ 2,000
        ///1 ≦ k ≦ n
        ///1 ≦ W_i ≦ 5,000 (1 ≦ i ≦ n)
        ///1 ≦ V_i ≦ 5,000 (1 ≦ i ≦ n)
        ///
        /// </summary>
        static void Process()
        {
            var line = Console.ReadLine().Split();
            int n = int.Parse(line[0]);
            int k = int.Parse(line[1]);

            line = Console.ReadLine().Split();
            double[] weights = new double[n];
            for (int i = 0; i < n; i++)
            {
                weights[i] = double.Parse(line[i]);
            }

            line = Console.ReadLine().Split();
            double[] values = new double[n];
            for (int i = 0; i < n; i++)
            {
                values[i] = double.Parse(line[i]);
            }

            double left = 0;
            double right = 5001;
            double mid = 0;

            for (int i = 0; i < 64; i++)
            {
                mid = (left + right) / 2;

                List<Tuple<double, int>> totalValuePair = new List<Tuple<double, int>>();
                double totalValue = 0;
                for (int j = 0; j < n; j++)
                {
                    totalValuePair.Add(Tuple.Create(values[j] - weights[j] * mid, j));
                }

                var sortedPair = totalValuePair.OrderByDescending(x => x.Item1).ToArray();

                double result = 0;
                for (int m = 0; m < k; m++)
                {
                    result += sortedPair[m].Item1;
                }

                // v1/w1+...vk/wk >= xとなり、midが条件をクリアしているならば
                // midは閉区間に属していると判定する
                if (result >= 0)
                {
                    left = mid;
                }
                // v1/w1+...vk/wk < xとなり、midが条件をクリアしていないため、
                // midは開区間に属していると判定する
                else
                {
                    right = mid;
                }

            }

            Console.Write($"{mid:F10}");
        }
    }
}
