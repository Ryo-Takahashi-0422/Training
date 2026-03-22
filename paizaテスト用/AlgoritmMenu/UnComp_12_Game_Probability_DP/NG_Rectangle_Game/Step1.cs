using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._12_Game_Probability_DP.NG_Rectangle_Game
{
    class Step1
    {
        /// <summary>
        /// 3×3 のグリッドが与えられます。
        /// 16 個の整数 S_{i,j} (1 ≦ i ≦ 4, 1 ≦ j ≦ 4) が与えられるので、
        /// ゲームがこの時点で終了しているかを判定してください。
        /// S_{i,j} (1 ≦ i ≦ 4, 1 ≦ j ≦ 4) は上から i 行目、左から j 列目の格子点がすでに選ばれていれば
        /// 1、そうでなければ 0 となっています。
        /// </summary>
        static void Process()
        {
            // 3,5,6,9,10,12それぞれの数を数えて、どれかが複数ならYES
            //int[] bits = new int[6] { 3, 5, 6, 7, 9, 10, 12 };
            List<int> bits = new List<int>();
            for (int i = 0; i < 16; i++)
            {
                bits.Add(0);
            }

            for (int i = 0; i < 4; i++)
            {
                var line = Console.ReadLine().Split().Select(x => int.Parse(x)).ToArray();
                int val = 0;
                if (line[0] == 1) val += 1;
                if (line[1] == 1) val += 2;
                if (line[2] == 1) val += 4;
                if (line[3] == 1) val += 8;

                if (val == 3)
                {
                    bits[3] += 1;
                }
                if (val == 5)
                {
                    bits[5] += 1;
                }
                if (val == 6)
                {
                    bits[6] += 1;
                }
                if (val == 7)
                {
                    bits[7] += 1;
                }
                if (val == 9)
                {
                    bits[9] += 1;
                }
                if (val == 10)
                {
                    bits[10] += 1;
                }
                if (val == 11)
                {
                    bits[3] += 1;
                    bits[9] += 1;
                    bits[10] += 1;
                    bits[11] += 1;
                }
                if (val == 12)
                {
                    bits[12] += 1;
                }
                if (val == 13)
                {
                    bits[5] += 1;
                    bits[9] += 1;
                    bits[12] += 1;
                    bits[13] += 1;
                }
                if (val == 14)
                {
                    bits[6] += 1;
                    bits[10] += 1;
                    bits[12] += 1;
                    bits[14] += 1;
                }
                if (val == 15)
                {
                    bits[3] += 1;
                    bits[5] += 1;
                    bits[6] += 1;
                    bits[7] += 1;
                    bits[9] += 1;
                    bits[10] += 1;
                    bits[11] += 1;
                    bits[12] += 1;
                    bits[13] += 1;
                    bits[14] += 1;
                    bits[15] += 1;
                }
            }

            bool isYes = false;
            foreach (var bit in bits)
            {
                if (bit > 1) isYes = true;
            }

            if (isYes) Console.Write("Yes");
            else Console.Write("No");
        }
    }
}
