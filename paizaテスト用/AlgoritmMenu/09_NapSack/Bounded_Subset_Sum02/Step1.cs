using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._09_NapSack.Bounded_Subset_Sum02
{
    /// <summary>
    /// 4 個の整数が与えられます。
    /// いくつかの整数を選んだ時の総和を K にすることが可能か判定してください。
    /// 可能であればYesを、そうでないならNoを出力してください。
    /// ・ヒント：全探索を行う
    /// 長さ N の 数列 a_1, a_2, ..., a_N があるときそこからいくつかを選ぶ組み合わせは 2^N 通りあります。
    /// この問題で与えられる整数は４個と少ないため、愚直にすべての組み合わせを試しても実行時間制限に間に合います。
    /// 
    /// 入力される値
    /// K
    /// A_1
    /// A_2
    /// A_3
    /// A_4
    /// </summary>
    class Step1
    {
        static void Process()
        {
            var line = Console.ReadLine().Split().Select(x => int.Parse(x)).ToArray();
            int K = line[0];
            List<int> pattern = new List<int>();
            for (int i = 1; i < 16; i++)
            {
                pattern.Add(i);
            }

            List<int> nums = new List<int>();
            for (int i = 0; i < 4; i++)
            {
                var l = Console.ReadLine();
                nums.Add(int.Parse(l));
            }

            bool isSame = false;
            foreach (var p in pattern)
            {
                int sum = 0;
                int cnt = 0;
                for (int mask = 1; mask < 1 << 4; mask <<= 1)
                {
                    if ((p & mask) != 0)
                    {
                        sum += nums[cnt];
                    }
                    cnt++;
                }

                if (sum == K)
                {
                    isSame = true;
                    break;
                }
            }

            string result = (isSame == true) ? "Yes" : "No";
            Console.Write(result);
        }
    }
}
