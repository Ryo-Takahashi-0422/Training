using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._12_Game_Probability_DP.NG_Rectangle_Game
{
    /// <summary>
    /// 長さ N の文字列 S が与えられます。
    /// S は N 個のあなたが打つことのできる手をそれぞれ打った場合の結果を表しており、
    /// S の i (1 ≦ i ≦ N) 番目の文字が W なら勝ち、L なら負けを意味しています。
    /// あなたがこの状況から勝てるかどうかを判定してください
    /// </summary>
    class Step2
    {
        static void Process()
        {

            var N = int.Parse(Console.ReadLine());
            var S = Console.ReadLine();
            var canWin = S.Contains("W");

            if (canWin)
            {
                Console.Write("Yes");
            }
            else
            {
                Console.Write("No");
            }
        }
    }
}
