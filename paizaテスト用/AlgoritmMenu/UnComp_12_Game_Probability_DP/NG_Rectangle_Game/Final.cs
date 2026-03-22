using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._12_Game_Probability_DP.NG_Rectangle_Game
{
    class Final
    {
        static string[] dp = new string[1 << 16];

        static void Process()
        {
            // ① まず全盤面について「完成済みか」を判定
            for (int i = 0; i < (1 << 16); i++)
            {
                dp[i] = Judge(i);
            }

            // ② 後退解析
            for (int mask = (1 << 16) - 1; mask >= 0; mask--)
            {
                if (dp[mask] != "") continue;

                HashSet<string> nextResults = new HashSet<string>();
                int emptyCount = 0;

                for (int j = 0; j < 16; j++)
                {
                    if ((mask & (1 << j)) == 0)
                    {
                        nextResults.Add(dp[mask | (1 << j)]);
                        emptyCount++;
                    }
                }

                int placed = 16 - emptyCount; // 既に打たれた数

                if (placed % 2 == 0) // Aのターン
                {
                    dp[mask] = nextResults.Contains("A") ? "A" : "B";
                }
                else // Bのターン
                {
                    dp[mask] = nextResults.Contains("B") ? "B" : "A";
                }
            }

            // ③ 入力をmaskに変換
            int S = 0;

            for (int i = 0; i < 4; i++)
            {
                var row = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);
                for (int j = 0; j < 4; j++)
                {
                    if (row[j] == 1)
                    {
                        S |= 1 << (15 - (4 * i + j));
                    }
                }
            }

            Console.WriteLine(dp[S]);
        }

        static string Judge(int S)
        {
            int count = 0;
            bool hasRectangle = false;

            for (int i = 0; i < 16; i++)
            {
                if ((S & (1 << (15 - i))) == 0) continue;
                count++;

                for (int j = i + 1; j < 16; j++)
                {
                    if ((S & (1 << (15 - j))) == 0) continue;

                    // 同じ行は除外
                    if (i / 4 == j / 4) continue;

                    // 左上→右下だけ見る
                    if (i % 4 >= j % 4) continue;

                    int p3 = (i / 4) * 4 + (j % 4);
                    int p4 = (j / 4) * 4 + (i % 4);

                    if ((S & (1 << (15 - p3))) != 0 &&
                        (S & (1 << (15 - p4))) != 0)
                    {
                        hasRectangle = true;
                    }
                }
            }

            if (hasRectangle)
            {
                return (count % 2 == 0) ? "A" : "B";
            }

            return "";
        }
    }
}
