using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.RankupMenu.BinarySearch.LongLongArray
{
    class PipeCut
    {
        /// <summary>
        /// n k
        /// a1 a2 ...
        /// 5 12
        /// 5 9 7 6 7
        /// 
        /// n本のパイプを長さxでk本カットしたい。xの最大値を求める問題
        /// 閉区間～開区間 [...)の境界を求める
        /// </summary>
        static void Process()
        {
            var line = Console.ReadLine().Split();
            int n = int.Parse(line[0]);
            double k = double.Parse(line[1]);

            line = Console.ReadLine().Split();
            double[] nums = new double[n];
            double total = 0;
            for (int i = 0; i < n; i++)
            {
                nums[i] = double.Parse(line[i]);
                total += nums[i];
            }

            double maxVal = total / k;
            double minVal = 0;
            double midVal = 0;
            double div = 0;
            // 探索
            for (int i = 0; i < 64; i++)
            {
                midVal = (maxVal + minVal) / 2f;
                int result = 0;
                foreach (var num in nums)
                {
                    div = num / midVal;
                    result += (int)div;
                }

                // midValが小さすぎる
                if (result >= k)
                {
                    minVal = midVal;
                }
                // midValが大きすぎる
                else if (result < k)
                {
                    maxVal = midVal;
                }

            }

            Console.Write($"{midVal:F10}");
        }
    }
}
